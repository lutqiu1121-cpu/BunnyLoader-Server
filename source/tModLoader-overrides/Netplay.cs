using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using ReLogic.OS;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.Map;
using Terraria.ModLoader;
using Terraria.ModLoader.UI;
using Terraria.Net;
using Terraria.Net.Sockets;
using Terraria.Social;
using Terraria.Social.Steam;
using Terraria.Utilities;

namespace Terraria;

public class Netplay
{
	public struct RecentServerInformation
	{
		public string IP;
		public int Port;
		public string World;
		public short GameMode;
		public bool HardMode;
		public bool Crimson;
		public int SizeX;
		public bool Favorite;
		public string Password;
		public bool SkyWorldSeed;
	}

	private enum DirectConnectionMode
	{
		None,
		TCP,
		UDP
	}

	private class SetRemoteIPRequestInfo
	{
		public int RequestId;
		public Action SuccessCallback;
		public string RemoteAddress;
	}

	public const int MaxConnections = 256;
	public const int NetBufferSize = 1024;
	public const int DefaultPort = 7777;
	public static string BanFilePath = "banlist.txt";
	public static string ServerPassword = "";
	public static RemoteClient[] Clients = new RemoteClient[256];
	public static RemoteServer Connection = new RemoteServer();
	private static IPAddress _serverIP;
	public static string ServerIPText = "";
	public static bool IsHostAndPlay;
	public static string HostToken;
	public static ISocket TcpListener;
	public static ISocket GNSListener;
	private static readonly ConcurrentQueue<ISocket> _pendingConnections = new ConcurrentQueue<ISocket>();
	public static int ListenPort = 7777;
	public static bool IsListening = true;
	public static bool UseUPNP = true;
#if NETCORE
	// TODO: GNS disabled until we have 64-bit binaries or a suitable replacement.
	public static bool UseGNS = false;
#else
	public static bool UseGNS = true;
#endif
	public static bool SaveOnServerExit = true;
	public static volatile bool Disconnect;
	public static volatile bool ClientLoopThreadRunning;
	public static bool SpamCheck = false;
	public static bool HasFullyConnectedClients;
	private static Thread _serverThread;
	public static MessageBuffer fullBuffer = new MessageBuffer();
	private static RemoteAddress DirectConnectionAddress;
	private static ISocket DirectTCPSocket;
	private static ISocket DirectUDPSocket;
	private static volatile DirectConnectionMode DirectMode;
	private static object DirectModeWriteLock = new object();
	private static List<Thread> clientThreads = new List<Thread>();
	private static int _currentRequestId;
	private static long swTicksLast;
	private static UdpClient BroadcastClient = null;
	public static string HostingName;
	private static Thread broadcastThread = null;

	public static IPAddress ServerIP {
		get {
			return _serverIP;
		}
		private set {
			IsHostAndPlay = false;
			_serverIP = value;
		}
	}

	public static event Action OnDisconnect;

#if NETCORE
	private static CancellationTokenSource clientCancellation;

	private static void CloseCancelledClientSocket(ISocket socket)
	{
		try {
			socket?.Close();
		}
		catch {
			// ignore
		}
	}
#endif

	private static void UpdateServerInMainThread()
	{
		for (int i = 0; i < 256; i++) {
			NetMessage.CheckBytes(i);
		}
	}

	private static string GetLocalIPAddress()
	{
		string result = "";
		IPAddress[] addressList = Dns.GetHostEntry(Dns.GetHostName()).AddressList;
		foreach (IPAddress iPAddress in addressList) {
			if (AcceptedFamilyType(iPAddress.AddressFamily)) {
				result = iPAddress.ToString();
				break;
			}
		}

		return result;
	}

	private static void ResetNetDiag()
	{
		Main.ActiveNetDiagnosticsUI.Reset();
	}

	/// <summary>
	/// Sets all world sections as unloaded for all clients. This results in all clients being sent the world sections again.
	/// <br/><br/> This is used at the end of Hardmode world generation to force all clients to receive the tiles from the server again.
	/// <br/><br/> If you are doing massive world changes in-game outside of the Hardmode transformation, this is a simple way to ensure that all clients see those tile changes without sending countless <see cref="NetMessage.SendTileSquare(int, int, int, TileChangeType)"/> messages.
	/// <br/><br/> <b>Call on Server only!</b>
	/// </summary>
	public static void ResetSections()
	{
		RemoteClient[] clients = Clients;
		foreach (RemoteClient remoteClient in clients) {
			Array.Clear(remoteClient.TileSections, 0, remoteClient.TileSections.Length);
		}
	}

	public static void AddBan(int plr)
	{
		RemoteAddress remoteAddress = Clients[plr].Socket.GetRemoteAddress();
		using StreamWriter streamWriter = new StreamWriter(BanFilePath, append: true);
		streamWriter.WriteLine("//" + Main.player[plr].name);
		streamWriter.WriteLine(remoteAddress.GetIdentifier());
	}

