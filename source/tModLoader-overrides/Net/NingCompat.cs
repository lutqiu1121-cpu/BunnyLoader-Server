using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Net;

namespace Terraria;

/// <summary>
/// Compatibility layer between a dedicated server and clients launched through
/// the Ning Launcher (a Bunny Loader fork). The launcher's native code expects a
/// proof frame on the wire and later sends its mod list inside the client UUID.
/// </summary>
public static class NingCompat
{
	// The proof frame starts with the three bytes "RGN". On the wire the first
	// byte (0x52) also happens to be MessageID 82, which is why it has to be
	// intercepted before the vanilla packet state checks.
	private const string Magic = "RGN";
	private const string ServerRoleV2 = "NingLauncher/2/server";
	private const string ClientRoleV2 = "NingLauncher/2/client";
	private const string ServerRoleV1 = "NingLauncher/1/server";
	private const string ClientRoleV1 = "NingLauncher/1/client";
	private const string BunnySyncPrefix = "bunnyloader-sync:";
	private const string BunnyCsSyncPrefix = "bunnyloader-cs:";
	private const ushort BunnyModNetId = 0xB17E;
	private const ushort BunnyCsModNetId = 0xB17F;
	private const byte BunnyWelcome = 200;
	private const byte BunnyRuleCheats = 1;

	public const uint LauncherVersion = 431; // 0.5.6.6 (431)
	public const ulong GameVersion = 301763; // Terraria 1.4.6.2.1

	public static bool RequireVerifiedClient;
	public static bool EnforceBunnyMods;
	public static bool AllowBunnyTextures = true;

	public static readonly List<BunnyMod> ServerMods = new List<BunnyMod>();

	static NingCompat()
	{
		LoadConfig();
	}

	/// <summary>
	/// Reads NingServerCompat.json next to the server executable. Missing file keeps
	/// all checks disabled, preserving vanilla-compatible tModLoader behaviour.
	/// </summary>
	public static void LoadConfig()
	{
		try {
			string path = Path.Combine(AppContext.BaseDirectory, "NingServerCompat.json");
			if (!File.Exists(path)) {
				Logging.tML.Info("[NingCompat] no NingServerCompat.json; Bunny mod enforcement disabled");
				return;
			}

			using JsonDocument doc = JsonDocument.Parse(File.ReadAllText(path));
			JsonElement root = doc.RootElement;
			if (root.TryGetProperty("enforceBunnyMods", out JsonElement enforce) && enforce.ValueKind is JsonValueKind.True or JsonValueKind.False)
				EnforceBunnyMods = enforce.GetBoolean();
			if (root.TryGetProperty("requireVerifiedClient", out JsonElement require) && require.ValueKind is JsonValueKind.True or JsonValueKind.False)
				RequireVerifiedClient = require.GetBoolean();
			if (root.TryGetProperty("allowBunnyTextures", out JsonElement textures) && textures.ValueKind is JsonValueKind.True or JsonValueKind.False)
				AllowBunnyTextures = textures.GetBoolean();

			ServerMods.Clear();
			if (root.TryGetProperty("mods", out JsonElement mods) && mods.ValueKind == JsonValueKind.Array) {
				foreach (JsonElement modElement in mods.EnumerateArray()) {
					BunnyMod mod = new BunnyMod();
					if (modElement.TryGetProperty("uid", out JsonElement uid) && uid.ValueKind == JsonValueKind.String)
						mod.Uid = uid.GetString();
					if (modElement.TryGetProperty("id", out JsonElement id) && id.ValueKind == JsonValueKind.String)
						mod.Id = id.GetString();
					if (modElement.TryGetProperty("name", out JsonElement name) && name.ValueKind == JsonValueKind.String)
						mod.Name = name.GetString();
					if (modElement.TryGetProperty("version", out JsonElement version) && version.ValueKind == JsonValueKind.String)
						mod.Version = version.GetString();
					ServerMods.Add(mod);
				}
			}

			Logging.tML.Info($"[NingCompat] config loaded: enforce={EnforceBunnyMods}, requireProof={RequireVerifiedClient}, allowTextures={AllowBunnyTextures}, mods=[{string.Join(", ", ServerMods.Select(m => m.Id + "@" + m.Version))}]");
		}
		catch (Exception e) {
			Logging.tML.Warn($"[NingCompat] failed to load NingServerCompat.json: {e.Message}");
		}
	}

