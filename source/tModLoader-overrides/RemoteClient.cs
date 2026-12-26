using System;
using System.Threading;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Net.Sockets;
using Terraria.Testing;

namespace Terraria;

public class RemoteClient
{
	public enum ConnStatus
	{
		Free,
		Active,
		PendingTermination,
		Terminated
	}

	public int Id;
	public string Name = "Anonymous";
	public bool Kicked;
	public bool IsAnnouncementCompleted;
	public int State;
	public bool NingVerified;
	public bool NingClient;
	public bool BunnyHelloSeen;
	public bool BunnyModsSynced;
	public int TimeOutTimer;
	private volatile int _status;
	/// <summary>
	/// Indicates if specific world sections (200 x 150 tile chunks) of the world are loaded by this client. The server will sync world sections to the client as the player visits them by calling <see cref="CheckSection"/>.
	/// <br/><br/> <b>Only accessible on Server!</b>
	/// </summary>
	public bool[,] TileSections = new bool[Main.maxTilesX / 200 + 1, Main.maxTilesY / 150 + 1];
	public uint[,] TileSectionsCheckTime = new uint[Main.maxTilesX / 200 + 1, Main.maxTilesY / 150 + 1];
	public bool CheckingSections;
	public byte[] ReadBuffer;
	public float SpamProjectile;
	public float SpamAddBlock;
	public float SpamDeleteBlock;
	public float SpamWater;
	public float SpamProjectileMax = 100f;
	public float SpamAddBlockMax = 100f;
	public float SpamDeleteBlockMax = 500f;
	public float SpamWaterMax = 50f;
	private volatile bool _isReading;

	public ISocket Socket { get; private set; }

	public ConnStatus Status => (ConnStatus)_status;

	public bool IsActive => Status == ConnStatus.Active;

	public bool ReadBufferFull => NetMessage.buffer[Id].RemainingReadBufferLength < ReadBuffer.Length;

	public static event Action<int, Point> NetSectionActivated;

	public bool IsConnected()
	{
		if (IsActive)
			return Socket.IsConnected();

		return false;
	}

	public void SpamUpdate()
	{
		if (!Netplay.SpamCheck) {
			SpamProjectile = 0f;
			SpamDeleteBlock = 0f;
			SpamAddBlock = 0f;
			SpamWater = 0f;
			return;
		}

		if (SpamProjectile > SpamProjectileMax)
			NetMessage.BootPlayer(Id, NetworkText.FromKey("Net.CheatingProjectileSpam"));

		if (SpamAddBlock > SpamAddBlockMax)
			NetMessage.BootPlayer(Id, NetworkText.FromKey("Net.CheatingTileSpam"));

		if (SpamDeleteBlock > SpamDeleteBlockMax)
			NetMessage.BootPlayer(Id, NetworkText.FromKey("Net.CheatingTileRemovalSpam"));

		if (SpamWater > SpamWaterMax)
			NetMessage.BootPlayer(Id, NetworkText.FromKey("Net.CheatingLiquidSpam"));

		SpamProjectile -= 0.4f;
		if (SpamProjectile < 0f)
			SpamProjectile = 0f;

		SpamAddBlock -= 0.3f;
		if (SpamAddBlock < 0f)
			SpamAddBlock = 0f;

		SpamDeleteBlock -= 5f;
		if (SpamDeleteBlock < 0f)
			SpamDeleteBlock = 0f;

		SpamWater -= 0.2f;
		if (SpamWater < 0f)
			SpamWater = 0f;
	}

	public void SpamClear()
	{
		SpamProjectile = 0f;
		SpamAddBlock = 0f;
		SpamDeleteBlock = 0f;
		SpamWater = 0f;
	}

	/// <summary>
	/// Ensures that the specified client (<paramref name="playerIndex"/>) has the world section containing the provided <paramref name="position"/> loaded. <paramref name="fluff"/> determines how many surrounding sections will be synced at the same time.
	/// <br/><br/> The server should call this method before teleporting the player or when the player is viewing locations detached from the player, such as with Kwad Racer Drone or golf.
	/// <br/><br/> <b>Call on Server only!</b>
	/// </summary>
	public static void CheckSection(int playerIndex, Vector2 position, int fluff = 1)
	{
		RemoteClient remoteClient = Netplay.Clients[playerIndex];
		if (remoteClient.CheckingSections)
			return;

		CheckSection_ForClient(remoteClient, position, fluff);
		try {
			remoteClient.CheckingSections = true;
			for (int i = 0; i < 255; i++) {
				Player player = Main.player[i];
				if (player.active && player.spectating == playerIndex)
					CheckSection(i, position, fluff);
			}
		}
		finally {
			remoteClient.CheckingSections = false;
			// RequestTermination("Exception in RemoteClient.TryRead");
		}
	}