	public static bool IsBanned(RemoteAddress address)
	{
		try {
			string identifier = address.GetIdentifier();
			if (File.Exists(BanFilePath)) {
				using StreamReader streamReader = new StreamReader(BanFilePath);
				string text;
				while ((text = streamReader.ReadLine()) != null) {
					if (text == identifier)
						return true;
				}
			}
		}
		catch (Exception) {
		}

		return false;
	}

	private static void OpenPort(int port)
	{
		if (Main.dedServ)
			UPNPUtility.OpenPort(port);
	}

	private static void ClosePort(int port)
	{
		if (Main.dedServ)
			UPNPUtility.ClosePort();
	}

	private static void ServerFullWriteCallBack(object state)
	{
	}

	private static void OnConnectionAccepted(ISocket client)
	{
		_pendingConnections.Enqueue(client);
	}

	private static void ProcessPendingConnections()
	{
		ISocket result;
		while (_pendingConnections.TryDequeue(out result)) {
			int num = FindNextOpenClientSlot();
			if (num != -1) {
				Clients[num].Reset();
				Clients[num].Activate(result);
				NingCompat.SendServerProof(num);
				NetMessage.SendData(163, num);
				Logging.ServerConsoleLine(Language.GetTextValue("Net.ClientConnecting", result.GetRemoteAddress()));
			}
			else {
				KickClient(result, NetworkText.FromKey("CLI.ServerIsFull"));
			}
		}
	}

	private static void KickClient(ISocket client, NetworkText kickMessage)
	{
		BinaryWriter writer = fullBuffer.writer;
		if (writer == null) {
			fullBuffer.ResetWriter();
			writer = fullBuffer.writer;
		}

		writer.BaseStream.Position = 0L;
		long position = writer.BaseStream.Position;
		writer.BaseStream.Position += 2L;
		writer.Write((byte)2);
		kickMessage.Serialize(writer);
		if (Main.dedServ)
			Logging.ServerConsoleLine(Language.GetTextValue("CLI.ClientWasBooted", client.GetRemoteAddress().ToString(), kickMessage));

		int num = (int)writer.BaseStream.Position;
		writer.BaseStream.Position = position;
		writer.Write((short)num);
		writer.BaseStream.Position = num;
		client.AsyncSend(fullBuffer.writeBuffer, 0, num, ServerFullWriteCallBack, client);
	}

	public static void OnConnectedToSocialServer(ISocket client)
	{
		StartSocialClient(client);
	}

	private static bool StartListening()
	{
		if (SocialAPI.Network != null)
			SocialAPI.Network.StartListening(OnConnectionAccepted);

		if (GNSListener != null)
			GNSListener.StartListening(OnConnectionAccepted);

		return TcpListener.StartListening(OnConnectionAccepted);
	}

	public static void StartServer()
	{
		InitializeServer();
		_serverThread = new Thread(ServerLoop) {
			IsBackground = true,
			Name = "Server Loop Thread"
		};

		_serverThread.Start();
	}

	private static void InitializeServer()
	{
		Connection.ResetSpecialFlags();
		ResetNetDiag();
		if (Main.rand == null)
			Main.rand = new UnifiedRandom((int)DateTime.Now.Ticks);

		Main.myPlayer = 255;
		ServerIP = IPAddress.Any;
		Main.menuMode = 14;
		Main.statusText = Lang.menu[8].Value;
		Main.netMode = 2;
		Disconnect = false;
		for (int i = 0; i < 256; i++) {
			Clients[i] = new RemoteClient();
			Clients[i].Reset();
			Clients[i].Id = i;
			Clients[i].ReadBuffer = new byte[1024];
		}

		TcpListener = new TcpSocket();
		if (UseGNS) {
			GNS_API.Startup();
			GNSListener = new GNS_Socket();
		}

		if (!Disconnect) {
			if (!StartListening()) {
				Main.statusText = Language.GetTextValue("Error.TriedToRunServerTwice");
				SaveOnServerExit = false;
				Disconnect = true;
			}

			Main.statusText = Language.GetTextValue("CLI.ServerStarted");
		}

		if (!UseUPNP)
			return;

		try {
			OpenPort(ListenPort);
		}
		catch {
		}
	}

	private static void ServerLoop()
	{
		int num = 0;
		StartBroadCasting();
		while (!Disconnect) {
			ProcessPendingConnections();
			UpdateConnectedClients();
			num = (num + 1) % 10;
			Thread.Sleep((num == 0) ? 1 : 0);
		}

		StopBroadCasting();
		GNS_API.Shutdown();
		if (UseUPNP)
			ClosePort(ListenPort);
	}