	public sealed class BunnyMod
	{
		public string Uid = "";
		public string Id = "";
		public string Name = "";
		public string Version = "";
	}

	public static bool IsAcceptedVanillaVersion(string clientVersion)
	{
		return clientVersion == "Terraria" + Main.curRelease;
	}

	public static bool IsBunnySyncString(string uuid)
	{
		return uuid != null && uuid.StartsWith(BunnySyncPrefix, StringComparison.Ordinal);
	}

	public static bool IsBunnyCsSyncString(string uuid)
	{
		return uuid != null && uuid.StartsWith(BunnyCsSyncPrefix, StringComparison.Ordinal);
	}

	private static bool Match(byte[] data, int offset, string text)
	{
		if (offset < 0 || offset + text.Length > data.Length)
			return false;

		for (int i = 0; i < text.Length; i++) {
			if (data[offset + i] != (byte)text[i])
				return false;
		}

		return true;
	}

	/// <summary>
	/// Sends the server proof frame. Must be called before ServerInfo (163), the
	/// same place the launcher's native client hook sends its proof.
	/// </summary>
	public static void SendServerProof(int whoAmI)
	{
		if (Main.netMode != 2 || whoAmI < 0 || whoAmI >= 255)
			return;

		RemoteClient client = Netplay.Clients[whoAmI];
		if (!client.IsConnected() || client.Socket == null)
			return;

		byte[] frame = new byte[38];
		BinaryPrimitives.WriteUInt16LittleEndian(frame.AsSpan(0), (ushort)frame.Length);
		Encoding.ASCII.GetBytes(Magic, 0, 3, frame, 2);
		Encoding.ASCII.GetBytes(ServerRoleV2, 0, ServerRoleV2.Length, frame, 5);
		BinaryPrimitives.WriteUInt32LittleEndian(frame.AsSpan(26), LauncherVersion);
		BinaryPrimitives.WriteUInt64LittleEndian(frame.AsSpan(30), GameVersion);

		try {
			NetMessage.buffer[whoAmI].spamCount++;
			client.Socket.AsyncSend(frame, 0, frame.Length, client.ServerWriteCallBack);
			Logging.tML.Info($"[NingCompat] sent server proof to client {whoAmI}");
		}
		catch (Exception e) {
			Logging.tML.Warn($"[NingCompat] failed to send server proof to client {whoAmI}: {e.Message}");
		}
	}

	/// <summary>
	/// Called at the very top of MessageBuffer.GetData. Consumes client proof
	/// frames and leaves all other packets untouched.
	/// </summary>
	public static bool HandleIncoming(int whoAmI, byte[] data, int start, int length)
	{
		if (Main.netMode != 2 || whoAmI < 0 || whoAmI >= 255)
			return false;

		if (length < 24 || start < 0 || start + length > data.Length)
			return false;

		// "RGN" (the first byte is 0x52, the same value as MessageID 82).
		if (data[start] != 0x52 || data[start + 1] != (byte)'G' || data[start + 2] != (byte)'N')
			return false;

		if (length == 24) {
			if (!Match(data, start + 3, ClientRoleV1)) {
				Logging.tML.Warn($"[NingCompat] client {whoAmI} sent invalid protocol 1 proof");
				return true;
			}

			Netplay.Clients[whoAmI].NingVerified = true;
			Netplay.Clients[whoAmI].NingClient = true;
			Logging.tML.Info($"[NingCompat] client {whoAmI} proof accepted (protocol 1)");
			return true;
		}

		if (length == 36) {
			if (!Match(data, start + 3, ClientRoleV2)) {
				Logging.tML.Warn($"[NingCompat] client {whoAmI} sent invalid protocol 2 proof role");
				return true;
			}

			uint launcher = BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(start + 24));
			ulong game = BinaryPrimitives.ReadUInt64LittleEndian(data.AsSpan(start + 28));
			if (launcher != LauncherVersion || game != GameVersion) {
				Logging.tML.Warn($"[NingCompat] client {whoAmI} proof has unsupported versions (launcher {launcher}, game {game}; expected {LauncherVersion}/{GameVersion})");
				return true;
			}

			Netplay.Clients[whoAmI].NingVerified = true;
			Netplay.Clients[whoAmI].NingClient = true;
			Logging.tML.Info($"[NingCompat] client {whoAmI} proof accepted (protocol 2, launcher {launcher}, game {game})");
			return true;
		}