	private static void CheckSection_ForClient(RemoteClient client, Vector2 position, int fluff)
	{
		ActiveSections.CheckSection(position, fluff);
		int sectionX = Netplay.GetSectionX((int)(position.X / 16f));
		int sectionY = Netplay.GetSectionY((int)(position.Y / 16f));
		int num = 0;
		for (int i = sectionX - fluff; i < sectionX + fluff + 1; i++) {
			for (int j = sectionY - fluff; j < sectionY + fluff + 1; j++) {
				if (i >= 0 && i < Main.maxSectionsX && j >= 0 && j < Main.maxSectionsY) {
					bool num2 = client.IsSectionActive(new Point(i, j));
					client.TileSectionsCheckTime[i, j] = Main.GameUpdateCount;
					if (!num2)
						RemoteClient.NetSectionActivated(client.Id, new Point(i, j));

					if (!client.TileSections[i, j])
						num++;
				}
			}
		}

		if (num <= 0)
			return;

		int number = num;
		NetMessage.SendData(9, client.Id, -1, Lang.inter[44].ToNetworkText(), number);
		for (int k = sectionX - fluff; k < sectionX + fluff + 1; k++) {
			for (int l = sectionY - fluff; l < sectionY + fluff + 1; l++) {
				NetMessage.SendSection(client.Id, k, l);
			}
		}
	}

	public bool SectionRange(int size, int firstX, int firstY)
	{
		for (int i = 0; i < 4; i++) {
			int num = firstX;
			int num2 = firstY;
			if (i == 1)
				num += size;

			if (i == 2)
				num2 += size;

			if (i == 3) {
				num += size;
				num2 += size;
			}

			int sectionX = Netplay.GetSectionX(num);
			int sectionY = Netplay.GetSectionY(num2);
			if (TileSections[sectionX, sectionY])
				return true;
		}

		return false;
	}

	public bool IsSectionActive(Point sectionCoords)
	{
		sectionCoords = sectionCoords.ClampSectionCoords();
		return TileSectionsCheckTime[sectionCoords.X, sectionCoords.Y] + ActiveSections.SectionInactiveTime >= Main.GameUpdateCount;
	}

	public void Activate(ISocket socket)
	{
		Socket = socket;
		ConnStatus connStatus = (ConnStatus)Interlocked.CompareExchange(ref _status, 1, 0);
		Invariant.Assert(connStatus == ConnStatus.Free, "Activated client slot {0} in state {1}", Id, connStatus);
	}

	public void RequestTermination(string reason)
	{
		Interlocked.CompareExchange(ref _status, 2, 1);
		ModNet.Log(Id, "Terminating: " + reason);
	}

	public void ApproveTermination()
	{
		State = 0;
		Interlocked.CompareExchange(ref _status, 3, 2);
	}

	public void Reset()
	{
		if (Socket != null) {
			Socket.Close();
			while (_isReading) {
				Thread.Yield();
			}
		}

		Socket = null;
		Array.Clear(TileSections, 0, TileSections.Length);
		Array.Clear(TileSectionsCheckTime, 0, TileSectionsCheckTime.Length);
		if (Id < 255)
			Main.player[Id] = new Player();

		TimeOutTimer = 0;
		State = 0;
		NingVerified = false;
		NingClient = false;
		BunnyHelloSeen = false;
		BunnyModsSynced = false;
		_isReading = false;
		Kicked = false;
		IsAnnouncementCompleted = false;
		SpamClear();
		NetMessage.buffer[Id].Reset();
		Interlocked.Exchange(ref _status, 0);
	}

	public void ServerWriteCallBack(object state)
	{
		NetMessage.buffer[Id].spamCount--;
	}

	public void Update()
	{
		if (!IsConnected()) {
			RequestTermination("Connection Lost");
		}
		else {
			if (_isReading)
				return;

			try {
				if (Socket.IsDataAvailable() && !ReadBufferFull) {
					_isReading = true;
					Socket.AsyncReceive(ReadBuffer, 0, ReadBuffer.Length, ServerReadCallBack);
				}
			}
			catch {
				_isReading = false;
				IsConnected();
				RequestTermination("Connection Lost (Exception caught from Socket.AsyncReceive)");
			}
		}
	}

	private void ServerReadCallBack(object state, int length)
	{
		if (!Netplay.Disconnect) {
			if (length == 0) {
				RequestTermination("ServerReadCallBack returned no data");
			}
			else {
				try {
					NetMessage.ReceiveBytes(ReadBuffer, length, Id);
				}
				catch {
					if (!Main.ignoreErrors)
						throw;
				}
			}
		}

		_isReading = false;
	}
}