	private static void UpdateConnectedClients()
	{
		int num = 0;
		for (int i = 0; i < 256; i++) {
			RemoteClient remoteClient = Clients[i];
			switch (remoteClient.Status) {
				case RemoteClient.ConnStatus.Active:
					if (remoteClient.State == 10)
						num++;
					remoteClient.Update();
					break;
				case RemoteClient.ConnStatus.Terminated:
					if (!remoteClient.Kicked && !remoteClient.IsAnnouncementCompleted)
						Logging.ServerConsoleLine(Language.GetTextValue("Net.ClientLostConnection", Clients[i].Socket.GetRemoteAddress()));
					remoteClient.Reset();
					if (Main.autoShutdown)
						InitiateShutdownIfHostIsDisconnected();
					break;
			}
		}

		HasFullyConnectedClients = num != 0;
	}

	public static void InitiateShutdownIfHostIsDisconnected()
	{
		for (int i = 0; i < 255; i++) {
			if (DoesPlayerSlotCountAsAHost(i))
				return;
		}

		Logging.ServerConsoleLine(Language.GetTextValue("Net.ServerAutoShutdown"));
		Disconnect = true;
	}

	public static bool DoesPlayerSlotCountAsAHost(int plr)
	{
		if (Clients[plr].State == 10)
			return Clients[plr].Socket.GetRemoteAddress().IsLocalHost();

		return false;
	}

	private static void UpdateClientInMainThread()
	{
		if (Main.netMode == 1 && Connection.IsActive)
			NetMessage.CheckBytes();
	}

	public static void AddNewServerEntry()
	{
		for (int num = Main.maxMP - 1; num > 0; num--) {
			Main.RecentServer[num] = Main.RecentServer[num - 1];
		}

		RecentServerInformation recentServerInformation = default(RecentServerInformation);
		recentServerInformation.IP = ServerIPText;
		recentServerInformation.Port = ListenPort;
		recentServerInformation.World = Language.GetTextValue("Crossplay.NewServerEntryWorldName");
		recentServerInformation.GameMode = 0;
		recentServerInformation.HardMode = false;
		recentServerInformation.Crimson = false;
		recentServerInformation.SizeX = 0;
		recentServerInformation.Favorite = false;
		recentServerInformation.Password = ServerPassword;
		recentServerInformation.SkyWorldSeed = false;
		Main.RecentServer[0] = recentServerInformation;
		Main.SaveRecent();
	}

	public static void AddCurrentServerToRecentList()
	{
		if (Connection.Socket is SocialSocket || ServerIPText == "127.0.0.1" || string.IsNullOrEmpty(ServerIPText) || Main.LocalModeServer)
			return;

		bool favorite = false;
		bool hardMode = false;
		string text = string.Empty;
		for (int i = 0; i < Main.maxMP; i++) {
			if (Main.RecentServer[i].IP.ToLower() == ServerIPText.ToLower() && Main.RecentServer[i].Port == ListenPort) {
				favorite = Main.RecentServer[i].Favorite;
				hardMode = Main.RecentServer[i].HardMode;
				text = Main.RecentServer[i].Password;
				for (int j = i; j < Main.maxMP - 1; j++) {
					Main.RecentServer[j] = Main.RecentServer[j + 1];
				}

				Main.RecentServer[Main.maxMP - 1].World = "";
				break;
			}
		}

		if (Main.ServerHasPassword && !string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(ServerPassword))
			text = ServerPassword;

		for (int num = Main.maxMP - 1; num > 0; num--) {
			Main.RecentServer[num] = Main.RecentServer[num - 1];
		}

		RecentServerInformation recentServerInformation = default(RecentServerInformation);
		recentServerInformation.IP = ServerIPText;
		recentServerInformation.Port = ListenPort;
		recentServerInformation.World = Main.worldName;
		recentServerInformation.GameMode = (short)Main.GameMode;
		recentServerInformation.HardMode = hardMode;
		recentServerInformation.Crimson = WorldGen.crimson;
		recentServerInformation.SizeX = Main.maxTilesX;
		recentServerInformation.Favorite = favorite;
		recentServerInformation.Password = text;
		recentServerInformation.SkyWorldSeed = Main.skyblockWorld;
		Main.RecentServer[0] = recentServerInformation;
		Main.SaveRecent();
		Main.getIP = Main.defaultIP;
		Main.getPort = Convert.ToString(ListenPort);
	}

	public static void DeleteDedicatedServer(int recentServer)
	{
		for (int i = recentServer; i < Main.maxMP - 1; i++) {
			Main.RecentServer[i] = Main.RecentServer[i + 1];
		}

		Main.RecentServer[Main.maxMP - 1].World = "";
		Main.SaveRecent();
	}