		// It was an RGN frame with an unexpected size. Consume it so the vanilla
		// state checks don't see it as MessageID 82.
		Logging.tML.Warn($"[NingCompat] client {whoAmI} sent RGN frame with unexpected length {length}");
		return true;
	}

	/// <summary>
	/// Handles MessageID 68. Newer Bunny Loader clients put their mod list into
	/// the client UUID string with the "bunnyloader-sync:" prefix. The Ning
	/// launcher build in use also sends the older "bunnyloader-cs:" handshake;
	/// that handshake must receive a welcome packet before world data is sent.
	/// </summary>
	public static void HandleBunnyHello(int whoAmI, string uuid)
	{
		if (Main.netMode != 2 || whoAmI < 0 || whoAmI >= 255)
			return;

		RemoteClient client = Netplay.Clients[whoAmI];
		if (IsBunnyCsSyncString(uuid)) {
			string payload = uuid.Substring(BunnyCsSyncPrefix.Length);
			client.BunnyHelloSeen = true;
			SendBunnyWelcome(whoAmI);
			Logging.tML.Info($"[NingCompat] client {whoAmI} C# hello: {(payload.Length > 120 ? payload.Substring(0, 120) : payload)}");

			if (!EnforceBunnyMods) {
				client.BunnyModsSynced = true;
				return;
			}

			// Build 431 sends the legacy placeholder "1" when its native pack
			// inventory is empty. It cannot prove which mods are installed, so do
			// not silently treat it as a validated list when enforcement is on.
			if (payload.Length == 0 || payload == "1") {
				client.BunnyModsSynced = false;
				KickBunny(whoAmI, "启动器未提供模组版本信息，无法校验服务器模组列表。请使用同一份模组包后重试。");
				return;
			}

			// Some builds use JSON for the C# hello. Normalize it to the format
			// already validated below instead of maintaining a second parser.
			uuid = BunnySyncPrefix + payload;
		}
		else if (!IsBunnySyncString(uuid)) {
			return;
		}

		client.BunnyHelloSeen = true;

		try {
			using JsonDocument doc = JsonDocument.Parse(uuid.Substring(BunnySyncPrefix.Length));
			JsonElement root = doc.RootElement;

			int textures = 0;
			if (root.TryGetProperty("textures", out JsonElement texturesElement) && texturesElement.TryGetInt32(out int parsedTextures))
				textures = parsedTextures;

			string code = null;
			if (root.TryGetProperty("code", out JsonElement codeElement) && codeElement.ValueKind == JsonValueKind.String)
				code = codeElement.GetString();

			List<BunnyMod> clientMods = new List<BunnyMod>();
			if (root.TryGetProperty("mods", out JsonElement modsElement) && modsElement.ValueKind == JsonValueKind.Array) {
				foreach (JsonElement modElement in modsElement.EnumerateArray()) {
					BunnyMod mod = new BunnyMod();
					if (modElement.TryGetProperty("uid", out JsonElement uidElement) && uidElement.ValueKind == JsonValueKind.String)
						mod.Uid = uidElement.GetString();
					if (modElement.TryGetProperty("id", out JsonElement idElement) && idElement.ValueKind == JsonValueKind.String)
						mod.Id = idElement.GetString();
					if (modElement.TryGetProperty("name", out JsonElement nameElement) && nameElement.ValueKind == JsonValueKind.String)
						mod.Name = nameElement.GetString();
					if (modElement.TryGetProperty("version", out JsonElement versionElement) && versionElement.ValueKind == JsonValueKind.String)
						mod.Version = versionElement.GetString();
					clientMods.Add(mod);
				}
			}

			Logging.tML.Info($"[NingCompat] client {whoAmI} bunny hello: {clientMods.Count} mods, {textures} textures, code {(string.IsNullOrEmpty(code) ? "<none>" : code)}");

			if (textures > 0 && !AllowBunnyTextures) {
				KickBunny(whoAmI, "本服务器不允许使用材质包，请关闭材质包后再加入。");
				return;
			}

			if (!EnforceBunnyMods) {
				client.BunnyModsSynced = true;
				return;
			}

			bool sameOrder = ServerMods.Count == clientMods.Count && ServerMods.Select((m, i) => m.Uid == clientMods[i].Uid && m.Version == clientMods[i].Version).All(v => v);
			if (!sameOrder) {
				bool sameSet = ServerMods.Count == clientMods.Count &&
					ServerMods.All(m => clientMods.Any(c => c.Uid == m.Uid && c.Version == m.Version));
				SendBunnySyncPlan(whoAmI);
				KickBunny(whoAmI, sameSet ? "双方模组仅加载顺序不同，请同步服务器模组后重新加入。" : "双方模组不同，请同步服务器模组后重新加入。");
				return;
			}

			client.BunnyModsSynced = true;
		}
		catch (Exception e) {
			client.BunnyModsSynced = false;
			Logging.tML.Warn($"[NingCompat] client {whoAmI} sent invalid bunny hello: {e.Message}");
		}
	}

	public static bool IsReadyToJoin(int whoAmI)
	{
		if (Main.netMode != 2 || whoAmI < 0 || whoAmI >= 255)
			return true;

		RemoteClient client = Netplay.Clients[whoAmI];
		if (EnforceBunnyMods && !client.BunnyModsSynced)
			return false;

		if (RequireVerifiedClient && !client.NingVerified)
			return false;

		return true;
	}

	public static void KickNotReady(int whoAmI)
	{
		string reason = RequireVerifiedClient && !Netplay.Clients[whoAmI].NingVerified
			? "本服务器仅允许柠版泰拉启动器客户端加入。"
			: "请等待模组同步完成后再加入。";
		KickBunny(whoAmI, reason);
	}

	private static void KickBunny(int whoAmI, string reason)
	{
		NetMessage.BootPlayer(whoAmI, NetworkText.FromLiteral(reason));
	}

	private static void SendBunnySyncPlan(int whoAmI)
	{
		var payload = new {
			k = "sync-plan",
			mods = ServerMods.Select(m => new { uid = m.Uid, id = m.Id, name = m.Name, version = m.Version }).ToArray()
		};

		SendBunnyJson(whoAmI, JsonSerializer.Serialize(payload));
	}

	public static void SendBunnyJson(int whoAmI, string json)
	{
		if (Main.netMode != 2 || whoAmI < 0 || whoAmI >= 255)
			return;

		NetPacket packet = new NetPacket(BunnyModNetId, 65000);
		packet.Writer.Write(json);
		packet.ShrinkToFit();
		NetManager.Instance.SendToClient(packet, whoAmI);
	}

	/// <summary>
	/// Sends the native Bunny Loader welcome on its C# NetModule channel. The
	/// launcher refuses MessageID 7 (world data) until it has seen this packet.
	/// </summary>
	public static void SendBunnyWelcome(int whoAmI)
	{
		if (Main.netMode != 2 || whoAmI < 0 || whoAmI >= 255 || Netplay.Clients[whoAmI].Socket == null)
			return;

		NetPacket packet = new NetPacket(BunnyCsModNetId, 2);
		packet.Writer.Write(BunnyWelcome);
		packet.Writer.Write(BunnyRuleCheats);
		packet.ShrinkToFit();
		NetManager.Instance.SendToClient(packet, whoAmI);
		Logging.tML.Info($"[NingCompat] sent C# welcome to client {whoAmI}");
	}
}