	public static void deleteDedicatedServer(string ip, int port)
	{
		for (int i = 0; i < Main.maxMP; i++) {
			if (Main.RecentServer[i].IP.ToLower() == ip.ToLower() && Main.RecentServer[i].Port == port) {
				for (int j = i; j < Main.maxMP - 1; j++) {
					Main.RecentServer[j] = Main.RecentServer[j + 1];
				}

				Main.RecentServer[Main.maxMP - 1].World = "";
			}
		}

		Main.SaveRecent();
	}

#if NETCORE
	public static void SocialClientLoop(object threadContext, CancellationToken token)
#else
	public static void SocialClientLoop(object threadContext)
#endif
	{
		ISocket socket = (ISocket)threadContext;
		try {
#if NETCORE
			if (token.IsCancellationRequested)
				return;
#endif
			ClientLoopSetup(socket.GetRemoteAddress());
			Connection.Socket = socket;
#if NETCORE
			InnerClientLoop(token);
#else
			InnerClientLoop();
#endif
		}
		finally {
#if NETCORE
			if (token.IsCancellationRequested)
				CloseCancelledClientSocket(socket);
#endif
			ClientLoopThreadRunning = false;
		}
	}

	private static void LockToMode(DirectConnectionMode mode, ISocket socket)
	{
		lock (DirectModeWriteLock) {
			if (DirectMode == DirectConnectionMode.None) {
				DirectMode = mode;
				Connection.Socket = socket;
			}
		}
	}

#if NETCORE
	public static void UDPClientLoop(CancellationToken token)
#else
	public static void UDPClientLoop()
#endif
	{
		try {
			bool flag = true;
#if NETCORE
			while (flag && !token.IsCancellationRequested) {
#else
			while (flag) {
#endif
				flag = false;
				try {
#if NETCORE
					DirectUDPSocket.Connect(new TcpAddress(ServerIP, ListenPort), token);

					if (token.IsCancellationRequested)
						return;
#else
					DirectUDPSocket.Connect(new TcpAddress(ServerIP, ListenPort));
#endif
					LockToMode(DirectConnectionMode.UDP, DirectUDPSocket);
					flag = false;
				}
				catch (Exception exception) {
#if NETCORE
					if (token.IsCancellationRequested)
						return;
#endif
					CrashWatcher.ReportNetworkException(exception);
					if (Disconnect || !Main.gameMenu)
						LockToMode(DirectConnectionMode.TCP, DirectTCPSocket);
					else
						flag = DirectMode == DirectConnectionMode.None;
				}
			}

#if NETCORE
			if (token.IsCancellationRequested)
				return;

			if (DirectMode == DirectConnectionMode.UDP)
				InnerClientLoop(token);
#else
			if (DirectMode == DirectConnectionMode.UDP)
				InnerClientLoop();
#endif
			else
				DirectUDPSocket.Close();
		}
		finally {
#if NETCORE
			if (token.IsCancellationRequested)
				CloseCancelledClientSocket(DirectUDPSocket);
#endif
			if (DirectMode == DirectConnectionMode.UDP)
				ClientLoopThreadRunning = false;
		}
	}

#if NETCORE
	public static void TcpClientLoop(CancellationToken token)
#else
	public static void TcpClientLoop()
#endif
	{
		try {
#if NETCORE
			TcpConnectLoop(token);

			if (token.IsCancellationRequested)
				return;

			if (DirectMode == DirectConnectionMode.TCP)
				InnerClientLoop(token);
#else
			TcpConnectLoop();
			if (DirectMode == DirectConnectionMode.TCP)
				InnerClientLoop();
#endif
			else
				DirectTCPSocket.Close();
		}
		finally {
#if NETCORE
			if (token.IsCancellationRequested)
				CloseCancelledClientSocket(DirectTCPSocket);
#endif
			if (DirectMode != DirectConnectionMode.UDP)
				ClientLoopThreadRunning = false;
		}
	}

#if NETCORE
	private static void TcpConnectLoop(CancellationToken token)
#else
	private static void TcpConnectLoop()
#endif
	{
		bool flag = true;
#if NETCORE
		while (flag && !token.IsCancellationRequested) {
#else
		while (flag) {
#endif
			flag = false;
			try {
#if NETCORE
				DirectTCPSocket.Connect(DirectConnectionAddress, token);

				if (token.IsCancellationRequested)
					return;
#else
				DirectTCPSocket.Connect(DirectConnectionAddress);
#endif
				LockToMode(DirectConnectionMode.TCP, DirectTCPSocket);
				flag = false;
			}
			catch (Exception exception) {
#if NETCORE
				if (token.IsCancellationRequested)
					return;
#endif
				CrashWatcher.ReportNetworkException(exception);
				if (Disconnect || !Main.gameMenu || !(DirectTCPSocket is TcpSocket)) {
					LockToMode(DirectConnectionMode.TCP, DirectTCPSocket);
					continue;
				}

#if NETCORE
				if (Platform.IsOSX && token.WaitHandle.WaitOne(200))
					return;
#else
				if (Platform.IsOSX)
					Thread.Sleep(200);
#endif

				flag = DirectMode == DirectConnectionMode.None;
				if (Platform.IsOSX && flag) {
					DirectTCPSocket.Close();
					DirectTCPSocket = new TcpSocket();
				}
			}
		}
	}

	private static void ClientLoopSetup(RemoteAddress address)
	{
		string friendlyName = address.GetFriendlyName();
		if (string.IsNullOrEmpty(friendlyName))
			Utils.ShowFancyErrorMessage("Unable to find Steam Hosted Multiplayer server.", 0);

		Logging.Terraria.InfoFormat("Connecting to {0}", friendlyName);

		Connection.ResetSpecialFlags();
		ResetNetDiag();
		Main.ServerSideCharacter = false;
		if (Main.rand == null)
			Main.rand = new UnifiedRandom((int)DateTime.Now.Ticks);

		Main.player[Main.myPlayer].hostile = false;
		Main.player[Main.myPlayer].clientClone(Main.clientPlayer);
		for (int i = 0; i < 255; i++) {
			if (i != Main.myPlayer)
				Main.player[i] = new Player();
		}

		Disconnect = false;
		NetMessage.buffer[256].Reset();
		Connection = new RemoteServer {
			ReadBuffer = new byte[ushort.MaxValue] // TML: 1024 -> ushort.MaxValue
		};

		Main.menuMode = 14;
		if (!Main.autoPass)
			Main.statusText = Language.GetTextValue("Net.ConnectingTo", address.GetFriendlyName());

		Main.netMode = 1;
		Main.TrySetPreparationState(Main.WorldPreparationState.AwaitingData);
		ClientLoopThreadRunning = true;
	}

#if NETCORE
	private static void InnerClientLoop(CancellationToken token)
#else
	private static void InnerClientLoop()
#endif
	{
		try {
			int num = -1;
#if NETCORE
			while (!Disconnect && !token.IsCancellationRequested) {
#else
			while (!Disconnect) {
#endif
				if (Connection.IsConnected()) {
					Connection.IsActive = true;
					if (Connection.State == 0) {
						Main.statusText = Language.GetTextValue("Net.FoundServer");
						Connection.State = 1;
						NetMessage.SendData(1);
						Terraria.Net.Ping.Reset();
					}

					if (Connection.State == 1 && ModNet.NetReloadActive && Main.netMode == 0) {
						Main.netMode = 1;
						SendKeepAliveDuringModReloadMessage();
						Main.netMode = 0;
					}
					if (Connection.State == 1 && Main.menuMode == 888 && Main.MenuUI.CurrentState == Interface.serverModsDifferMessage && Main.netMode == 1) {
						// Same logic as above, but not currently reloading, so netMode is still 1, so don't change it.
						SendKeepAliveDuringModReloadMessage();
					}
					static void SendKeepAliveDuringModReloadMessage()
					{
						// Every 30 seconds. Need StopWatch as timer because this code called more frequently than game loop.
						if (ModNet.NetReloadKeepAliveTimer.ElapsedMilliseconds > 30000) {
							ModNet.NetReloadKeepAliveTimer.Restart();
							new ModPacket(MessageID.KeepAliveDuringModReload).Send();
						}
					}

					if (Connection.State == 2 && num != Connection.State)
						Main.statusText = Language.GetTextValue("Net.SendingPlayerData");

					if (Connection.State == 3 && num != Connection.State)
						Main.statusText = Language.GetTextValue("Net.RequestingWorldInformation");

					if (Connection.State == 4) {
						WorldGen.worldCleared = false;
						Connection.State = 5;
						if (Main.cloudBGActive >= 1f)
							Main.cloudBGAlpha = 1f;
						else
							Main.cloudBGAlpha = 0f;

						Main.windSpeedCurrent = Main.windSpeedTarget;
						Cloud.resetClouds();
						Main.cloudAlpha = Main.maxRaining;
						Main.ToggleGameplayUpdates(state: false);
						WorldGen.clearWorld();

						SystemLoader.OnWorldLoad();

						if (Main.mapEnabled)
							Main.Map.Load();
					}

					if (Connection.State == 5 && Main.loadMapLock) {
						float num2 = (float)Main.loadMapLastX / (float)Main.maxTilesX;
						Main.statusText = Lang.gen[68].Value + " " + (int)(num2 * 100f + 1f) + "%";
					}
					else if (Connection.State == 5 && WorldGen.worldCleared) {
						Connection.State = 6;
						Main.player[Main.myPlayer].FindSpawn();
						NetMessage.SendData(8, -1, -1, null, Main.player[Main.myPlayer].SpawnX, Main.player[Main.myPlayer].SpawnY, Main.player[Main.myPlayer].team);
					}

					if (Connection.State == 6 && num != Connection.State)
						Main.statusText = Language.GetTextValue("Net.RequestingTileData");

					if (!Connection.IsReading && !Disconnect && Connection.Socket.IsDataAvailable() && !Connection.ReadBufferFull) {
						Connection.IsReading = true;
						Connection.Socket.AsyncReceive(Connection.ReadBuffer, 0, Connection.ReadBuffer.Length, Connection.ClientReadCallBack);
					}

					if (Connection.StatusMax > 0 && Connection.StatusText != "") {
						if (Connection.StatusCount >= Connection.StatusMax) {
							Main.statusText = Language.GetTextValue("Net.StatusComplete", Connection.StatusText);
							Connection.StatusText = "";
							Connection.StatusMax = 0;
							Connection.StatusCount = 0;
						}
						else {
							Main.ActiveNetDiagnosticsUI.GetLastSentRecvBytes(out var _, out var recv);
							Main.statusText = $"{Connection.StatusText}: {Connection.StatusCount * 100 / Connection.StatusMax}% ({(double)recv / 1024.0:0.0} kB/s)";
						}
					}

					Thread.Sleep(1);
				}

				num = Connection.State;
			}

#if NETCORE
			if (token.IsCancellationRequested)
				return;
#endif

			try {
				Connection.IsActive = false;
				Connection.Socket.Close();
			}
			catch {
			}

			GNS_API.Shutdown();
			if (!Main.gameMenu) {
				// This is only called in case of kicks and other sudden disconnects.
				// The more common (client) call to this is in Main.SaveAndQuitCallback.
				string originalStatusText = Main.statusText;
				SystemLoader.OnWorldUnload();

				Main.menuMode = 14;
				Main.gameMenu = true;
				Main.SwitchNetMode(0);
				MapHelper.noStatusText = true;
				Player.SavePlayer(Main.ActivePlayerFileData, skipMapSave: false, canBeSkipped: true);
				Player.ClearPlayerTempInfo();
				Main.ActivePlayerFileData.StopPlayTimer();
				SoundEngine.StopTrackedSounds();
				MapHelper.noStatusText = false;
				Main.statusText = originalStatusText;
			}

			if (Main.menuMode == 15 && Main.statusText == Language.GetTextValue("Net.LostConnection"))
				Main.menuMode = 14;

			if (Connection.StatusText != "" && Connection.StatusText != null)
				Main.statusText = Language.GetTextValue("Net.LostConnection");

			Connection.StatusCount = 0;
			Connection.StatusMax = 0;
			Connection.StatusText = "";
			Main.SwitchNetMode(0);
		}
		catch (Exception value) {
#if NETCORE
			if (token.IsCancellationRequested)
				return;
#endif
			try {
				using StreamWriter streamWriter = new StreamWriter("client-crashlog.txt", append: true);
				streamWriter.WriteLine(DateTime.Now);
				streamWriter.WriteLine(value);
				streamWriter.WriteLine("");
			}
			catch {
			}

			Disconnect = true;
		}

#if NETCORE
		if (token.IsCancellationRequested)
			return;
#endif

		if (Netplay.OnDisconnect != null)
			Netplay.OnDisconnect();
	}

	private static int FindNextOpenClientSlot()
	{
		for (int i = 0; i < Main.maxNetPlayers; i++) {
			if (Clients[i].Status == RemoteClient.ConnStatus.Free)
				return i;
		}

		return -1;
	}

	public static void StartSocialClient(ISocket socket)
	{
		CleanupClientThreads();
#if NETCORE
		clientCancellation = new CancellationTokenSource();
		var token = clientCancellation.Token;
		Thread obj = new Thread(threadContext => SocialClientLoop(threadContext, token)) {
#else
		Thread obj = new Thread(SocialClientLoop) {
#endif
			Name = "Social Client Thread",
			IsBackground = true
		};

		AttachClientThread(obj);
		obj.Start(socket);
	}

	public static bool LooksLikeSessionId(string id)
	{
		if (!string.IsNullOrEmpty(id) && id.Length == 9 && id[4] == '-')
			return true;

		return false;
	}

	private static void CleanupClientThreads()
	{
#if NETCORE
		clientCancellation?.Cancel();

		foreach (Thread clientThread in clientThreads) {
			if (clientThread.IsAlive)
				clientThread.Join();
		}

		clientCancellation?.Dispose();
		clientCancellation = null;
#else
		foreach (Thread clientThread in clientThreads) {
			if (clientThread.IsAlive)
				clientThread.Abort();
		}
#endif

		clientThreads.Clear();
	}

	private static void AttachClientThread(Thread thread)
	{
		clientThreads.Add(thread);
	}

	public static void StartTcpClient()
	{
		CleanupClientThreads();
		Main.menuMode = 14;
		if (UseGNS)
			GNS_API.Startup();

		DirectConnectionAddress = null;
		Connection.Socket = new TcpSocket();
		DirectConnectionAddress = new TcpAddress(ServerIP, ListenPort);
		ClientLoopSetup(DirectConnectionAddress);
		DirectMode = DirectConnectionMode.None;
		DirectTCPSocket = Connection.Socket;
		if (UseGNS)
			DirectUDPSocket = new GNS_Socket();

#if NETCORE
		clientCancellation = new CancellationTokenSource();
		var token = clientCancellation.Token;
		Thread obj = new Thread(() => TcpClientLoop(token)) {
#else
		Thread obj = new Thread(TcpClientLoop) {
#endif
			Name = "TCP Client Thread",
			IsBackground = true
		};

		AttachClientThread(obj);
		obj.Start();
		if (UseGNS && DirectConnectionAddress is TcpAddress && ServerIPText != "127.0.0.1") {
#if NETCORE
			Thread obj2 = new Thread(() => UDPClientLoop(token)) {
#else
			Thread obj2 = new Thread(UDPClientLoop) {
#endif
				Name = "UDP Client Thread",
				IsBackground = true
			};

			AttachClientThread(obj2);
			obj2.Start();
		}
	}

	/*
	public static bool SetRemoteIP(string remoteAddress) => SetRemoteIPOld(remoteAddress);
	*/

	public static bool SetRemoteIP(string remoteAddress)
	{
		if (remoteAddress.Contains(':')) {
			int colonInd = remoteAddress.LastIndexOf(':');

			if (int.TryParse(remoteAddress.AsSpan(colonInd + 1), out int port)) {
				remoteAddress = remoteAddress.Substring(0, colonInd);

				bool set = SetRemoteIPOld(remoteAddress);

				if (set)
					ListenPort = port;

				return set;
			}
		}

		return SetRemoteIPOld(remoteAddress);
	}

	public static bool SetRemoteIPOld(string remoteAddress)
	{
		try {
			if (IPAddress.TryParse(remoteAddress, out var address)) {
				ServerIP = address;
				ServerIPText = address.ToString();
				return true;
			}

			IPAddress[] addressList = Dns.GetHostEntry(remoteAddress).AddressList;
			for (int i = 0; i < addressList.Length; i++) {
				if (AcceptedFamilyType(addressList[i].AddressFamily)) {
					ServerIP = addressList[i];
					ServerIPText = remoteAddress;
					return true;
				}
			}
		}
		catch (Exception) {
		}

		return false;
	}

	public static void SetRemoteIPAsync(string remoteAddress)
	{
		try {
			if (IPAddress.TryParse(remoteAddress, out var address)) {
				ServerIP = address;
				ServerIPText = address.ToString();
				Main.StartClientGameplay();
			}
			else {
				InvalidateAllOngoingIPSetAttempts();
				Dns.BeginGetHostAddresses(remoteAddress, SetRemoteIPAsyncCallback, new SetRemoteIPRequestInfo {
					RequestId = _currentRequestId,
					SuccessCallback = Main.StartClientGameplay,
					RemoteAddress = remoteAddress
				});
			}
		}
		catch (Exception exception) {
			CrashWatcher.ReportNetworkException(exception);
		}
	}

	public static void InvalidateAllOngoingIPSetAttempts()
	{
		_currentRequestId++;
	}

	private static bool AcceptedFamilyType(AddressFamily family)
	{
		if (family != AddressFamily.InterNetwork)
			return false;

		return true;
	}

	private static void SetRemoteIPAsyncCallback(IAsyncResult ar)
	{
		SetRemoteIPRequestInfo setRemoteIPRequestInfo = (SetRemoteIPRequestInfo)ar.AsyncState;
		if (setRemoteIPRequestInfo.RequestId != _currentRequestId)
			return;

		try {
			bool flag = false;
			IPAddress[] array = Dns.EndGetHostAddresses(ar);
			for (int i = 0; i < array.Length; i++) {
				if (AcceptedFamilyType(array[i].AddressFamily)) {
					ServerIP = array[i];
					ServerIPText = setRemoteIPRequestInfo.RemoteAddress;
					flag = true;
					break;
				}
			}

			if (flag)
				setRemoteIPRequestInfo.SuccessCallback();
		}
		catch (Exception exception) {
			CrashWatcher.ReportNetworkException(exception);
		}
	}

	public static void Initialize()
	{
		if (Main.dedServ) {
			for (int i = 0; i < 257; i++) {
				if (i < 256)
					Clients[i] = new RemoteClient();

				NetMessage.buffer[i] = new MessageBuffer();
				NetMessage.buffer[i].whoAmI = i;
			}
		}

		NetMessage.buffer[256] = new MessageBuffer();
		NetMessage.buffer[256].whoAmI = 256;
	}

	public static void UpdateInMainThread()
	{
		if (Main.dedServ)
			UpdateServerInMainThread();
		else
			UpdateClientInMainThread();

		UpdateDataRates();
	}

	public static void UpdateDataRates()
	{
		long timestamp = Stopwatch.GetTimestamp();
		if (!(Utils.SWTicksToTimeSpan(timestamp - swTicksLast).TotalSeconds < 1.0)) {
			swTicksLast = timestamp;
			Main.ActiveNetDiagnosticsUI.RotateSendRecvCounters();
		}
	}

	public static int GetSectionX(int x) => x / 200;
	public static int GetSectionY(int y) => y / 150;

#if NETCORE
	private static CancellationTokenSource broadcastCancellation;
#endif

#if NETCORE
	private static void BroadcastThread(CancellationToken token)
#else
	private static void BroadcastThread()
#endif
	{
		new DateTime(0L);
		int num = 0;
		byte[] array;
		using (MemoryStream memoryStream = new MemoryStream()) {
			using BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			int value = 1010;
			binaryWriter.Write(value);
			binaryWriter.Write(ListenPort);
			binaryWriter.Write(Main.worldName);
			HostingName = string.Empty;
			binaryWriter.Write(HostingName);
			binaryWriter.Write((ushort)Main.maxTilesX);
			binaryWriter.Write(Main.ActiveWorldFileData.HasCrimson);
			binaryWriter.Write(Main.ActiveWorldFileData.GameMode);
			binaryWriter.Write((byte)Main.maxNetPlayers);
			num = (int)memoryStream.Position;
			binaryWriter.Write((byte)0);
			binaryWriter.Write(Main.ActiveWorldFileData.IsHardMode);
			binaryWriter.Flush();
			array = memoryStream.ToArray();
		}

#if NETCORE
		while (!token.IsCancellationRequested) {
#else
		while (true) {
#endif
			int num2 = 0;
			for (int i = 0; i < 255; i++) {
				if (Main.player[i].active)
					num2++;
			}

			array[num] = (byte)num2;
			if (SocialAPI.Network is NetServerSocialModule netServerSocialModule)
				netServerSocialModule.UpdateSessionMetaData();

			try {
				UdpClient obj = new UdpClient(new IPEndPoint(IPAddress.Any, 0)) {
					EnableBroadcast = true
				};

				BroadcastClient = obj;
				using (obj) {
					BroadcastClient.Send(array, array.Length, new IPEndPoint(IPAddress.Broadcast, ServerAutoFinder.BroadcastPort));
				}
			}
			catch (Exception exception) {
				CrashWatcher.ReportNetworkException(exception);
			}

			NetworkInterface[] allNetworkInterfaces = NetworkInterface.GetAllNetworkInterfaces();
			foreach (NetworkInterface networkInterface in allNetworkInterfaces) {
				if (networkInterface.OperationalStatus != OperationalStatus.Up || networkInterface.NetworkInterfaceType == NetworkInterfaceType.Loopback)
					continue;

				foreach (UnicastIPAddressInformation unicastAddress in networkInterface.GetIPProperties().UnicastAddresses) {
					IPAddress address = unicastAddress.Address;
					if (address.AddressFamily != AddressFamily.InterNetwork || IPAddress.IsLoopback(address))
						continue;

					try {
						UdpClient obj2 = new UdpClient(new IPEndPoint(address, 0)) {
							EnableBroadcast = true
						};

						BroadcastClient = obj2;
						using (obj2) {
							BindToInterface(BroadcastClient.Client, networkInterface);
							BroadcastClient.Send(array, array.Length, new IPEndPoint(IPAddress.Broadcast, ServerAutoFinder.BroadcastPort));
						}
					}
					catch (Exception exception2) {
						CrashWatcher.ReportNetworkException(exception2);
					}
				}
			}

#if NETCORE
			if (token.WaitHandle.WaitOne(1000))
				break;
#else
			Thread.Sleep(1000);
#endif
		}
	}

	[DllImport("libc", SetLastError = true)]
	private static extern int setsockopt(IntPtr socket, int level, int optname, string optval, uint optlen);

	[DllImport("libc", SetLastError = true)]
	private static extern int setsockopt(IntPtr socket, int level, int optname, ref uint optval, uint optlen);

	[DllImport("libc")]
	private static extern uint if_nametoindex(string ifname);

	private static void BindToInterface(Socket socket, NetworkInterface nic)
	{
		if (Platform.IsLinux) {
			if (setsockopt(socket.Handle, 1, 25, nic.Name, (uint)(Encoding.UTF8.GetByteCount(nic.Name) + 1)) != 0)
				throw new SocketException(Marshal.GetLastWin32Error());
		}
		else if (Platform.IsOSX) {
			uint optval = if_nametoindex(nic.Name);
			if (optval == 0)
				throw new InvalidOperationException("No interface index for " + nic.Name);

			if (setsockopt(socket.Handle, 0, 25, ref optval, 4u) != 0)
				throw new SocketException(Marshal.GetLastWin32Error());
		}
	}

	public static void StartBroadCasting()
	{
		if (broadcastThread != null)
			StopBroadCasting();

#if NETCORE
		broadcastCancellation = new CancellationTokenSource();
		var token = broadcastCancellation.Token;
		broadcastThread = new Thread(() => BroadcastThread(token));
#else
		broadcastThread = new Thread(BroadcastThread);
#endif
		broadcastThread.IsBackground = true;
		broadcastThread.Start();
	}

	public static void StopBroadCasting()
	{
		if (broadcastThread != null) {
#if NETCORE
			broadcastCancellation.Cancel();
			broadcastThread.Join();
			broadcastCancellation.Dispose();
			broadcastCancellation = null;
#else
			broadcastThread.Abort();
#endif
			broadcastThread = null;
		}

		if (BroadcastClient != null) {
			BroadcastClient.Close();
			BroadcastClient = null;
		}
	}
}
