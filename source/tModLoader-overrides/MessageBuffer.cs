using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics.PackedVector;
using Terraria.Audio;
using Terraria.Chat;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.GameContent.Achievements;
using Terraria.GameContent.Creative;
using Terraria.GameContent.Events;
using Terraria.GameContent.Golf;
using Terraria.GameContent.Tile_Entities;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.Localization;
using Terraria.Map;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.Net;
using Terraria.Net.Sockets;
using Terraria.Social;
using Terraria.Social.Steam;
using Terraria.Testing;
using Terraria.UI;
using LegacySoundStyle = Terraria.Audio.SoundStyle;

namespace Terraria;

public class MessageBuffer
{
	public const int readBufferMax = 131070;
	public const int writeBufferMax = 131070;
	public bool broadcast;
	public byte[] readBuffer = new byte[131070];
	public byte[] writeBuffer = new byte[131070];
	public bool writeLocked;
	public int messageLength;
	public int totalData;
	public int whoAmI;
	public int spamCount;
	public int maxSpam;
	public bool checkBytes;
	public MemoryStream readerStream;
	public MemoryStream writerStream;
	public BinaryReader reader;
	public BinaryWriter writer;
	public PacketHistory History = new PacketHistory();
	private float[] _temporaryProjectileAI = new float[Projectile.maxAI];
	private float[] _temporaryNPCAI = new float[NPC.maxAI];

	public int RemainingReadBufferLength => readBuffer.Length - totalData;

	public static event TileChangeReceivedEvent OnTileChangeReceived;

	public void Reset()
	{
		Array.Clear(readBuffer, 0, readBuffer.Length);
		Array.Clear(writeBuffer, 0, writeBuffer.Length);
		writeLocked = false;
		messageLength = 0;
		totalData = 0;
		spamCount = 0;
		broadcast = false;
		checkBytes = false;
		ResetReader();
		ResetWriter();
	}

	public void ResetReader()
	{
		if (readerStream != null)
			readerStream.Close();

		readerStream = new MemoryStream(readBuffer);
		reader = new BinaryReader(readerStream);
	}

	public void ResetWriter()
	{
		if (writerStream != null)
			writerStream.Close();

		writerStream = new MemoryStream(writeBuffer);
		writer = new BinaryWriter(writerStream);
	}

	private float[] ReUseTemporaryProjectileAI()
	{
		for (int i = 0; i < _temporaryProjectileAI.Length; i++) {
			_temporaryProjectileAI[i] = 0f;
		}

		return _temporaryProjectileAI;
	}

	private float[] ReUseTemporaryNPCAI()
	{
		for (int i = 0; i < _temporaryNPCAI.Length; i++) {
			_temporaryNPCAI[i] = 0f;
		}

		return _temporaryNPCAI;
	}

	public void GetData(int start, int length, out int messageType)
	{
		if (whoAmI < 256)
			Netplay.Clients[whoAmI].TimeOutTimer = 0;
		else
			Netplay.Connection.TimeOutTimer = 0;

		byte b = 0;
		int num = 0;
		num = start + 1;
		b = (byte)(messageType = readBuffer[start]);

		if (NingCompat.HandleIncoming(whoAmI, readBuffer, start, length))
			return;

		if (ModNet.DetailedLogging)
			ModNet.Debug(whoAmI, $"GetData {MessageID.GetName(b)}({b}), {length+2}");

		/*
		if (b >= MessageID.Count)
			return;
		*/

		Main.ActiveNetDiagnosticsUI.CountReadMessage(b, length);
		if (Main.netMode == 1 && Netplay.Connection.StatusMax > 0)
			Netplay.Connection.StatusCount++;

		if (Main.verboseNetplay) {
			for (int i = start; i < start + length; i++) {
			}

			for (int j = start; j < start + length; j++) {
				_ = readBuffer[j];
			}
		}

		if (Main.netMode == 2 && b != 38 && Netplay.Clients[whoAmI].State == -1) {
			NetMessage.TrySendData(2, whoAmI, -1, Lang.mp[1].ToNetworkText());
			return;
		}

		if (Main.netMode == 2) {
			//TML: Added 'b < 250' check.
			if (Netplay.Clients[whoAmI].State < 10 && b > 12 && b != 93 && b != 164 && b != 16 && b != 42 && b != 50 && b != 38 && b != 68 && b != 147 && b != 161 && b < 250)
				NetMessage.BootPlayer(whoAmI, Lang.mp[2].ToNetworkText());

			if (Netplay.Clients[whoAmI].State == 0 && b != 1)
				NetMessage.BootPlayer(whoAmI, Lang.mp[2].ToNetworkText());
		}

		if (reader == null)
			ResetReader();

		reader.BaseStream.Position = num;

		if (ModNet.HijackGetData(ref b, ref reader, whoAmI))
			return;

		switch (b) {
			case 1: {
				if (Main.netMode != 2)
					break;

				NetServerSocialModule netServerSocialModule = SocialAPI.Network as NetServerSocialModule;
				RemoteAddress remoteAddress = Netplay.Clients[whoAmI].Socket.GetRemoteAddress();
				if (netServerSocialModule != null && netServerSocialModule.ShouldBlockAsNotFriends(remoteAddress)) {
					NetMessage.TrySendData(2, whoAmI, -1, NetworkText.FromKey("Net.SteamHostOnlyAllowsFriends"));
				}
				else if (Main.dedServ && Netplay.IsBanned(remoteAddress)) {
					NetMessage.TrySendData(2, whoAmI, -1, Lang.mp[3].ToNetworkText());
				}
				else {
					if (Netplay.Clients[whoAmI].State != 0)
						break;

					string clientVersion = reader.ReadString();

					/*
					if (reader.ReadString() == "Terraria" + 329) {
					*/
					if (ModNet.IsClientCompatible(clientVersion, out ModNet.isModdedClient[whoAmI], out var kickMsg)) {
						if (string.IsNullOrEmpty(Netplay.ServerPassword)) {
							Netplay.Clients[whoAmI].State = 1;

							if (ModNet.isModdedClient[whoAmI]) {
								ModNet.SyncMods(whoAmI);
								return;
							}

							NetMessage.TrySendData(3, whoAmI);
						}
						else {
							Netplay.Clients[whoAmI].State = -1;
							NetMessage.TrySendData(37, whoAmI);
						}
					}
					else {
						/*
						NetMessage.TrySendData(2, whoAmI, -1, Lang.mp[4].ToNetworkText());
						*/
						NetMessage.TrySendData(2, whoAmI, -1, NetworkText.FromLiteral(Lang.mp[4].Value + $"\n({kickMsg})"));
					}
				}

				break;
			}
			case 2: {
				if (Main.netMode != 1)
					break;

				NetworkText networkText = NetworkText.Deserialize(reader);
				if (Main.autoPass && networkText.IsFromKey("LegacyMultiplayer.1")) {
					Main.QueueMainThreadAction(delegate {
						NetMessage.buffer[256].Reset();
						Netplay.Connection = new RemoteServer {
							ReadBuffer = new byte[1024]
						};

						Netplay.Connection.Socket.Close();
						Main.autoPass = false;
						Main.LocalModeServer = false;
						Main.menuMode = 10;
						Netplay.StartTcpClient();
					});
				}
				else {
					Netplay.Disconnect = true;
					Main.statusText = networkText.ToString();

					// Added by TML.
					Main.menuMode = MenuID.MultiplayerJoining;
				}

				break;
			}
			case 3:
				if (Main.netMode == 1) {
					if (Netplay.Connection.State == 1)
						Netplay.Connection.State = 2;

					int num204 = reader.ReadByte();
					bool value3 = reader.ReadBoolean();
					Netplay.Connection.ServerSpecialFlags[2] = value3;
					if (num204 != Main.myPlayer) {
						Main.player[num204] = Main.ActivePlayerFileData.Player;
						Main.player[Main.myPlayer] = new Player();
					}

					Main.player[num204].whoAmI = num204;
					Main.myPlayer = num204;
					Player player18 = Main.player[num204];
					NetMessage.TrySendData(4, -1, -1, null, num204);
					NetMessage.TrySendData(68, -1, -1, null, num204);
					NetMessage.TrySendData(16, -1, -1, null, num204);
					NetMessage.TrySendData(42, -1, -1, null, num204);
					NetMessage.TrySendData(50, -1, -1, null, num204);
					NetMessage.TrySendData(147, -1, -1, null, num204, player18.CurrentLoadoutIndex);
					NetMessage.TrySendData(164, -1, -1, null, num204);
					for (int num205 = 0; num205 < 59; num205++) {
						NetMessage.TrySendData(5, -1, -1, null, num204, PlayerItemSlotID.Inventory0 + num205);
					}

					TrySendingItemArray(num204, player18.armor, PlayerItemSlotID.Armor0);
					TrySendingItemArray(num204, player18.dye, PlayerItemSlotID.Dye0);
					TrySendingItemArray(num204, player18.miscEquips, PlayerItemSlotID.Misc0);
					TrySendingItemArray(num204, player18.miscDyes, PlayerItemSlotID.MiscDye0);
					TrySendingItemArray(num204, player18.bank.item, PlayerItemSlotID.Bank1_0);
					TrySendingItemArray(num204, player18.bank2.item, PlayerItemSlotID.Bank2_0);
					NetMessage.TrySendData(5, -1, -1, null, num204, PlayerItemSlotID.TrashItem);
					TrySendingItemArray(num204, player18.bank3.item, PlayerItemSlotID.Bank3_0);
					TrySendingItemArray(num204, player18.bank4.item, PlayerItemSlotID.Bank4_0);
					TrySendingItemArray(num204, player18.Loadouts[0].Armor, PlayerItemSlotID.Loadout1_Armor_0);
					TrySendingItemArray(num204, player18.Loadouts[0].Dye, PlayerItemSlotID.Loadout1_Dye_0);
					TrySendingItemArray(num204, player18.Loadouts[1].Armor, PlayerItemSlotID.Loadout2_Armor_0);
					TrySendingItemArray(num204, player18.Loadouts[1].Dye, PlayerItemSlotID.Loadout2_Dye_0);
					TrySendingItemArray(num204, player18.Loadouts[2].Armor, PlayerItemSlotID.Loadout3_Armor_0);
					TrySendingItemArray(num204, player18.Loadouts[2].Dye, PlayerItemSlotID.Loadout3_Dye_0);
					if (!string.IsNullOrWhiteSpace(Netplay.HostToken))
						NetMessage.TrySendData(161, -1, -1, NetworkText.FromLiteral(Netplay.HostToken));


					PlayerLoader.SyncPlayer(player18, -1, -1, true);

					NetMessage.TrySendData(6);
					if (Netplay.Connection.State == 2)
						Netplay.Connection.State = 3;
				}
				break;
			case 4: {
				int num92 = reader.ReadByte();
				if (Main.netMode == 2)
					num92 = whoAmI;

				if (num92 == Main.myPlayer && !Main.ServerSideCharacter)
					break;

				Player player8 = Main.player[num92];
				player8.whoAmI = num92;
				player8.skinVariant = reader.ReadByte();
				player8.skinVariant = (int)MathHelper.Clamp(player8.skinVariant, 0f, PlayerVariantID.Count - 1);
				player8.voiceVariant = reader.ReadByte();
				player8.voiceVariant = Utils.Clamp(player8.voiceVariant, 1, 4);
				player8.voicePitchOffset = reader.ReadSingle();
				if (float.IsNaN(player8.voicePitchOffset))
					player8.voicePitchOffset = 0f;

				player8.voicePitchOffset = Utils.Clamp(player8.voicePitchOffset, -1f, 1f);
				player8.hair = reader.ReadByte();
				if (player8.hair >= HairLoader.Count)
					player8.hair = 0;

				player8.name = reader.ReadString().Trim().Trim();
				player8.hairDye = reader.ReadByte();
				ReadAccessoryVisibility(reader, player8.hideVisibleAccessory);
				player8.hideMisc = reader.ReadByte();
				player8.hairColor = reader.ReadRGB();
				player8.skinColor = reader.ReadRGB();
				player8.eyeColor = reader.ReadRGB();
				player8.shirtColor = reader.ReadRGB();
				player8.underShirtColor = reader.ReadRGB();
				player8.pantsColor = reader.ReadRGB();
				player8.shoeColor = reader.ReadRGB();
				BitsByte bitsByte24 = reader.ReadByte();
				player8.difficulty = 0;
				if (bitsByte24[0])
					player8.difficulty = 1;

				if (bitsByte24[1])
					player8.difficulty = 2;

				if (bitsByte24[3])
					player8.difficulty = 3;

				if (player8.difficulty > 3)
					player8.difficulty = 3;

				player8.extraAccessory = bitsByte24[2];
				BitsByte bitsByte25 = reader.ReadByte();
				player8.UsingBiomeTorches = bitsByte25[0];
				player8.happyFunTorchTime = bitsByte25[1];
				player8.unlockedBiomeTorches = bitsByte25[2];
				player8.unlockedSuperCart = bitsByte25[3];
				player8.enabledSuperCart = bitsByte25[4];
				BitsByte bitsByte26 = reader.ReadByte();
				player8.usedAegisCrystal = bitsByte26[0];
				player8.usedAegisFruit = bitsByte26[1];
				player8.usedArcaneCrystal = bitsByte26[2];
				player8.usedGalaxyPearl = bitsByte26[3];
				player8.usedGummyWorm = bitsByte26[4];
				player8.usedAmbrosia = bitsByte26[5];
				player8.ateArtisanBread = bitsByte26[6];
				if (Main.netMode != 2)
					break;

				bool flag9 = false;
				if (Netplay.Clients[whoAmI].State < 10) {
					for (int num93 = 0; num93 < 255; num93++) {
						if (num93 != num92 && player8.name == Main.player[num93].name && Netplay.Clients[num93].IsActive)
							flag9 = true;
					}
				}

				if (flag9) {
					NetMessage.TrySendData(2, whoAmI, -1, NetworkText.FromKey(Lang.mp[5].Key, player8.name));
				}
				else if (player8.name.Length > Player.nameLen) {
					NetMessage.TrySendData(2, whoAmI, -1, NetworkText.FromKey("Net.NameTooLong"));
				}
				else if (player8.name == "") {
					NetMessage.TrySendData(2, whoAmI, -1, NetworkText.FromKey("Net.EmptyName"));
				}
				else if (player8.difficulty == 3 && !Main.IsJourneyMode) {
					NetMessage.TrySendData(2, whoAmI, -1, NetworkText.FromKey("Net.PlayerIsCreativeAndWorldIsNotCreative"));
				}
				else if (player8.difficulty != 3 && Main.IsJourneyMode) {
					NetMessage.TrySendData(2, whoAmI, -1, NetworkText.FromKey("Net.PlayerIsNotCreativeAndWorldIsCreative"));
				}
				else {
					Netplay.Clients[whoAmI].Name = player8.name;
					Netplay.Clients[whoAmI].Name = player8.name;
					NetMessage.TrySendData(4, -1, whoAmI, null, num92);
				}

				break;
			}
			case 5: {
				int num25 = reader.ReadByte();
				int num26 = reader.ReadInt16();
				int stack2 = reader.ReadInt16();
				int prefixWeWant = reader.ReadByte();
				int type4 = reader.ReadInt16();
				Item item = new Item();
				if (type4 < 0 || type4 >= ItemLoader.ItemCount) {
					Logging.tML.Warn($"[NingCompat] client {whoAmI} item slot {num26} has unknown type {type4} (server item count {ItemLoader.ItemCount}); packet={BitConverter.ToString(readBuffer, start, Math.Min(length, 32))}");
					item.SetDefaults(0);
				}
				else {
					try {
						item.SetDefaults(type4);
					}
					catch (Exception e) {
						Logging.tML.Warn($"[NingCompat] client {whoAmI} item slot {num26} type {type4} failed defaults; packet={BitConverter.ToString(readBuffer, start, Math.Min(length, 32))}; {e}");
						item.SetDefaults(0);
					}
				}
				item.stack = stack2;
				item.Prefix(prefixWeWant);
				BitsByte bitsByte18 = reader.ReadByte();
				bool favorited = bitsByte18[0];
				bool flag2 = bitsByte18[1];
				if (Main.netMode == 2)
					num25 = whoAmI;

				if (num25 == Main.myPlayer && !Main.ServerSideCharacter && !Main.player[num25].HasLockedInventory())
					break;

				Player player4 = Main.player[num25];
				lock (player4) {
					PlayerItemSlotID.SlotReference slot = new PlayerItemSlotID.SlotReference(player4, num26);
					PlayerItemSlotID.SlotReference slotReference = new PlayerItemSlotID.SlotReference(Main.clientPlayer, num26);
					/*
					Item item = new Item();
					item.SetDefaults(type4);
					item.stack = stack2;
					item.Prefix(prefixWeWant);
					*/
					item.favorited = favorited;
					slot.Item = item;
					if (num25 == Main.myPlayer && !Main.ServerSideCharacter)
						slotReference.Item = item.Clone();

					if (num26 >= PlayerItemSlotID.Bank4_0 && num26 < PlayerItemSlotID.Loadout1_Armor_0) {
						if (Main.netMode == 1 && player4.disableVoidBag == num26 - PlayerItemSlotID.Bank4_0)
							player4.disableVoidBag = -1;
					}
					else if (num26 <= 58) {
						if (num25 == Main.myPlayer && num26 == 58)
							Main.mouseItem = item.Clone();

						if (num25 == Main.myPlayer && Main.netMode == 1)
							Main.player[num25].inventoryChestStack[num26] = false;
					}

					if (Main.netMode == 1 && num25 == Main.myPlayer && flag2)
						ItemSlot.IndicateBlockedSlot(slot);

					bool[] canRelay = PlayerItemSlotID.CanRelay;
					if (Main.netMode == 2 && num25 == whoAmI && canRelay.IndexInRange(num26) && canRelay[num26])
						NetMessage.TrySendData(5, -1, whoAmI, null, num25, num26);

					break;
				}
			}
			case 6:
				if (Main.netMode == 2) {
					Logging.tML.Info($"[NingCompat] case6 client {whoAmI} verified={Netplay.Clients[whoAmI].NingVerified} helloSeen={Netplay.Clients[whoAmI].BunnyHelloSeen} synced={Netplay.Clients[whoAmI].BunnyModsSynced}");
					if (!NingCompat.IsReadyToJoin(whoAmI)) {
						NingCompat.KickNotReady(whoAmI);
						break;
					}
					if (Netplay.Clients[whoAmI].State == 1)
						Netplay.Clients[whoAmI].State = 2;

					NetMessage.TrySendData(7, whoAmI);
					Main.SyncAnInvasion(whoAmI);
				}
				break;
			case 7: {
				if (Main.netMode != 1)
					break;

				Main.time = reader.ReadInt32();
				BitsByte bitsByte6 = reader.ReadByte();
				Main.dayTime = bitsByte6[0];
				Main.bloodMoon = bitsByte6[1];
				Main.eclipse = bitsByte6[2];
				Main.moonPhase = reader.ReadByte();
				Main.maxTilesX = reader.ReadInt16();
				Main.maxTilesY = reader.ReadInt16();
				Main.spawnTileX = reader.ReadInt16();
				Main.spawnTileY = reader.ReadInt16();
				Main.worldSurface = reader.ReadInt16();
				Main.rockLayer = reader.ReadInt16();
				Main.ActiveWorldFileData.WorldId = reader.ReadInt32();
				Main.worldName = reader.ReadString();
				Main.GameMode = reader.ReadByte();
				Main.ActiveWorldFileData.UniqueId = new Guid(reader.ReadBytes(16));
				Main.ActiveWorldFileData.WorldGeneratorVersion = reader.ReadUInt64();
				Main.moonType = reader.ReadByte();
				WorldGen.setBG(0, reader.ReadByte());
				WorldGen.setBG(10, reader.ReadByte());
				WorldGen.setBG(11, reader.ReadByte());
				WorldGen.setBG(12, reader.ReadByte());
				WorldGen.setBG(1, reader.ReadByte());
				WorldGen.setBG(2, reader.ReadByte());
				WorldGen.setBG(3, reader.ReadByte());
				WorldGen.setBG(4, reader.ReadByte());
				WorldGen.setBG(5, reader.ReadByte());
				WorldGen.setBG(6, reader.ReadByte());
				WorldGen.setBG(7, reader.ReadByte());
				WorldGen.setBG(8, reader.ReadByte());
				WorldGen.setBG(9, reader.ReadByte());
				Main.iceBackStyle = reader.ReadByte();
				Main.jungleBackStyle = reader.ReadByte();
				Main.hellBackStyle = reader.ReadByte();
				Main.windSpeedTarget = reader.ReadSingle();
				Main.numClouds = reader.ReadByte();
				for (int k = 0; k < 3; k++) {
					Main.treeX[k] = reader.ReadInt32();
				}

				for (int l = 0; l < 4; l++) {
					Main.treeStyle[l] = reader.ReadByte();
				}

				for (int m = 0; m < 3; m++) {
					Main.caveBackX[m] = reader.ReadInt32();
				}

				for (int n = 0; n < 4; n++) {
					Main.caveBackStyle[n] = reader.ReadByte();
				}

				WorldGen.TreeTops.SyncReceive(reader);
				WorldGen.BackgroundsCache.UpdateCache();
				Main.maxRaining = reader.ReadSingle();
				Main.raining = Main.maxRaining > 0f;
				BitsByte bitsByte7 = reader.ReadByte();
				WorldGen.shadowOrbSmashed = bitsByte7[0];
				NPC.downedBoss1 = bitsByte7[1];
				NPC.downedBoss2 = bitsByte7[2];
				NPC.downedBoss3 = bitsByte7[3];
				Main.hardMode = bitsByte7[4];
				NPC.downedClown = bitsByte7[5];
				Main.ServerSideCharacter = bitsByte7[6];
				NPC.downedPlantBoss = bitsByte7[7];
				if (Main.ServerSideCharacter)
					Main.ActivePlayerFileData.MarkAsServerSide();

				BitsByte bitsByte8 = reader.ReadByte();
				NPC.downedMechBoss1 = bitsByte8[0];
				NPC.downedMechBoss2 = bitsByte8[1];
				NPC.downedMechBoss3 = bitsByte8[2];
				NPC.downedMechBossAny = bitsByte8[3];
				Main.cloudBGActive = (bitsByte8[4] ? 1 : 0);
				WorldGen.crimson = bitsByte8[5];
				Main.pumpkinMoon = bitsByte8[6];
				Main.snowMoon = bitsByte8[7];
				BitsByte bitsByte9 = reader.ReadByte();
				Main.fastForwardTimeToDawn = bitsByte9[1];
				Main.UpdateTimeRate();
				bool num13 = bitsByte9[2];
				NPC.downedSlimeKing = bitsByte9[3];
				NPC.downedQueenBee = bitsByte9[4];
				NPC.downedFishron = bitsByte9[5];
				NPC.downedMartians = bitsByte9[6];
				NPC.downedAncientCultist = bitsByte9[7];
				BitsByte bitsByte10 = reader.ReadByte();
				NPC.downedMoonlord = bitsByte10[0];
				NPC.downedHalloweenKing = bitsByte10[1];
				NPC.downedHalloweenTree = bitsByte10[2];
				NPC.downedChristmasIceQueen = bitsByte10[3];
				NPC.downedChristmasSantank = bitsByte10[4];
				NPC.downedChristmasTree = bitsByte10[5];
				NPC.downedGolemBoss = bitsByte10[6];
				BirthdayParty.ManualParty = bitsByte10[7];
				BitsByte bitsByte11 = reader.ReadByte();
				NPC.downedPirates = bitsByte11[0];
				NPC.downedFrost = bitsByte11[1];
				NPC.downedGoblins = bitsByte11[2];
				Sandstorm.Happening = bitsByte11[3];
				DD2Event.Ongoing = bitsByte11[4];
				DD2Event.DownedInvasionT1 = bitsByte11[5];
				DD2Event.DownedInvasionT2 = bitsByte11[6];
				DD2Event.DownedInvasionT3 = bitsByte11[7];
				BitsByte bitsByte12 = reader.ReadByte();
				NPC.combatBookWasUsed = bitsByte12[0];
				LanternNight.ManualLanterns = bitsByte12[1];
				NPC.downedTowerSolar = bitsByte12[2];
				NPC.downedTowerVortex = bitsByte12[3];
				NPC.downedTowerNebula = bitsByte12[4];
				NPC.downedTowerStardust = bitsByte12[5];
				Main.forceHalloweenForToday = bitsByte12[6];
				Main.forceXMasForToday = bitsByte12[7];
				BitsByte bitsByte13 = reader.ReadByte();
				NPC.boughtCat = bitsByte13[0];
				NPC.boughtDog = bitsByte13[1];
				NPC.boughtBunny = bitsByte13[2];
				NPC.freeCake = bitsByte13[3];
				Main.drunkWorld = bitsByte13[4];
				NPC.downedEmpressOfLight = bitsByte13[5];
				NPC.downedQueenSlime = bitsByte13[6];
				Main.getGoodWorld = bitsByte13[7];
				BitsByte bitsByte14 = reader.ReadByte();
				Main.tenthAnniversaryWorld = bitsByte14[0];
				Main.dontStarveWorld = bitsByte14[1];
				NPC.downedDeerclops = bitsByte14[2];
				Main.notTheBeesWorld = bitsByte14[3];
				Main.remixWorld = bitsByte14[4];
				NPC.unlockedSlimeBlueSpawn = bitsByte14[5];
				NPC.combatBookVolumeTwoWasUsed = bitsByte14[6];
				NPC.peddlersSatchelWasUsed = bitsByte14[7];
				BitsByte bitsByte15 = reader.ReadByte();
				NPC.unlockedSlimeGreenSpawn = bitsByte15[0];
				NPC.unlockedSlimeOldSpawn = bitsByte15[1];
				NPC.unlockedSlimePurpleSpawn = bitsByte15[2];
				NPC.unlockedSlimeRainbowSpawn = bitsByte15[3];
				NPC.unlockedSlimeRedSpawn = bitsByte15[4];
				NPC.unlockedSlimeYellowSpawn = bitsByte15[5];
				NPC.unlockedSlimeCopperSpawn = bitsByte15[6];
				Main.fastForwardTimeToDusk = bitsByte15[7];
				BitsByte bitsByte16 = reader.ReadByte();
				Main.noTrapsWorld = bitsByte16[0];
				Main.zenithWorld = bitsByte16[1];
				NPC.unlockedTruffleSpawn = bitsByte16[2];
				Main.vampireSeed = bitsByte16[3];
				Main.infectedSeed = bitsByte16[4];
				Main.teamBasedSpawnsSeed = bitsByte16[5];
				Main.skyblockWorld = bitsByte16[6];
				Main.dualDungeonsSeed = bitsByte16[7];
				if (!(Netplay.Connection.Socket is SocialSocket) && !Main.LocalModeServer) {
					bool flag = false;
					if (Main.RecentServer[0].HardMode != Main.hardMode) {
						Main.RecentServer[0].HardMode = Main.hardMode;
						flag = true;
					}

					if (Main.RecentServer[0].SkyWorldSeed != Main.skyblockWorld) {
						Main.RecentServer[0].SkyWorldSeed = Main.skyblockWorld;
						flag = true;
					}

					if (flag)
						Main.SaveRecent();
				}

				BitsByte bitsByte17 = reader.ReadByte();
				WorldGen.Skyblock.lowTiles = bitsByte17[0];
				Main.forceHalloweenForever = bitsByte17[1];
				Main.forceXMasForever = bitsByte17[2];
				Main.moreLightningSeed = bitsByte17[3];
				Main.noLightningSeed = bitsByte17[4];
				Main.noSpidersSeed = bitsByte17[5];
				Main.sundialCooldown = reader.ReadByte();
				Main.moondialCooldown = reader.ReadByte();
				WorldGen.SavedOreTiers.Copper = reader.ReadInt16();
				WorldGen.SavedOreTiers.Iron = reader.ReadInt16();
				WorldGen.SavedOreTiers.Silver = reader.ReadInt16();
				WorldGen.SavedOreTiers.Gold = reader.ReadInt16();
				WorldGen.SavedOreTiers.Cobalt = reader.ReadInt16();
				WorldGen.SavedOreTiers.Mythril = reader.ReadInt16();
				WorldGen.SavedOreTiers.Adamantite = reader.ReadInt16();
				if (num13)
					Main.StartSlimeRain(announce: false);
				else
					Main.StopSlimeRain();

				Main.invasionType = reader.ReadSByte();
				Main.LobbyId = reader.ReadUInt64();
				Sandstorm.IntendedSeverity = reader.ReadSingle();
				ExtraSpawnPointManager.Read(reader, networking: true);
				Main.dungeonX = reader.ReadInt16();
				Main.dungeonY = reader.ReadInt16();


				if (Netplay.Connection.State == 3) {
					Main.windSpeedCurrent = Main.windSpeedTarget;
					Netplay.Connection.State = 4;
				}

				Main.checkHalloween();
				Main.checkXMas();
				break;
			}
			case 8: {
				if (Main.netMode != 2)
					break;

				NetMessage.TrySendData(7, whoAmI);
				int num45 = reader.ReadInt32();
				int num46 = reader.ReadInt32();
				int num47 = reader.ReadByte();
				bool flag5 = true;
				if (num45 == -1 || num46 == -1)
					flag5 = false;
				else if (num45 < 10 || num45 > Main.maxTilesX - 10)
					flag5 = false;
				else if (num46 < 10 || num46 > Main.maxTilesY - 10)
					flag5 = false;

				bool flag6 = false;
				if (Main.teamBasedSpawnsSeed && num47 != 0)
					flag6 = true;

				int num48 = Netplay.GetSectionX(Main.spawnTileX) - 2;
				int num49 = Netplay.GetSectionY(Main.spawnTileY) - 1;
				int num50 = num48 + 5;
				int num51 = num49 + 3;
				if (num48 < 0)
					num48 = 0;

				if (num50 >= Main.maxSectionsX)
					num50 = Main.maxSectionsX;

				if (num49 < 0)
					num49 = 0;

				if (num51 >= Main.maxSectionsY)
					num51 = Main.maxSectionsY;

				int num52 = (num50 - num48) * (num51 - num49);
				List<Point> list = new List<Point>();
				for (int num53 = num48; num53 < num50; num53++) {
					for (int num54 = num49; num54 < num51; num54++) {
						list.Add(new Point(num53, num54));
					}
				}

				int num55 = -1;
				int num56 = -1;
				if (flag5) {
					num45 = Netplay.GetSectionX(num45) - 2;
					num46 = Netplay.GetSectionY(num46) - 1;
					num55 = num45 + 5;
					num56 = num46 + 3;
					if (num45 < 0)
						num45 = 0;

					if (num55 >= Main.maxSectionsX)
						num55 = Main.maxSectionsX - 1;

					if (num46 < 0)
						num46 = 0;

					if (num56 >= Main.maxSectionsY)
						num56 = Main.maxSectionsY - 1;

					for (int num57 = num45; num57 <= num55; num57++) {
						for (int num58 = num46; num58 <= num56; num58++) {
							if (num57 < num48 || num57 >= num50 || num58 < num49 || num58 >= num51) {
								list.Add(new Point(num57, num58));
								num52++;
							}
						}
					}
				}

				int num59 = -1;
				int num60 = -1;
				int num61 = -1;
				int num62 = -1;
				if (flag6) {
					Point spawnPoint = Point.Zero;
					if (ExtraSpawnPointManager.TryGetExtraSpawnPointForTeam(num47, out spawnPoint)) {
						num59 = spawnPoint.X;
						num60 = spawnPoint.Y;
						num59 = Netplay.GetSectionX(num59) - 2;
						num60 = Netplay.GetSectionY(num60) - 1;
						num61 = num59 + 5;
						num62 = num60 + 3;
						if (num59 < 0)
							num59 = 0;

						if (num61 >= Main.maxSectionsX)
							num61 = Main.maxSectionsX - 1;

						if (num60 < 0)
							num60 = 0;

						if (num62 >= Main.maxSectionsY)
							num62 = Main.maxSectionsY - 1;

						for (int num63 = num59; num63 <= num61; num63++) {
							for (int num64 = num60; num64 <= num62; num64++) {
								if ((num63 < num48 || num63 >= num50 || num64 < num49 || num64 >= num51) && (num63 < num45 || num63 >= num55 || num64 < num46 || num64 >= num56)) {
									list.Add(new Point(num63, num64));
									num52++;
								}
							}
						}
					}
					else {
						flag6 = false;
					}
				}

				PortalHelper.SyncPortalsOnPlayerJoin(whoAmI, 1, list, out var portalSections);
				num52 += portalSections.Count;
				if (Netplay.Clients[whoAmI].State == 2)
					Netplay.Clients[whoAmI].State = 3;

				NetMessage.TrySendData(9, whoAmI, -1, Lang.inter[44].ToNetworkText(), num52);
				for (int num65 = num48; num65 < num50; num65++) {
					for (int num66 = num49; num66 < num51; num66++) {
						NetMessage.SendSection(whoAmI, num65, num66);
					}
				}

				if (flag5) {
					for (int num67 = num45; num67 <= num55; num67++) {
						for (int num68 = num46; num68 <= num56; num68++) {
							NetMessage.SendSection(whoAmI, num67, num68);
						}
					}
				}

				if (flag6) {
					for (int num69 = num59; num69 <= num61; num69++) {
						for (int num70 = num60; num70 <= num62; num70++) {
							NetMessage.SendSection(whoAmI, num69, num70);
						}
					}
				}

				for (int num71 = 0; num71 < portalSections.Count; num71++) {
					NetMessage.SendSection(whoAmI, portalSections[num71].X, portalSections[num71].Y);
				}

				for (int num72 = 0; num72 < 400; num72++) {
					if (Main.item[num72].active) {
						NetMessage.TrySendData(21, whoAmI, -1, null, num72);
						NetMessage.TrySendData(22, whoAmI, -1, null, num72);
					}
				}

				for (int num73 = 0; num73 < Main.maxNPCs; num73++) {
					if (Main.npc[num73].active) {
						NetMessage.TrySendData(23, whoAmI, -1, null, num73);
						NetMessage.TrySendData(54, whoAmI, -1, null, num73);
					}
				}

				for (int num74 = 0; num74 < 1000; num74++) {
					if (Main.projectile[num74].active && (Main.projPet[Main.projectile[num74].type] || Main.projectile[num74].netImportant))
						NetMessage.TrySendData(27, whoAmI, -1, null, num74);
				}

				NetManager.Instance.SendToClient(BannerSystem.NetBannersModule.WriteFullState(), whoAmI);
				NetMessage.TrySendData(57, whoAmI);
				NetMessage.TrySendData(103);
				NetMessage.TrySendData(101, whoAmI);
				NetMessage.TrySendData(136, whoAmI);
				Main.BestiaryTracker.OnPlayerJoining(whoAmI);
				CreativePowerManager.Instance.SyncThingsToJoiningPlayer(whoAmI);
				Main.PylonSystem.OnPlayerJoining(whoAmI);
				NetMessage.TrySendData(49, whoAmI);
				break;
			}
			case 9:
				if (Main.netMode == 1) {
					Netplay.Connection.StatusMax += reader.ReadInt32();
					Netplay.Connection.StatusText = NetworkText.Deserialize(reader).ToString();
					BitsByte bitsByte28 = reader.ReadByte();
					BitsByte serverSpecialFlags = Netplay.Connection.ServerSpecialFlags;
					serverSpecialFlags[0] = bitsByte28[0];
					serverSpecialFlags[1] = bitsByte28[1];
					Netplay.Connection.ServerSpecialFlags = serverSpecialFlags;
				}
				break;
			case 10:
				if (Main.netMode == 1)
					NetMessage.DecompressTileBlock(reader.BaseStream);
				break;
			case 11:
				if (Main.netMode == 1)
					WorldGen.SectionTileFrame(reader.ReadInt16(), reader.ReadInt16(), reader.ReadInt16(), reader.ReadInt16());
				break;
			case 12: {
				int num101 = reader.ReadByte();
				if (Main.netMode == 2)
					num101 = whoAmI;

				Player player9 = Main.player[num101];
				player9.SpawnX = reader.ReadInt16();
				player9.SpawnY = reader.ReadInt16();
				player9.respawnTimer = reader.ReadInt32();
				player9.numberOfDeathsPVE = reader.ReadInt16();
				player9.numberOfDeathsPVP = reader.ReadInt16();
				player9.team = reader.ReadByte();
				if (player9.respawnTimer > 0)
					player9.dead = true;

				PlayerSpawnContext playerSpawnContext = (PlayerSpawnContext)reader.ReadByte();
				if (Main.netMode == 2 && Netplay.Clients[whoAmI].State != 3 && Netplay.Clients[whoAmI].State != 10) {
					Invariant.Assert(condition: false, "MessageID.PlayerSpawn in client connection state {0}", Netplay.Clients[whoAmI].State);
					break;
				}

				player9.Spawn(playerSpawnContext);
				Logging.tML.Info("[SpawnTrace] case12 after Spawn");
				if (Main.netMode != 2)
					break;

				if (Netplay.Clients[whoAmI].State == 3) {
					Netplay.Clients[whoAmI].State = 10;
					Logging.tML.Info("[SpawnTrace] case12 state=10");
					NetMessage.buffer[whoAmI].broadcast = true;
					NetMessage.SyncConnectedPlayer(whoAmI);
					Logging.tML.Info("[SpawnTrace] case12 after SyncConnectedPlayer");
					bool flag11 = Netplay.DoesPlayerSlotCountAsAHost(whoAmI);
					Main.countsAsHostForGameplay[whoAmI] = flag11;
					if (flag11)
						NetMessage.TrySendData(139, whoAmI, -1, null, whoAmI, flag11.ToInt());
					Logging.tML.Info($"[SpawnTrace] case12 after host packet flag11={flag11}");

					NetMessage.TrySendData(12, -1, whoAmI, null, whoAmI, (int)(byte)playerSpawnContext);
					Logging.tML.Info("[SpawnTrace] case12 after broadcast 12");
					NetMessage.TrySendData(129, whoAmI);
					Logging.tML.Info("[SpawnTrace] case12 after broadcast 129");
					NetMessage.greetPlayer(whoAmI);
					Logging.tML.Info("[SpawnTrace] case12 after greetPlayer");

					if (Main.ActiveWorldFileData.ModSaveErrors.Any()) {
						ChatHelper.SendChatMessageToClient(Utils.CreateSaveErrorMessage("tModLoader.WorldCustomDataSaveFail", Main.ActiveWorldFileData.ModSaveErrors), Color.OrangeRed, whoAmI);
					}
					if (Main.player[num101].unlockedBiomeTorches) {
						NPC nPC = new NPC();
						nPC.SetDefaults(664);
						Main.BestiaryTracker.Kills.RegisterKill(nPC);
					}
				}
				else {
					NetMessage.TrySendData(12, -1, whoAmI, null, whoAmI, (int)(byte)playerSpawnContext);
				}

				break;
			}
			case 13: {
				int num7 = reader.ReadByte();
				if (num7 == Main.myPlayer && !Main.ServerSideCharacter)
					break;

				if (Main.netMode == 2)
					num7 = whoAmI;

				Player player = Main.player[num7];
				BitsByte bitsByte = reader.ReadByte();
				BitsByte bitsByte2 = reader.ReadByte();
				BitsByte bitsByte3 = reader.ReadByte();
				BitsByte bitsByte4 = reader.ReadByte();
				player.releaseDash |= !player.controlDash;
				player.controlUp = bitsByte[0];
				player.controlDown = bitsByte[1];
				player.controlLeft = bitsByte[2];
				player.controlRight = bitsByte[3];
				player.controlJump = bitsByte[4];
				player.controlUseItem = bitsByte[5];
				player.direction = (bitsByte[6] ? 1 : (-1));
				player.controlDash = bitsByte[7];
				if (bitsByte2[0]) {
					player.pulley = true;
					player.pulleyDir = (byte)((!bitsByte2[1]) ? 1u : 2u);
				}
				else {
					player.pulley = false;
				}

				player.vortexStealthActive = bitsByte2[3];
				player.gravDir = (bitsByte2[4] ? 1 : (-1));
				player.TryTogglingShield(bitsByte2[5]);
				player.ghost = bitsByte2[6];
				player.accSnappingStoneLightUp = bitsByte4[7];
				player.selectedItemState.Select(reader.ReadByte());
				Vector2 vector = reader.ReadVector2();
				Vector2 velocity = Vector2.Zero;
				if (bitsByte2[2])
					velocity = reader.ReadVector2();

				if (player.unacknowledgedTeleports > 0) {
					vector = player.position;
					velocity = player.velocity;
				}

				if (Main.netMode == 1 && player.position != Vector2.Zero) {
					player.netOffset += player.position - vector;
					if (player.netOffset.Length() > (float)Main.multiplayerNPCSmoothingRange)
						player.netOffset = Vector2.Zero;

					if (player.netOffset != Vector2.Zero && DebugOptions.ShowNetOffset) {
						using (DebugVisualizer.InPhase(DebugVisualizer.UpdatePhase.UpdateInWorld)) {
							DebugVisualizer.World.AddLine(vector + player.Size / 2f, player.Center, Color.Red, default(Color), 20, 2f);
						}
					}
				}

				player.position = vector;
				player.velocity = velocity;
				Vector2 t = player.position;
				if (bitsByte2[7])
					player.mount.SetMount(reader.ReadUInt16(), player);
				else
					player.mount.Dismount(player);

				if (bitsByte3[6]) {
					player.PotionOfReturnOriginalUsePosition = reader.ReadVector2();
					player.PotionOfReturnHomePosition = reader.ReadVector2();
				}
				else {
					player.PotionOfReturnOriginalUsePosition = null;
					player.PotionOfReturnHomePosition = null;
				}

				player.tryKeepingHoveringUp = bitsByte3[0];
				player.IsVoidVaultEnabled = bitsByte3[1];
				player.sitting.isSitting = bitsByte3[2];
				player.downedDD2EventAnyDifficulty = bitsByte3[3];
				player.petting.isPetting = bitsByte3[4];
				player.petting.isPetSmall = bitsByte3[5];
				player.tryKeepingHoveringDown = bitsByte3[7];
				player.sleeping.SetIsSleepingAndAdjustPlayerRotation(player, bitsByte4[0]);
				player.autoReuseAllWeapons = bitsByte4[1];
				player.controlDownHold = bitsByte4[2];
				player.isOperatingAnotherEntity = bitsByte4[3];
				player.controlUseTile = bitsByte4[4];
				player.netCameraTarget = (bitsByte4[5] ? new Vector2?(reader.ReadVector2()) : null);
				player.lastItemUseAttemptSuccess = bitsByte4[6];
				Utils.Swap(ref t, ref player.position);
				if (Main.netMode == 2 && Netplay.Clients[whoAmI].State == 10)
					NetMessage.TrySendData(13, -1, whoAmI, null, num7);

				Utils.Swap(ref t, ref player.position);
				break;
			}
			case 14: {
				int num211 = reader.ReadByte();
				int num212 = reader.ReadByte();
				if (Main.netMode != 1)
					break;

				bool active = Main.player[num211].active;
				if (num212 == 1) {
					if (!Main.player[num211].active)
						Main.player[num211] = new Player();

					Main.player[num211].active = true;
				}
				else {
					Main.player[num211].active = false;
				}

				if (active != Main.player[num211].active) {
					if (Main.player[num211].active)
						Player.Hooks.PlayerConnect(num211);
					else
						Player.Hooks.PlayerDisconnect(num211);
				}

				break;
			}
			case 16: {
				int num146 = reader.ReadByte();
				if (num146 != Main.myPlayer || Main.ServerSideCharacter) {
					if (Main.netMode == 2)
						num146 = whoAmI;

					Player player16 = Main.player[num146];
					player16.statLife = reader.ReadInt16();
					player16.statLifeMax = reader.ReadInt16();
					// Allow health stat to exceed vanilla bounds (#HealthManaAPI)
					/*
					if (player16.statLifeMax < 20)
						player16.statLifeMax = 20;
					*/

					player16.dead = player16.statLife <= 0;
					if (Main.netMode == 2)
						NetMessage.TrySendData(16, -1, whoAmI, null, num146);
				}

				break;
			}
			case 17: {
				byte b14 = reader.ReadByte();
				int num191 = reader.ReadInt16();
				int num192 = reader.ReadInt16();
				short num193 = reader.ReadInt16();
				int num194 = reader.ReadByte();
				bool flag20 = num193 == 1;
				if (!WorldGen.InWorld(num191, num192, 3))
					break;

				if (Main.tile[num191, num192] == null)
					Main.tile[num191, num192] = new Tile();

				if (Main.netMode == 2) {
					if (!flag20) {
						if (b14 == 0 || b14 == 2 || b14 == 4)
							Netplay.Clients[whoAmI].SpamDeleteBlock += 1f;

						if (b14 == 1 || b14 == 3)
							Netplay.Clients[whoAmI].SpamAddBlock += 1f;
					}

					if (!Netplay.Clients[whoAmI].TileSections[Netplay.GetSectionX(num191), Netplay.GetSectionY(num192)])
						flag20 = true;
				}

				MapUpdateQueue.Add(num191, num192);
				bool flag21 = false;
				using (Item.DefaultAssignNewItemsToPlayer(whoAmI)) {
					if (b14 == 0) {
						WorldGen.KillTile(num191, num192, flag20);
						if (Main.netMode == 1 && !flag20)
							HitTile.ClearAllTilesAtThisLocation(num191, num192);
					}

					if (b14 == 1) {
						bool forced = true;
						if (WorldGen.CheckTileBreakability2_ShouldTileSurvive(num191, num192)) {
							flag21 = true;
							forced = false;
						}

						WorldGen.PlaceTile(num191, num192, num193, mute: false, forced, -1, num194);
					}

					if (b14 == 2)
						WorldGen.KillWall(num191, num192, flag20);

					if (b14 == 3)
						WorldGen.PlaceWall(num191, num192, num193);

					if (b14 == 4)
						WorldGen.KillTile(num191, num192, flag20, effectOnly: false, noItem: true);

					if (b14 == 5)
						WorldGen.PlaceWire(num191, num192);

					if (b14 == 6)
						WorldGen.KillWire(num191, num192);

					if (b14 == 7)
						WorldGen.PoundTile(num191, num192);

					if (b14 == 8)
						WorldGen.PlaceActuator(num191, num192);

					if (b14 == 9)
						WorldGen.KillActuator(num191, num192);

					if (b14 == 10)
						WorldGen.PlaceWire2(num191, num192);

					if (b14 == 11)
						WorldGen.KillWire2(num191, num192);

					if (b14 == 12)
						WorldGen.PlaceWire3(num191, num192);

					if (b14 == 13)
						WorldGen.KillWire3(num191, num192);

					if (b14 == 14)
						WorldGen.SlopeTile(num191, num192, num193);

					if (b14 == 15)
						Minecart.FrameTrack(num191, num192, pound: true);

					if (b14 == 16)
						WorldGen.PlaceWire4(num191, num192);

					if (b14 == 17)
						WorldGen.KillWire4(num191, num192);

					switch (b14) {
						case 18:
							Wiring.SetCurrentUser(whoAmI);
							Wiring.PokeLogicGate(num191, num192);
							Wiring.SetCurrentUser();
							return;
						case 19:
							Wiring.SetCurrentUser(whoAmI);
							Wiring.Actuate(num191, num192);
							Wiring.SetCurrentUser();
							return;
						case 20:
							if (WorldGen.InWorld(num191, num192, 2)) {
								int type18 = Main.tile[num191, num192].type;
								WorldGen.KillTile(num191, num192, flag20);
								num193 = (short)((Main.tile[num191, num192].active() && Main.tile[num191, num192].type == type18) ? 1 : 0);
								if (Main.netMode == 2)
									NetMessage.TrySendData(17, -1, -1, null, b14, num191, num192, num193, num194);
							}
							return;
						case 21:
							WorldGen.ReplaceTile(num191, num192, (ushort)num193, num194);
							break;
					}

					if (b14 == 22)
						WorldGen.ReplaceWall(num191, num192, (ushort)num193);

					if (b14 == 23 && WorldGen.CanPoundTile(num191, num192)) {
						Main.tile[num191, num192].slope((byte)num193);
						WorldGen.PoundTile(num191, num192);
					}
				}

				if (Main.netMode == 2) {
					if (flag21)
						NetMessage.SendTileSquare(-1, num191, num192, 5);
					else if ((b14 != 1 && b14 != 21) || !TileID.Sets.Falling[num193] || Main.tile[num191, num192].active())
						NetMessage.TrySendData(17, -1, whoAmI, null, b14, num191, num192, num193, num194);
				}

				break;
			}
			case 18:
				if (Main.netMode == 1) {
					Main.dayTime = reader.ReadByte() == 1;
					Main.time = reader.ReadInt32();
					Main.sunModY = reader.ReadInt16();
					Main.moonModY = reader.ReadInt16();
				}
				break;
			case 19: {
				byte b4 = reader.ReadByte();
				int num41 = reader.ReadInt16();
				int num42 = reader.ReadInt16();
				if (WorldGen.InWorld(num41, num42, 3)) {
					int num43 = ((reader.ReadByte() != 0) ? 1 : (-1));
					switch (b4) {
						case 0:
							WorldGen.OpenDoor(num41, num42, num43);
							break;
						case 1:
							WorldGen.CloseDoor(num41, num42, forced: true);
							break;
						case 2:
							WorldGen.ShiftTrapdoor(num41, num42, num43 == 1, 1);
							break;
						case 3:
							WorldGen.ShiftTrapdoor(num41, num42, num43 == 1, 0);
							break;
						case 4:
							WorldGen.ShiftTallGate(num41, num42, closing: false, forced: true);
							break;
						case 5:
							WorldGen.ShiftTallGate(num41, num42, closing: true, forced: true);
							break;
					}

					if (Main.netMode == 2)
						NetMessage.TrySendData(19, -1, whoAmI, null, b4, num41, num42, (num43 == 1) ? 1 : 0);
				}

				break;
			}
			case 20: {
				int num81 = reader.ReadInt16();
				int num82 = reader.ReadInt16();
				ushort num83 = reader.ReadByte();
				ushort num84 = reader.ReadByte();
				byte b5 = reader.ReadByte();
				if (!WorldGen.InWorld(num81, num82, 3))
					break;

				TileChangeType type5 = TileChangeType.None;
				if (Enum.IsDefined(typeof(TileChangeType), b5))
					type5 = (TileChangeType)b5;

				if (MessageBuffer.OnTileChangeReceived != null)
					MessageBuffer.OnTileChangeReceived(num81, num82, Math.Max(num83, num84), type5);

				BitsByte bitsByte21 = (byte)0;
				BitsByte bitsByte22 = (byte)0;
				BitsByte bitsByte23 = (byte)0;
				Tile tile4 = default;
				for (int num85 = num81; num85 < num81 + num83; num85++) {
					for (int num86 = num82; num86 < num82 + num84; num86++) {
						if (Main.tile[num85, num86] == null)
							Main.tile[num85, num86] = new Tile();

						tile4 = Main.tile[num85, num86];
						bool flag7 = tile4.active();
						bitsByte21 = reader.ReadByte();
						bitsByte22 = reader.ReadByte();
						bitsByte23 = reader.ReadByte();
						tile4.active(bitsByte21[0]);
						tile4.wall = (byte)(bitsByte21[2] ? 1u : 0u);
						bool flag8 = bitsByte21[3];
						if (Main.netMode != 2)
							tile4.liquid = (byte)(flag8 ? 1u : 0u);

						tile4.wire(bitsByte21[4]);
						tile4.halfBrick(bitsByte21[5]);
						tile4.actuator(bitsByte21[6]);
						tile4.inActive(bitsByte21[7]);
						tile4.wire2(bitsByte22[0]);
						tile4.wire3(bitsByte22[1]);
						if (bitsByte22[2])
							tile4.color(reader.ReadByte());

						if (bitsByte22[3])
							tile4.wallColor(reader.ReadByte());

						if (tile4.active()) {
							int type6 = tile4.type;
							tile4.type = reader.ReadUInt16();
							if (Main.tileFrameImportant[tile4.type]) {
								tile4.frameX = reader.ReadInt16();
								tile4.frameY = reader.ReadInt16();
							}
							else if (!flag7 || tile4.type != type6) {
								tile4.frameX = -1;
								tile4.frameY = -1;
							}

							byte b6 = 0;
							if (bitsByte22[4])
								b6 = (byte)(b6 + 1);

							if (bitsByte22[5])
								b6 = (byte)(b6 + 2);

							if (bitsByte22[6])
								b6 = (byte)(b6 + 4);

							tile4.slope(b6);
						}

						tile4.wire4(bitsByte22[7]);
						tile4.fullbrightBlock(bitsByte23[0]);
						tile4.fullbrightWall(bitsByte23[1]);
						tile4.invisibleBlock(bitsByte23[2]);
						tile4.invisibleWall(bitsByte23[3]);
						if (tile4.wall > 0)
							tile4.wall = reader.ReadUInt16();

						if (flag8) {
							tile4.liquid = reader.ReadByte();
							tile4.liquidType(reader.ReadByte());
						}
					}
				}

				WorldGen.RangeFrame(num81, num82, num81 + num83, num82 + num84);
				if (Main.netMode == 2)
					NetMessage.TrySendData(b, -1, whoAmI, null, num81, num82, (int)num83, (int)num84, b5);

				break;
			}
			case 21:
			case 90: {
				int num159 = reader.ReadInt16();
				Vector2 vector6 = reader.ReadVector2();
				Vector2 velocity3 = reader.ReadVector2();
				int stack7 = reader.ReadInt16();
				int num160 = reader.ReadByte();
				BitsByte bitsByte31 = reader.ReadByte();
				bool num161 = bitsByte31[2];
				bool flag15 = bitsByte31[3];
				int num162 = reader.ReadInt16();
				bool shimmered = num161 && reader.ReadBoolean();
				float shimmerTime = (num161 ? reader.ReadSingle() : 0f);
				int enemyGrabDelayTime = (flag15 ? reader.ReadByte() : 0);
				WorldItem worldItem2 = Main.item[num159];
				if (Main.netMode == 1) {
					if (worldItem2.IsAir) {
						WorldItem[] item4 = Main.item;
						int num163 = num159;
						WorldItem obj5 = new WorldItem(new Item(num162)) {
							whoAmI = num159
						};

						worldItem2 = obj5;
						item4[num163] = obj5;
					}
					else if (worldItem2.type != num162 || worldItem2.prefix != num160) {
						worldItem2.inner.SetDefaults(num162);
					}

					if (worldItem2.prefix != num160)
						worldItem2.Prefix(num160);

					worldItem2.stack = stack7;
					worldItem2.position = vector6;
					worldItem2.velocity = velocity3;
					worldItem2.shimmered = shimmered;
					worldItem2.shimmerTime = shimmerTime;
					worldItem2.enemyGrabDelayTime = enemyGrabDelayTime;
					worldItem2.wet = Collision.WetCollision(worldItem2.position, worldItem2.width, worldItem2.height);
					if (b == 90) {
						worldItem2.instanced = true;
						worldItem2.playerIndexTheItemIsReservedFor = Main.myPlayer;
					}
				}
				else {
					if (num159 == 400) Main.timeItemSlotCannotBeReusedFor[num159] = 0; // Fix #4372
					if (Main.timeItemSlotCannotBeReusedFor[num159] > 0)
						break;

					NewItemOwnership owner = (NewItemOwnership)((byte)bitsByte31 & 3);
					bool flag16 = num159 == 400;
					if (flag16) {
						num159 = Item.NewItem(new EntitySource_Sync(), vector6 + new Vector2(8f, 8f), num162, stack7, 0, NewItemOwnership.None, null, null, noBroadcast: true);
						worldItem2 = Main.item[num159];
					}
					else {
						if (worldItem2.IsAir || worldItem2.playerIndexTheItemIsReservedFor != whoAmI)
							break;

						if (worldItem2.type != num162 || worldItem2.prefix != num160)
							worldItem2.inner.SetDefaults(num162);
					}

					if (num160 != worldItem2.prefix)
						worldItem2.Prefix(num160);

					worldItem2.stack = stack7;
					worldItem2.position = vector6;
					worldItem2.velocity = velocity3;
					worldItem2.shimmered = shimmered;
					worldItem2.shimmerTime = shimmerTime;
					worldItem2.enemyGrabDelayTime = enemyGrabDelayTime;
					NetMessage.TrySendData(b, -1, flag16 ? (-1) : whoAmI, null, num159);
					if (flag16)
						worldItem2.ApplySpawnOwnership(owner, whoAmI);
				}

				break;
			}
			case 151: {
				int num172 = reader.ReadInt16();
				WorldItem worldItem3 = Main.item[num172];
				if ((Main.netMode != 2 || Main.timeItemSlotCannotBeReusedFor[num172] <= 0) && (Main.netMode != 2 || worldItem3.playerIndexTheItemIsReservedFor == whoAmI)) {
					worldItem3.playerIndexTheItemIsReservedFor = 255;
					worldItem3.TurnToAir();
					if (Main.netMode == 2)
						NetMessage.TrySendData(151, -1, whoAmI, null, num172);
				}

				break;
			}
			case 22:
				if (Main.netMode != 2) {
					WorldItem obj2 = Main.item[reader.ReadInt16()];
					obj2.playerIndexTheItemIsReservedFor = reader.ReadByte();
					obj2.timeToKeepReservation = reader.Read7BitEncodedInt();
					obj2.grabDelayPlayer = reader.ReadByte();
					obj2.grabDelayTime = reader.Read7BitEncodedInt();
					obj2.position = reader.ReadVector2();
				}
				break;
			case 23: {
				if (Main.netMode != 1)
					break;

				byte b17 = reader.ReadByte();
				byte b18 = reader.ReadByte();
				Vector2 vector7 = reader.ReadVector2();
				Vector2 velocity7 = reader.ReadVector2();
				int num240 = reader.ReadUInt16();
				BitsByte bitsByte34 = reader.ReadByte();
				BitsByte bitsByte35 = reader.ReadByte();
				float[] array2 = ReUseTemporaryNPCAI();
				for (int num241 = 0; num241 < NPC.maxAI; num241++) {
					if (bitsByte34[num241 + 2])
						array2[num241] = reader.ReadSingle();
					else
						array2[num241] = 0f;
				}

				int num242 = reader.ReadInt16();
				int? playerCountForMultiplayerDifficultyOverride = 1;
				if (bitsByte35[0])
					playerCountForMultiplayerDifficultyOverride = reader.ReadByte();

				float value4 = 1f;
				if (bitsByte35[2])
					value4 = reader.ReadSingle();

				int num243 = 0;
				if (!bitsByte34[7]) {
					switch (reader.ReadByte()) {
						case 2:
							num243 = reader.ReadInt16();
							break;
						case 4:
							num243 = reader.ReadInt32();
							break;
						default:
							num243 = reader.ReadSByte();
							break;
					}
				}

				NPC nPC8 = Main.npc[b17];
				bool flag23 = bitsByte35[3] || nPC8.generation != b18;
				int num244 = -1;
				if (flag23) {
					nPC8 = NPC.NewNPCInstanceInSlot(b17, b18);
					nPC8.SetDefaults(num242, new NPCSpawnParams {
						playerCountForMultiplayerDifficultyOverride = playerCountForMultiplayerDifficultyOverride,
						difficultyOverride = value4
					});
				}
				else if (nPC8.netID != num242) {
					num244 = nPC8.type;
					nPC8.active = true;
					nPC8.SetDefaults(num242, new NPCSpawnParams {
						playerCountForMultiplayerDifficultyOverride = playerCountForMultiplayerDifficultyOverride,
						difficultyOverride = value4
					});
				}
				else if (!nPC8.active) {
					nPC8.active = true;
				}

				Vector2 vector8 = NPCID.Sets.SyncAnchor[nPC8.type] * nPC8.Size;
				if (!flag23 && Vector2.DistanceSquared(nPC8.position + vector8, vector7) <= (float)(Main.multiplayerNPCSmoothingRange * Main.multiplayerNPCSmoothingRange)) {
					nPC8.netOffset += nPC8.position + vector8 - vector7;
					if (nPC8.netOffset != Vector2.Zero && DebugOptions.ShowNetOffset) {
						using (DebugVisualizer.InPhase(DebugVisualizer.UpdatePhase.UpdateInWorld)) {
							DebugVisualizer.World.AddLine(vector7 + nPC8.Size / 2f, nPC8.Center, Color.Red, default(Color), 20, 2f);
						}
					}
				}

				nPC8.position = vector7 - vector8;
				nPC8.velocity = velocity7;
				if (nPC8.target != num240)
					nPC8.targetSetFrame = Main.EverLastingTicker;

				nPC8.target = num240;
				nPC8.direction = (bitsByte34[0] ? 1 : (-1));
				nPC8.directionY = (bitsByte34[1] ? 1 : (-1));
				nPC8.spriteDirection = (bitsByte34[6] ? 1 : (-1));
				if (bitsByte34[7])
					num243 = nPC8.lifeMax;

				if (num243 <= 0) {
					nPC8.life = num243;
					nPC8.active = false;
				}
				else {
					NPC.GetPendingDamage(nPC8, out var damage4, out var phaseChange);
					if (!phaseChange) {
						nPC8.life = num243 - damage4;
						for (int num245 = 0; num245 < NPC.maxAI; num245++) {
							nPC8.ai[num245] = array2[num245];
						}
					}
				}

				if (num240 == 65535 && nPC8.active) {
					nPC8.target = 0;
					Invariant.Assert(condition: false, "npc ({0}) had invalid target -1", nPC8);
				}

				nPC8.SpawnedFromStatue = bitsByte35[1];
				if (nPC8.SpawnedFromStatue)
					nPC8.value = 0f;

				if (bitsByte35[4])
					nPC8.shimmerTransparency = 1f;

				if (num244 > -1)
					nPC8.TransformVisuals(num244, nPC8.type);

				if (nPC8.type >= 0 && Main.npcCatchable[nPC8.type])
					nPC8.releaseOwner = reader.ReadByte();


				if (flag23)
					nPC8.OnSpawn(new EntitySource_Sync());

				break;
			}
			case 24:
				Invariant.Assert(condition: false, "UnusedMeleeStrike");
				break;
			case 27: {
				ProjectileKey projectileKey2 = (ProjectileKey)reader.ReadInt32();
				Vector2 position4 = reader.ReadVector2();
				Vector2 velocity4 = reader.ReadVector2();
				int num168 = reader.ReadInt16();
				BitsByte bitsByte32 = reader.ReadByte();
				BitsByte bitsByte33 = (byte)(bitsByte32[2] ? reader.ReadByte() : 0);
				float[] array = ReUseTemporaryProjectileAI();
				array[0] = (bitsByte32[0] ? reader.ReadSingle() : 0f);
				array[1] = (bitsByte32[1] ? reader.ReadSingle() : 0f);
				int bannerIdToRespondTo = (bitsByte32[3] ? reader.ReadUInt16() : 0);
				int damage3 = (bitsByte32[4] ? reader.ReadInt16() : 0);
				float knockBack2 = (bitsByte32[5] ? reader.ReadSingle() : 0f);
				int originalDamage = (bitsByte32[6] ? reader.ReadInt16() : 0);
				array[2] = (bitsByte33[0] ? reader.ReadSingle() : 0f);
				byte[] extraAI = null; // Ning/BunnyLoader vanilla wire: no tML extra AI

				bool flag17 = bitsByte33[1];
				bool flag18 = bitsByte33[2];
				if (projectileKey2.Index == 1000)
					break;

				if (Main.netMode == 2) {
					if (Main.projHostile[num168] || projectileKey2.Spawner != whoAmI)
						break;

					flag18 = false;
				}
				else if (projectileKey2.Spawner == Main.myPlayer && !flag17 && !flag18) {
					Invariant.Assert(condition: false, "SyncProjectile for own key {0} type {1}", projectileKey2, num168);
					break;
				}

				bool flag19 = false;
				if (flag17 && !projectileKey2.TryGetActive(out var proj2))
					break;

				if (flag18 || !projectileKey2.TryGet(out proj2)) {
					flag19 = true;
					proj2 = Projectile.NewProjectileSetup(flag18 ? default(ProjectileKey) : projectileKey2);
					proj2.SetDefaults(num168);
					if (Main.netMode == 2)
						Netplay.Clients[whoAmI].SpamProjectile += 1f;
				}
				else if (num168 != proj2.type || !proj2.active) {
					proj2.SetDefaults(num168);
				}

				proj2.owner = proj2.key.Spawner;
				proj2.position = position4;
				proj2.velocity = velocity4;
				proj2.type = num168;
				proj2.damage = damage3;
				proj2.bannerIdToRespondTo = bannerIdToRespondTo;
				proj2.originalDamage = originalDamage;
				proj2.knockBack = knockBack2;
				for (int num169 = 0; num169 < Projectile.maxAI; num169++) {
					proj2.ai[num169] = array[num169];
				}


				if (flag19)
					proj2.SetDefaultsFromSpawnValues();

				if (Main.netMode == 2)
					NetMessage.TrySendData(27, -1, whoAmI, null, proj2.whoAmI);
				else if (Main.netMode == 1 && flag18)
					NetMessage.TrySendData(27, -1, whoAmI, null, proj2.whoAmI, 0f, 0f, 0f, 2);

				break;
			}
			case 28: {
				if (Main.netMode == 2)
					NetMessage.TrySendData(162, whoAmI);

				int num216 = reader.ReadByte();
				int num217 = reader.ReadByte();
				/*
				int num218 = reader.ReadInt16();
				float num219 = reader.ReadSingle();
				int num220 = reader.ReadByte() - 1;
				byte b15 = reader.ReadByte();
				*/

				var num218 = reader.Read7BitEncodedInt();
				NPC.HitInfo hit = default;
				if (num218 >= 0) {
					hit = new NPC.HitInfo {
						Damage = num218,
						SourceDamage = reader.Read7BitEncodedInt(),
						DamageType = DamageClassLoader.DamageClasses[reader.Read7BitEncodedInt()],
						HitDirection = reader.ReadSByte(),
						Knockback = reader.ReadSingle()
					};
					BitsByte flags = reader.ReadByte();
					hit.Crit = flags[0];
					hit.InstantKill = flags[1];
					hit.HideCombatText = flags[2];
				}

				NPC nPC6 = Main.npc[num216];
				if (Main.netMode == 2) {
					if (nPC6.generation != num217)
						break;

					if (num218 < 0)
						num218 = 0;

					nPC6.PlayerInteraction(whoAmI);
				}
				else {
					Invariant.Assert(nPC6.generation == num217, "NPC Generation desync slot: {0} type: {1}", num216, num217);
				}

				if (num218 >= 0) {
					/*
					nPC6.StrikeNPC(num218, num219, num220, b15 == 1, fromNet: true, (Main.netMode == 2) ? whoAmI : 255);
					*/
					nPC6.StrikeNPC(hit, fromNet: true);
				}
				else {
					nPC6.life = 0;
					nPC6.HitEffect();
					nPC6.active = false;
				}

				if (Main.netMode == 2) {
					/*
					NetMessage.TrySendData(28, -1, whoAmI, null, num216, num218, num219, num220, b15);
					*/
					NetMessage.SendStrikeNPC(Main.npc[num216], hit, ignoreClient: whoAmI);

					if (nPC6.life <= 0)
						NetMessage.TrySendData(23, -1, -1, null, num216);

					if (nPC6.realLife >= 0 && Main.npc[nPC6.realLife].life <= 0)
						NetMessage.TrySendData(23, -1, -1, null, nPC6.realLife);
				}

				break;
			}
			case 162:
				if (Main.netMode == 1)
					NPC.AckDamage();
				break;
			case 29: {
				ProjectileKey projectileKey = (ProjectileKey)reader.ReadInt32();
				Vector2 position2 = reader.ReadVector2();
				if (Main.netMode == 2 && projectileKey.Spawner != whoAmI)
					break;

				if (projectileKey.TryGet(out var proj) && proj.active) {
					if (!float.IsInfinity(position2.X) && !float.IsNaN(position2.X) && !float.IsInfinity(position2.Y) && !float.IsNaN(position2.Y)) {
						proj.position = position2;
						proj.Kill();
					}
					else {
						proj.active = false;
					}
				}

				if (Main.netMode == 2)
					NetMessage.TrySendData(29, -1, whoAmI, null, projectileKey, position2.X, position2.Y);

				break;
			}
			case 30: {
				int num31 = reader.ReadByte();
				if (Main.netMode == 2)
					num31 = whoAmI;

				bool flag3 = reader.ReadBoolean();
				Main.player[num31].hostile = flag3;
				if (Main.netMode == 2) {
					NetMessage.TrySendData(30, -1, whoAmI, null, num31);
					LocalizedText obj = (flag3 ? Lang.mp[11] : Lang.mp[12]);
					ChatHelper.BroadcastChatMessage(color: Main.teamColor[Main.player[num31].team], text: NetworkText.FromKey(obj.Key, Main.player[num31].name));
				}

				break;
			}
			case 31: {
				if (Main.netMode != 2)
					break;

				int num221 = reader.ReadInt16();
				int num222 = reader.ReadInt16();
				int num223 = Chest.FindChest(num221, num222);
				if (num223 > -1 && Chest.UsingChest(num223) == -1) {
					NetMessage.SendChestContentsTo(num223, whoAmI);
					NetMessage.TrySendData(33, whoAmI, -1, null, num223);
					Main.player[whoAmI].chest = num223;
					if (Main.myPlayer == whoAmI)
						Main.PipsUseGrid = false;

					NetMessage.TrySendData(80, -1, whoAmI, null, whoAmI, num223);
					if (Main.netMode == 2 && WorldGen.IsChestRigged(num221, num222)) {
						Wiring.SetCurrentUser(whoAmI);
						Wiring.HitSwitch(num221, num222);
						Wiring.SetCurrentUser();
						NetMessage.TrySendData(59, -1, whoAmI, null, num221, num222);
					}
				}

				break;
			}
			case 32: {
				int num157 = reader.ReadInt16();
				int num158 = reader.ReadByte();
				/*
				int stack6 = reader.ReadInt16();
				int prefixWeWant3 = reader.ReadByte();
				int type14 = reader.ReadInt16();
				*/
				int stack6 = reader.ReadInt16();
				int prefixWeWant3 = reader.ReadByte();
				int type14 = reader.ReadInt16();
				if (num157 >= 0 && num157 < 8000 && Main.chest[num157] != null) {
					if (Main.chest[num157].item[num158] == null)
						Main.chest[num157].item[num158] = new Item();

					Main.chest[num157].item[num158].SetDefaults(type14);
					Main.chest[num157].item[num158].Prefix(prefixWeWant3);
					Main.chest[num157].item[num158].stack = stack6;

					if (Main.netMode == 2)
						NetMessage.TrySendData(32, -1, whoAmI, null, num157, num158);
				}

				break;
			}
			case 33: {
				int num259 = reader.ReadInt16();
				int num260 = reader.ReadInt16();
				int num261 = reader.ReadInt16();
				int num262 = reader.ReadByte();
				string name2 = string.Empty;
				if (num262 != 0) {
					if (num262 <= Chest.MaxNameLength)
						name2 = reader.ReadString();
					else if (num262 != 255)
						num262 = 0;
				}

				if (Main.netMode == 1) {
					Player player19 = Main.player[Main.myPlayer];
					if (player19.chest == -1) {
						Main.playerInventory = true;
						SoundEngine.PlaySound(10);
						if (num259 != -1)
							ItemSlot.SetGlowForChest(Main.chest[num259]);
					}
					else if (player19.chest != num259 && num259 != -1) {
						Main.playerInventory = true;
						SoundEngine.PlaySound(12);
						Main.PipsUseGrid = false;
						ItemSlot.SetGlowForChest(Main.chest[num259]);
					}
					else if (player19.chest != -1 && num259 == -1) {
						SoundEngine.PlaySound(11);
						Main.PipsUseGrid = false;
					}

					player19.chest = num259;
					player19.chestX = num260;
					player19.chestY = num261;
					if (Main.tile[num260, num261].frameX >= 36 && Main.tile[num260, num261].frameX < 72)
						AchievementsHelper.HandleSpecialEvent(Main.player[Main.myPlayer], 16);
				}
				else {
					if (num262 != 0) {
						int chest3 = Main.player[whoAmI].chest;
						Chest chest4 = Main.chest[chest3];
						chest4.name = name2;
						NetMessage.TrySendData(69, -1, whoAmI, null, chest3, chest4.x, chest4.y);
					}

					Main.player[whoAmI].chest = num259;
					NetMessage.TrySendData(80, -1, whoAmI, null, whoAmI, num259);
				}

				break;
			}
			case 34: {
				byte b2 = reader.ReadByte();
				int num18 = reader.ReadInt16();
				int num19 = reader.ReadInt16();
				int num20 = reader.ReadInt16();
				int num21 = reader.ReadInt16();
				if (Main.netMode == 2)
					num21 = 0;


				ushort modType = 0;
				if (b2 >= 100)
					modType = reader.ReadUInt16();

				if (Main.netMode == 2) {
					using (Item.DefaultAssignNewItemsToPlayer(whoAmI)) {
						switch (b2) {
							/*
							case 0: {
							*/
							case byte _ when b2 % 100 == 0: {
								if (modType == 0)
									modType = TileID.Containers;
	
								//TML: '21' -> 'modType'
								int num24 = WorldGen.PlaceChest(num18, num19, modType, notNearOtherChests: false, num20);

								if (num24 == -1) {
									//TML: Added 'modType' at the end.
									NetMessage.TrySendData(34, whoAmI, -1, null, b2, num18, num19, num20, num24, modType);
									/*
									int itemDrop_Chests2 = WorldGen.GetItemDrop_Chests(num20, secondType: false);
									*/
									int itemDrop_Chests2 = b2 < 100 ? WorldGen.GetItemDrop_Chests(num20, secondType: false) : TileLoader.GetItemDropFromTypeAndStyle(modType, num20);
									if (itemDrop_Chests2 > 0)
										Item.NewItem(new EntitySource_TileBreak(num18, num19), num18 * 16, num19 * 16, 32, 32, itemDrop_Chests2, 1, noBroadcast: true);
								}
								else {
									//TML: Added 'modType' at the end.
									NetMessage.TrySendData(34, -1, -1, null, b2, num18, num19, num20, num24, modType);
								}

								break;
							}
							/*
							case 1:
							*/
							case byte _ when b2 % 100 == 1:
								/*
								if (Main.tile[num18, num19].type == 21) {
								*/
								if (Main.tile[num18, num19].type == 21 || b2 == 101 && TileID.Sets.BasicChest[Main.tile[num18, num19].type]) {
									Tile tile = Main.tile[num18, num19];
									if (tile.frameX % 36 != 0)
										num18--;

									if (tile.frameY % 36 != 0)
										num19--;

									int number = Chest.FindChest(num18, num19);
									WorldGen.KillTile(num18, num19);
									if (!tile.active())
										NetMessage.TrySendData(34, -1, -1, null, b2, num18, num19, 0f, number);

									break;
								}
								goto default;
							default:
								switch (b2) {
									/*
									case 2: {
									*/
									case byte _ when b2 % 100 == 2: {
										if (modType == 0)
											modType = TileID.Dressers;
	
										//TML: '88' -> 'modType'
										int num22 = WorldGen.PlaceChest(num18, num19, modType, notNearOtherChests: false, num20);

										if (num22 == -1) {
											//TML: Added 'modType' at the end.
											NetMessage.TrySendData(34, whoAmI, -1, null, b2, num18, num19, num20, num22, modType);

											/*
											Item.NewItem(new EntitySource_TileBreak(num18, num19), num18 * 16, num19 * 16, 32, 32, WorldGen.GetItemDrop_Dressers(num20), 1, noBroadcast: true);
											*/
											int itemSpawn = b2 < 100 ? WorldGen.GetItemDrop_Dressers(num20) : TileLoader.GetItemDropFromTypeAndStyle(modType, num20);
											if (itemSpawn > 0)
												Item.NewItem(new EntitySource_TileBreak(num18, num19), num18 * 16, num19 * 16, 32, 32, itemSpawn, 1, noBroadcast: true);
										}
										else {
											//TML: Added 'modType' at the end.
											NetMessage.TrySendData(34, -1, -1, null, b2, num18, num19, num20, num22, modType);
										}

										break;
									}
									/*
									case 3:
									*/
									case byte _ when b2 % 100 == 3:
										/*
										if (Main.tile[num18, num19].type == 88) {
										*/
										if (Main.tile[num18, num19].type == 88 || (b2 == 103 && TileID.Sets.BasicDresser[Main.tile[num18, num19].type])) {
											Tile tile2 = Main.tile[num18, num19];
											num18 -= tile2.frameX % 54 / 18;
											if (tile2.frameY % 36 != 0)
												num19--;

											int number2 = Chest.FindChest(num18, num19);
											WorldGen.KillTile(num18, num19);
											if (!tile2.active())
												NetMessage.TrySendData(34, -1, -1, null, b2, num18, num19, 0f, number2);

											break;
										}
										goto default;
									default:
										switch (b2) {
											case 4: {
												int num23 = WorldGen.PlaceChest(num18, num19, 467, notNearOtherChests: false, num20);
												if (num23 == -1) {
													NetMessage.TrySendData(34, whoAmI, -1, null, b2, num18, num19, num20, num23);
													int itemDrop_Chests = WorldGen.GetItemDrop_Chests(num20, secondType: true);
													if (itemDrop_Chests > 0)
														Item.NewItem(new EntitySource_TileBreak(num18, num19), num18 * 16, num19 * 16, 32, 32, itemDrop_Chests, 1, noBroadcast: true);
												}
												else {
													NetMessage.TrySendData(34, -1, -1, null, b2, num18, num19, num20, num23);
												}

												break;
											}
											case 5:
												if (Main.tile[num18, num19].type == 467) {
													Tile tile3 = Main.tile[num18, num19];
													if (tile3.frameX % 36 != 0)
														num18--;

													if (tile3.frameY % 36 != 0)
														num19--;

													int number3 = Chest.FindChest(num18, num19);
													WorldGen.KillTile(num18, num19);
													if (!tile3.active())
														NetMessage.TrySendData(34, -1, -1, null, b2, num18, num19, 0f, number3);
												}
												break;
										}
										break;
								}
								break;
						}

						break;
					}
				}

				switch (b2) {
					/*
					case 0:
					*/
					case byte _ when b2 % 100 == 0:
						if (num21 == -1) {
							WorldGen.KillTile(num18, num19);
							break;
						}
						SoundEngine.PlaySound(0, num18 * 16, num19 * 16);

						if (modType == 0)
							modType = TileID.Containers;

						//TML: '21' -> 'modType'.
						WorldGen.PlaceChestDirect(num18, num19, modType, num20, num21);
						break;
					/*
					case 2:
					*/
					case byte _ when b2 % 100 == 2:
						if (num21 == -1) {
							WorldGen.KillTile(num18, num19);
							break;
						}
						SoundEngine.PlaySound(0, num18 * 16, num19 * 16);

						if (modType == 0)
							modType = TileID.Dressers;

						//TML: '88' -> 'modType'.
						WorldGen.PlaceDresserDirect(num18, num19, modType, num20, num21);
						break;
					case 4:
						if (num21 == -1) {
							WorldGen.KillTile(num18, num19);
							break;
						}
						SoundEngine.PlaySound(0, num18 * 16, num19 * 16);
						WorldGen.PlaceChestDirect(num18, num19, 467, num20, num21);
						break;
					default:
						Chest.DestroyChestDirect(num18, num19, num21);
						WorldGen.KillTile(num18, num19);
						break;
				}

				break;
			}
			case 35: {
				int num170 = reader.ReadByte();
				if (Main.netMode == 2)
					num170 = whoAmI;

				int num171 = reader.ReadInt16();
				if (num170 != Main.myPlayer || Main.ServerSideCharacter)
					Main.player[num170].HealEffect(num171);

				if (Main.netMode == 2)
					NetMessage.TrySendData(35, -1, whoAmI, null, num170, num171);

				break;
			}
			case 36: {
				int num145 = reader.ReadByte();
				if (Main.netMode == 2)
					num145 = whoAmI;

				Player player15 = Main.player[num145];
				bool flag14 = player15.zone5[0];
				player15.zone1 = reader.ReadByte();
				player15.zone2 = reader.ReadByte();
				player15.zone3 = reader.ReadByte();
				player15.zone4 = reader.ReadByte();
				player15.zone5 = reader.ReadByte();
				player15.townNPCs = reader.ReadByte();

				BiomeLoader.ReceiveCustomBiomes(player15, reader);

				//TML: Recalculate the 'not in any biome' value.
				player15.ZonePurity = player15.InZonePurity();

				if (Main.netMode == 2) {
					if (!flag14 && player15.zone5[0])
						NPC.Spawner.SpawnFaelings(player15);

					NetMessage.TrySendData(36, -1, whoAmI, null, num145);
				}

				break;
			}
			case 37:
				Main.ServerHasPassword = true;
				if (Main.netMode == 1) {
					if (Main.autoPass) {
						NetMessage.TrySendData(38);
						break;
					}

					Netplay.ServerPassword = "";
					Main.menuMode = 31;
				}
				break;
			case 38:
				if (Main.netMode == 2) {
					if (reader.ReadString() == Netplay.ServerPassword) {
						Netplay.Clients[whoAmI].State = 1;

						if (ModNet.isModdedClient[whoAmI]) {
							ModNet.SyncMods(whoAmI);
							return;
						}

						NetMessage.TrySendData(3, whoAmI);
					}
					else {
						NetMessage.TrySendData(2, whoAmI, -1, Lang.mp[1].ToNetworkText());
					}
				}
				break;
			case 39: {
				int num75 = reader.ReadInt16();
				WorldItem worldItem = Main.item[num75];
				bool forceAssignToServer = reader.ReadBoolean();
				if (Main.netMode == 1) {
					if (worldItem.playerIndexTheItemIsReservedFor == Main.myPlayer)
						worldItem.FindOwner(forceAssignToServer: true);
				}
				else if (worldItem.playerIndexTheItemIsReservedFor == whoAmI) {
					worldItem.timeSinceTheItemHasBeenReservedForSomeone = 0;
					worldItem.playerIndexTheItemIsReservedFor = 255;
					worldItem.FindOwner(forceAssignToServer);
					if (worldItem.playerIndexTheItemIsReservedFor == 255)
						NetMessage.TrySendData(22, -1, whoAmI, null, num75);
				}

				break;
			}
			case 40: {
				int num27 = reader.ReadByte();
				if (Main.netMode == 2)
					num27 = whoAmI;

				int talkNPC = reader.ReadInt16();
				Main.player[num27].SetTalkNPC(talkNPC);
				if (Main.netMode == 2)
					NetMessage.TrySendData(40, -1, whoAmI, null, num27);

				break;
			}
			case 41: {
				int num9 = reader.ReadByte();
				if (Main.netMode == 2)
					num9 = whoAmI;

				Player player2 = Main.player[num9];
				player2.itemRotation = reader.ReadSingle();
				// TML changes how item synchronization works, making it based on remote players' already-synchronized input.
				// Setting itemAnimation in this packet would interfere with that. #ItemTimeOnAllClients
				/*
				player2.itemAnimation = reader.ReadInt16();
				player2.itemAnimationMax = reader.ReadInt16();
				*/
				_ = reader.ReadInt16();
				_ = reader.ReadInt16();
				player2.channel = player2.inventory[player2.selectedItem].channel;
				/*
				player2.reuseDelay = player2.inventory[player2.selectedItem].reuseDelay;
				*/
				if (Main.netMode == 2)
					NetMessage.TrySendData(41, -1, whoAmI, null, num9);

				break;
			}
			case 42: {
				int num203 = reader.ReadByte();
				if (Main.netMode == 2)
					num203 = whoAmI;
				else if (Main.myPlayer == num203 && !Main.ServerSideCharacter)
					break;

				int statMana = reader.ReadInt16();
				int statManaMax = reader.ReadInt16();
				Main.player[num203].statMana = statMana;
				Main.player[num203].statManaMax = statManaMax;
				break;
			}
			case 43: {
				int num182 = reader.ReadByte();
				if (Main.netMode == 2)
					num182 = whoAmI;

				int num183 = reader.ReadInt16();
				if (num182 != Main.myPlayer)
					Main.player[num182].ManaEffect(num183);

				if (Main.netMode == 2)
					NetMessage.TrySendData(43, -1, whoAmI, null, num182, num183);

				break;
			}
			case 45:
			case 157: {
				int num129 = reader.ReadByte();
				if (Main.netMode == 2)
					num129 = whoAmI;

				int num130 = reader.ReadByte();
				Player player12 = Main.player[num129];
				int team = player12.team;
				player12.team = num130;
				Color color2 = Main.teamColor[num130];
				if (Main.netMode != 2)
					break;

				NetMessage.TrySendData(45, -1, whoAmI, null, num129);
				LocalizedText localizedText = Lang.mp[13 + num130];
				if (num130 == 5)
					localizedText = Lang.mp[22];

				for (int num131 = 0; num131 < 255; num131++) {
					if (num131 == whoAmI || (team > 0 && Main.player[num131].team == team) || (num130 > 0 && Main.player[num131].team == num130))
						ChatHelper.SendChatMessageToClient(NetworkText.FromKey(localizedText.Key, player12.name), color2, num131);
				}

				if (b == 157 && Main.teamBasedSpawnsSeed) {
					Point spawnPoint2 = Point.Zero;
					if (ExtraSpawnPointManager.TryGetExtraSpawnPointForTeam(num130, out spawnPoint2)) {
						RemoteClient.CheckSection(whoAmI, spawnPoint2.ToWorldCoordinates());
						NetMessage.SendData(158, num129, -1, null, num129);
					}
				}

				break;
			}
			case 46:
				if (Main.netMode == 2) {
					short i2 = reader.ReadInt16();
					int j2 = reader.ReadInt16();
					int num116 = Sign.ReadSign(i2, j2);
					if (num116 >= 0)
						NetMessage.TrySendData(47, whoAmI, -1, null, num116, whoAmI);
				}
				break;
			case 47: {
				int num36 = reader.ReadInt16();
				int x2 = reader.ReadInt16();
				int y2 = reader.ReadInt16();
				string text2 = reader.ReadString();
				int num37 = reader.ReadByte();
				BitsByte bitsByte19 = reader.ReadByte();
				if (num36 >= 0 && num36 < 32000) {
					string text3 = null;
					if (Main.sign[num36] != null)
						text3 = Main.sign[num36].text;

					Main.sign[num36] = new Sign();
					Main.sign[num36].x = x2;
					Main.sign[num36].y = y2;
					Sign.TextSign(num36, text2);
					if (Main.netMode == 2 && text3 != text2) {
						num37 = whoAmI;
						NetMessage.TrySendData(47, -1, whoAmI, null, num36, num37);
					}

					if (Main.netMode == 1 && num37 == Main.myPlayer && Main.sign[num36] != null && !bitsByte19[0])
						Main.LocalPlayer.OpenSign(num36);
				}

				break;
			}
			case 48: {
				int num249 = reader.ReadInt16();
				int num250 = reader.ReadInt16();
				byte b19 = reader.ReadByte();
				byte liquidType = reader.ReadByte();
				if (Main.netMode == 2 && Netplay.SpamCheck) {
					int num251 = whoAmI;
					int num252 = (int)(Main.player[num251].position.X + (float)(Main.player[num251].width / 2));
					int num253 = (int)(Main.player[num251].position.Y + (float)(Main.player[num251].height / 2));
					int num254 = 10;
					int num255 = num252 - num254;
					int num256 = num252 + num254;
					int num257 = num253 - num254;
					int num258 = num253 + num254;
					if (num249 < num255 || num249 > num256 || num250 < num257 || num250 > num258)
						Netplay.Clients[whoAmI].SpamWater += 1f;
				}

				if (Main.tile[num249, num250] == null)
					Main.tile[num249, num250] = new Tile();

				// Can't lock on struct. Lock does nothing anyway as this is the only place it's acquired
				/*
				lock (Main.tile[num249, num250]) {
				*/
				{
					Main.tile[num249, num250].liquid = b19;
					Main.tile[num249, num250].liquidType(liquidType);
					if (Main.netMode == 2) {
						WorldGen.SquareTileFrame(num249, num250);
						if (b19 == 0)
							NetMessage.SendData(48, -1, whoAmI, null, num249, num250);
					}

					break;
				}
			}
			case 49:
				if (Netplay.Connection.State == 6) {
					Netplay.Connection.State = 10;
					Main.player[Main.myPlayer].Spawn(PlayerSpawnContext.SpawningIntoWorld);
				}
				break;
			case 50: {
				int num200 = reader.ReadByte();
				if (Main.netMode == 2)
					num200 = whoAmI;
				else if (num200 == Main.myPlayer && !Main.ServerSideCharacter)
					break;

				Player player17 = Main.player[num200];
				int num201 = 0;
				int num202;
				while ((num202 = reader.ReadUInt16()) > 0) {
					player17.buffType[num201] = num202;
					player17.buffTime[num201] = 60;
					num201++;
				}

				Array.Clear(player17.buffType, num201, player17.buffType.Length - num201);
				Array.Clear(player17.buffTime, num201, player17.buffTime.Length - num201);
				if (Main.netMode == 2)
					NetMessage.TrySendData(50, -1, whoAmI, null, num200);

				break;
			}
			case 51: {
				byte b12 = reader.ReadByte();
				if (Main.netMode == 2)
					b12 = (byte)whoAmI;

				byte b13 = reader.ReadByte();
				switch (b13) {
					case 1:
						NPC.SpawnSkeletron(b12);
						break;
					case 2:
						if (Main.netMode == 2)
							NetMessage.TrySendData(51, -1, whoAmI, null, b12, (int)b13);
						else
							SoundEngine.PlaySound(SoundID.Item1, (int)Main.player[b12].position.X, (int)Main.player[b12].position.Y);
						break;
					case 3:
						if (Main.netMode == 2)
							Main.Sundialing();
						break;
					case 4:
						Main.npc[b12].BigMimicSpawnSmoke();
						break;
					case 5:
						if (Main.netMode == 2) {
							NPC nPC5 = new NPC();
							nPC5.SetDefaults(664);
							Main.BestiaryTracker.Kills.RegisterKill(nPC5);
						}
						break;
					case 6:
						if (Main.netMode == 2)
							Main.Moondialing();
						break;
					case 10:
						NPC.freeCake = false;
						if (Main.netMode == 2)
							NetMessage.TrySendData(51, -1, whoAmI, null, 0, (int)b13);
						break;
				}

				break;
			}
			case 52: {
				int num152 = reader.ReadByte();
				int num153 = reader.ReadInt16();
				int num154 = reader.ReadInt16();
				if (num152 == 1) {
					Chest.Unlock(num153, num154);
					if (Main.netMode == 2) {
						NetMessage.TrySendData(52, -1, whoAmI, null, 0, num152, num153, num154);
						NetMessage.SendTileSquare(-1, num153, num154, 2);
					}
				}

				if (num152 == 2) {
					WorldGen.UnlockDoor(num153, num154);
					if (Main.netMode == 2) {
						NetMessage.TrySendData(52, -1, whoAmI, null, 0, num152, num153, num154);
						NetMessage.SendTileSquare(-1, num153, num154, 2);
					}
				}

				if (num152 == 3) {
					Chest.Lock(num153, num154);
					if (Main.netMode == 2) {
						NetMessage.TrySendData(52, -1, whoAmI, null, 0, num152, num153, num154);
						NetMessage.SendTileSquare(-1, num153, num154, 2);
					}
				}

				break;
			}
			case 53: {
				int num151 = reader.ReadInt16();
				int type13 = reader.ReadUInt16();
				int time = reader.ReadInt16();
				Main.npc[num151].AddBuff(type13, time, quiet: true);
				if (Main.netMode == 2)
					NetMessage.TrySendData(54, -1, -1, null, num151);

				break;
			}
			case 54:
				if (Main.netMode == 1) {
					int num119 = reader.ReadInt16();
					NPC nPC2 = Main.npc[num119];
					int num120 = 0;
					int num121;
					while ((num121 = reader.ReadUInt16()) > 0) {
						nPC2.buffType[num120] = num121;
						nPC2.buffTime[num120] = reader.ReadUInt16();
						num120++;
					}

					Array.Clear(nPC2.buffType, num120, nPC2.buffType.Length - num120);
					Array.Clear(nPC2.buffTime, num120, nPC2.buffTime.Length - num120);
				}
				break;
			case 55: {
				int num87 = reader.ReadByte();
				int num88 = reader.ReadUInt16();
				int num89 = reader.ReadInt32();
				if ((Main.netMode != 2 || (Main.player[num87].hostile && Main.player[whoAmI].hostile && Main.pvpBuff[num88])) && (Main.netMode != 1 || num87 == Main.myPlayer)) {
					if (Main.netMode == 2)
						NetMessage.TrySendData(55, num87, -1, null, num87, num88, num89);
					else
						Main.player[num87].AddBuff(num88, num89, fromNetPvP: true);
				}

				break;
			}
			case 56: {
				int num33 = reader.ReadInt16();
				if (num33 >= 0 && num33 < Main.maxNPCs) {
					if (Main.netMode == 1) {
						string givenName = reader.ReadString();
						Main.npc[num33].GivenName = givenName;
						int townNpcVariationIndex = reader.ReadInt32();
						Main.npc[num33].townNpcVariationIndex = townNpcVariationIndex;
					}
					else if (Main.netMode == 2) {
						NetMessage.TrySendData(56, whoAmI, -1, null, num33);
					}
				}

				break;
			}
			case 57:
				if (Main.netMode == 1) {
					WorldGen.tGood = reader.ReadByte();
					WorldGen.tEvil = reader.ReadByte();
					WorldGen.tBlood = reader.ReadByte();
				}
				break;
			case 58: {
				int num14 = reader.ReadByte();
				if (Main.netMode == 2)
					num14 = whoAmI;

				float num15 = reader.ReadSingle();
				if (Main.netMode == 2) {
					NetMessage.TrySendData(58, -1, whoAmI, null, whoAmI, num15);
					break;
				}

				Player player3 = Main.player[num14];
				int type2 = player3.inventory[player3.selectedItem].type;
				switch (type2) {
					case 4057:
					case 4372:
					case 4715:
						player3.PlayGuitarChord(num15);
						break;
					case 4673:
						player3.PlayDrums(num15);
						break;
					default: {
						Main.musicPitch = num15;
						LegacySoundStyle type3 = SoundID.Item26;
						if (type2 == 507)
							type3 = SoundID.Item35;

						if (type2 == 1305)
							type3 = SoundID.Item47;

						SoundEngine.PlaySound(type3, player3.position);
						break;
					}
				}

				break;
			}
			case 59: {
				int num34 = reader.ReadInt16();
				int num35 = reader.ReadInt16();
				Wiring.SetCurrentUser(whoAmI);
				Wiring.HitSwitch(num34, num35);
				Wiring.SetCurrentUser();
				if (Main.netMode == 2)
					NetMessage.TrySendData(59, -1, whoAmI, null, num34, num35);

				break;
			}
			case 60: {
				int num236 = reader.ReadInt16();
				int num237 = reader.ReadInt16();
				int num238 = reader.ReadInt16();
				byte b16 = reader.ReadByte();
				if (num236 >= Main.maxNPCs) {
					NetMessage.BootPlayer(whoAmI, NetworkText.FromKey("Net.CheatingInvalid"));
					break;
				}

				NPC nPC7 = Main.npc[num236];
				bool isLikeATownNPC = nPC7.isLikeATownNPC;
				if (Main.netMode == 1) {
					nPC7.homeless = b16 == 1;
					nPC7.homeTileX = num237;
					nPC7.homeTileY = num238;
				}

				if (!isLikeATownNPC)
					break;

				if (Main.netMode == 1) {
					switch (b16) {
						case 1:
							WorldGen.TownManager.KickOut(nPC7.type);
							break;
						case 2:
							WorldGen.TownManager.SetRoom(nPC7.type, num237, num238);
							break;
					}
				}
				else if (b16 == 1) {
					WorldGen.kickOut(num236);
				}
				else {
					WorldGen.moveRoom(num237, num238, num236);
				}

				break;
			}
			case 61: {
				int num213 = reader.ReadInt16();
				int num214 = reader.ReadInt16();
				if (Main.netMode != 2)
					break;

				if (num214 >= 0 && NPCID.Sets.MPAllowedEnemies[num214]) {
					if (!NPC.AnyNPCs(num214))
						NPC.SpawnOnPlayer(num213, num214);
				}
				else if (num214 == -4) {
					if (!Main.dayTime && !DD2Event.Ongoing) {
						ChatHelper.BroadcastChatMessage(NetworkText.FromKey(Lang.misc[31].Key), ChatColors.World);
						Main.startPumpkinMoon();
						NetMessage.TrySendData(7);
						NetMessage.TrySendData(78, -1, -1, null, 0, 1f, 2f, 1f);
					}
				}
				else if (num214 == -5) {
					if (!Main.dayTime && !DD2Event.Ongoing) {
						ChatHelper.BroadcastChatMessage(NetworkText.FromKey(Lang.misc[34].Key), ChatColors.World);
						Main.startSnowMoon();
						NetMessage.TrySendData(7);
						NetMessage.TrySendData(78, -1, -1, null, 0, 1f, 1f, 1f);
					}
				}
				else if (num214 == -6) {
					if (Main.dayTime && !Main.eclipse) {
						if (Main.remixWorld)
							ChatHelper.BroadcastChatMessage(NetworkText.FromKey(Lang.misc[106].Key), ChatColors.World);
						else
							ChatHelper.BroadcastChatMessage(NetworkText.FromKey(Lang.misc[20].Key), ChatColors.World);

						Main.eclipse = true;
						NetMessage.TrySendData(7);
					}
				}
				else if (num214 == -7) {
					Main.invasionDelay = 0;
					Main.StartInvasion(4);
					NetMessage.TrySendData(7);
					NetMessage.TrySendData(78, -1, -1, null, 0, 1f, Main.invasionType + 3);
				}
				else if (num214 == -8) {
					if (NPC.downedGolemBoss && Main.hardMode && !NPC.AnyDanger() && !NPC.AnyoneNearCultists()) {
						WorldGen.StartImpendingDoom(720);
						NetMessage.TrySendData(7);
					}
				}
				else if (num214 == -10) {
					if (!Main.dayTime && !Main.bloodMoon) {
						ChatHelper.BroadcastChatMessage(NetworkText.FromKey(Lang.misc[8].Key), ChatColors.World);
						Main.bloodMoon = true;
						if (Main.GetMoonPhase() == MoonPhase.Empty)
							Main.moonPhase = 5;

						AchievementsHelper.NotifyProgressionEvent(4);
						NetMessage.TrySendData(7);
					}
				}
				else if (num214 == -11) {
					ChatHelper.BroadcastChatMessage(NetworkText.FromKey("Misc.CombatBookUsed"), ChatColors.World);
					NPC.combatBookWasUsed = true;
					NetMessage.TrySendData(7);
				}
				else if (num214 == -12) {
					NPC.UnlockOrExchangePet(ref NPC.boughtCat, 637, "Misc.LicenseCatUsed", num214);
				}
				else if (num214 == -13) {
					NPC.UnlockOrExchangePet(ref NPC.boughtDog, 638, "Misc.LicenseDogUsed", num214);
				}
				else if (num214 == -14) {
					NPC.UnlockOrExchangePet(ref NPC.boughtBunny, 656, "Misc.LicenseBunnyUsed", num214);
				}
				else if (num214 == -15) {
					NPC.UnlockOrExchangePet(ref NPC.unlockedSlimeBlueSpawn, 670, "Misc.LicenseSlimeUsed", num214);
				}
				else if (num214 == -16) {
					NPC.SpawnMechQueen(num213);
				}
				else if (num214 == -17) {
					ChatHelper.BroadcastChatMessage(NetworkText.FromKey("Misc.CombatBookVolumeTwoUsed"), ChatColors.World);
					NPC.combatBookVolumeTwoWasUsed = true;
					NetMessage.TrySendData(7);
				}
				else if (num214 == -18) {
					ChatHelper.BroadcastChatMessage(NetworkText.FromKey("Misc.PeddlersSatchelUsed"), ChatColors.World);
					NPC.peddlersSatchelWasUsed = true;
					NetMessage.TrySendData(7);
				}
				else if (num214 == -19) {
					Main.StartSlimeRain();
				}
				else if (num214 < 0) {
					int num215 = 1;
					if (num214 > -InvasionID.Count)
						num215 = -num214;

					if (num215 > 0 && Main.invasionType == 0) {
						Main.invasionDelay = 0;
						Main.StartInvasion(num215);
					}

					NetMessage.TrySendData(7);
					NetMessage.TrySendData(78, -1, -1, null, 0, 1f, Main.invasionType + 3);
				}

				break;
			}
			case 62: {
				int num178 = reader.ReadByte();
				int num179 = reader.ReadByte();
				if (Main.netMode == 2)
					num178 = whoAmI;

				if (num179 == 1)
					Main.player[num178].NinjaDodge();

				if (num179 == 2)
					Main.player[num178].ShadowDodge();

				if (num179 == 4)
					Main.player[num178].BrainOfConfusionDodge();

				if (num179 == 5)
					Main.player[num178].DoMysticSashDodge();

				if (Main.netMode == 2)
					NetMessage.TrySendData(62, -1, whoAmI, null, num178, num179);

				break;
			}
			case 63: {
				int num155 = reader.ReadInt16();
				int num156 = reader.ReadInt16();
				byte b10 = reader.ReadByte();
				byte b11 = reader.ReadByte();
				if (b11 == 0)
					WorldGen.paintTile(num155, num156, b10);
				else
					WorldGen.paintCoatTile(num155, num156, b10);

				if (Main.netMode == 2)
					NetMessage.TrySendData(63, -1, whoAmI, null, num155, num156, (int)b10, (int)b11);

				break;
			}
			case 64: {
				int num132 = reader.ReadInt16();
				int num133 = reader.ReadInt16();
				byte b8 = reader.ReadByte();
				byte b9 = reader.ReadByte();
				if (b9 == 0)
					WorldGen.paintWall(num132, num133, b8);
				else
					WorldGen.paintCoatWall(num132, num133, b8);

				if (Main.netMode == 2)
					NetMessage.TrySendData(64, -1, whoAmI, null, num132, num133, (int)b8, (int)b9);

				break;
			}
			case 65: {
				BitsByte bitsByte27 = reader.ReadByte();
				int num94 = reader.ReadInt16();
				if (Main.netMode == 2)
					num94 = whoAmI;

				Vector2 vector2 = reader.ReadVector2();
				int num95 = 0;
				num95 = reader.ReadByte();
				int num96 = 0;
				if (bitsByte27[0])
					num96++;

				if (bitsByte27[1])
					num96 += 2;

				bool flag10 = false;
				if (bitsByte27[2])
					flag10 = true;

				int num97 = 0;
				if (bitsByte27[3])
					num97 = reader.ReadInt32();

				if (flag10)
					vector2 = Main.player[num94].position;

				switch (num96) {
					case 0:
						Main.player[num94].Teleport(vector2, num95, num97);
						if (Main.netMode == 2)
							NetMessage.TrySendData(65, -1, whoAmI, null, 0, num94, vector2.X, vector2.Y, num95, flag10.ToInt(), num97);
						if (Main.netMode == 1 && num94 == Main.myPlayer)
							NetMessage.TrySendData(65, -1, -1, null, 3, num94);
						break;
					case 1:
						Main.npc[num94].Teleport(vector2, num95, num97);
						Main.npc[num94].netOffset *= 0f;
						break;
					case 2: {
						Main.player[num94].Teleport(vector2, num95, num97);
						if (Main.netMode != 2)
							break;

						RemoteClient.CheckSection(whoAmI, vector2);
						NetMessage.TrySendData(65, -1, -1, null, 0, num94, vector2.X, vector2.Y, num95, flag10.ToInt(), num97);
						int num98 = -1;
						float num99 = 9999f;
						for (int num100 = 0; num100 < 255; num100++) {
							if (Main.player[num100].active && num100 != whoAmI) {
								Vector2 vector3 = Main.player[num100].position - Main.player[whoAmI].position;
								if (vector3.Length() < num99) {
									num99 = vector3.Length();
									num98 = num100;
								}
							}
						}

						if (num98 >= 0)
							ChatHelper.BroadcastChatMessage(NetworkText.FromKey("Game.HasTeleportedTo", Main.player[whoAmI].name, Main.player[num98].name), new Color(250, 250, 0));

						break;
					}
					case 3:
						Invariant.Assert(Main.netMode == 2, "TeleportEntity player ack on client");
						Invariant.Assert(Main.player[num94].unacknowledgedTeleports-- >= 0, "TeleportEntity player acks > teleports");
						break;
				}

				break;
			}
			case 66: {
				int num76 = reader.ReadByte();
				int num77 = reader.ReadInt16();
				if (num77 > 0) {
					Player player5 = Main.player[num76];
					player5.statLife += num77;
					if (player5.statLife > player5.statLifeMax2)
						player5.statLife = player5.statLifeMax2;

					player5.HealEffect(num77, broadcast: false);
					if (Main.netMode == 2)
						NetMessage.TrySendData(66, -1, whoAmI, null, num76, num77);
				}

				break;
			}
			case 68: {
				string clientUUID = reader.ReadString();
				if (Main.netMode == 2) {
					Logging.tML.Info($"[NingCompat] client {whoAmI} msg68 uuid: {(clientUUID != null && clientUUID.Length > 120 ? clientUUID.Substring(0, 120) : clientUUID)}");
					NingCompat.HandleBunnyHello(whoAmI, clientUUID);
				}
				break;
			}
			case 69: {
				int num10 = reader.ReadInt16();
				int num11 = reader.ReadInt16();
				int num12 = reader.ReadInt16();
				if (Main.netMode == 1) {
					if (num10 >= 0 && num10 < 8000) {
						Chest chest = Main.chest[num10];
						if (chest == null)
							chest = Chest.CreateWorldChest(num10, num11, num12);
						else if (chest.x != num11 || chest.y != num12)
							break;

						chest.name = reader.ReadString();
					}
				}
				else {
					if (num10 < -1 || num10 >= 8000)
						break;

					if (num10 == -1) {
						num10 = Chest.FindChest(num11, num12);
						if (num10 == -1)
							break;
					}

					Chest chest2 = Main.chest[num10];
					if (chest2.x == num11 && chest2.y == num12)
						NetMessage.TrySendData(69, whoAmI, -1, null, num10, num11, num12);
				}

				break;
			}
			case 70:
				if (Main.netMode == 2) {
					int num239 = reader.ReadInt16();
					if (num239 >= 0 && num239 < Main.maxNPCs)
						NPC.CatchNPC(num239, whoAmI);
				}
				break;
			case 71:
				if (Main.netMode == 2) {
					int x15 = reader.ReadInt32();
					int y15 = reader.ReadInt32();
					int type20 = reader.ReadInt16();
					byte style3 = reader.ReadByte();
					NPC.ReleaseNPC(x15, y15, type20, style3, whoAmI);
				}
				break;
			case 72:
				if (Main.netMode == 1) {
					for (int num231 = 0; num231 < Main.TravelShopMaxSlots; num231++) {
						Main.travelShop[num231] = reader.ReadInt16();
					}
				}
				break;
			case 73:
				switch (reader.ReadByte()) {
					case 0:
						Main.player[whoAmI].TeleportationPotion();
						break;
					case 1:
						Main.player[whoAmI].MagicConch();
						break;
					case 2:
						Main.player[whoAmI].DemonConch();
						break;
					case 3:
						Main.player[whoAmI].Shellphone_Spawn();
						break;
					case 4:
						Main.player[whoAmI].PlayerNoSpaceTeleport();
						break;
				}
				break;
			case 74:
				if (Main.netMode == 1) {
					Main.anglerQuest = reader.ReadByte();
					Main.anglerQuestFinished = reader.ReadBoolean();
				}
				break;
			case 75:
				if (Main.netMode == 2) {
					string name = Main.player[whoAmI].name;
					if (!Main.anglerWhoFinishedToday.Contains(name))
						Main.anglerWhoFinishedToday.Add(name);
				}
				break;
			case 76: {
				int num195 = reader.ReadByte();
				if (num195 != Main.myPlayer || Main.ServerSideCharacter) {
					if (Main.netMode == 2)
						num195 = whoAmI;

					Player obj7 = Main.player[num195];
					obj7.anglerQuestsFinished = reader.ReadInt32();
					obj7.golferScoreAccumulated = reader.ReadInt32();
					if (Main.netMode == 2)
						NetMessage.TrySendData(76, -1, whoAmI, null, num195);
				}

				break;
			}
			case 77: {
				short type17 = reader.ReadInt16();
				ushort tileType = reader.ReadUInt16();
				short x13 = reader.ReadInt16();
				short y13 = reader.ReadInt16();
				Animation.NewTemporaryAnimation(type17, tileType, x13, y13);
				break;
			}
			case 78:
				if (Main.netMode == 1)
					Main.ReportInvasionProgress(reader.ReadInt32(), reader.ReadInt32(), reader.ReadSByte(), reader.ReadSByte());
				break;
			case 79: {
				int x12 = reader.ReadInt16();
				int y12 = reader.ReadInt16();
				short type15 = reader.ReadInt16();
				int style2 = reader.ReadInt16();
				int num173 = reader.ReadByte();
				int random = reader.ReadSByte();
				int direction = (reader.ReadBoolean() ? 1 : (-1));
				if (Main.netMode == 2) {
					Netplay.Clients[whoAmI].SpamAddBlock += 1f;
					if (!WorldGen.InWorld(x12, y12, 10) || !Netplay.Clients[whoAmI].TileSections[Netplay.GetSectionX(x12), Netplay.GetSectionY(y12)])
						break;
				}

				WorldGen.PlaceObject(x12, y12, type15, mute: false, style2, num173, random, direction);
				if (Main.netMode == 2)
					NetMessage.SendObjectPlacement(whoAmI, x12, y12, type15, style2, num173, random, direction);

				break;
			}
			case 80:
				if (Main.netMode == 1) {
					int num166 = reader.ReadByte();
					int num167 = reader.ReadInt16();
					if (num167 >= -3 && num167 < 8000)
						Main.player[num166].chest = num167;
				}
				break;
			case 81:
				if (Main.netMode == 1) {
					int x11 = (int)reader.ReadSingle();
					int y11 = (int)reader.ReadSingle();
					CombatText.NewText(color: reader.ReadRGB(), amount: reader.ReadInt32(), location: new Rectangle(x11, y11, 0, 0));
				}
				break;
			case 119:
				if (Main.netMode == 1) {
					int x10 = (int)reader.ReadSingle();
					int y10 = (int)reader.ReadSingle();
					CombatText.NewText(color: reader.ReadRGB(), text: NetworkText.Deserialize(reader).ToString(), location: new Rectangle(x10, y10, 0, 0));
				}
				break;
			case 82:
				NetManager.Instance.Read(reader, whoAmI, length);
				break;
			case 84: {
				int num147 = reader.ReadByte();
				if (Main.netMode == 2)
					num147 = whoAmI;

				float stealth = reader.ReadSingle();
				Main.player[num147].stealth = stealth;
				if (Main.netMode == 2)
					NetMessage.TrySendData(84, -1, whoAmI, null, num147);

				break;
			}
			case 85:
				if (Main.netMode == 2 && whoAmI < 255) {
					Player player11 = Main.player[whoAmI];
					QuickStacking.SourceInventory inventory = QuickStacking.ReadNetInventory(player11, reader);
					bool smartStack = reader.ReadBoolean();
					QuickStacking.QuickStackToNearbyChests(player11, inventory, smartStack);
				}
				else if (Main.netMode == 1) {
					QuickStacking.IndicateBlockedChests(Main.LocalPlayer, QuickStacking.ReadBlockedChestList(reader));
				}
				break;
			case 86: {
				if (Main.netMode != 1)
					break;

				int num114 = reader.ReadInt32();
				if (!reader.ReadBoolean()) {
					if (TileEntity.TryGet<TileEntity>(num114, out var result4))
						TileEntity.Remove(result4);
				}
				else {
					//TML: Made 'lightSend' true.
					TileEntity tileEntity = TileEntity.Read(reader, Main.curRelease, networkSend: true, lightSend: true);
					tileEntity.ID = num114;
					TileEntity.Add(tileEntity);
				}

				break;
			}
			case 87:
				if (Main.netMode == 2) {
					int x5 = reader.ReadInt16();
					int y5 = reader.ReadInt16();
					int type9 = reader.ReadByte();
					if (WorldGen.InWorld(x5, y5) && !TileEntity.TryGetAt<TileEntity>(x5, y5, out var _))
						TileEntity.PlaceEntityNet(x5, y5, type9);
				}
				break;
			case 88: {
				if (Main.netMode != 1)
					break;

				int num8 = reader.ReadInt16();
				if (num8 < 0 || num8 > 400)
					break;

				Item inner = Main.item[num8].inner;
				BitsByte bitsByte5 = reader.ReadByte();
				if (bitsByte5[0])
					inner.color.PackedValue = reader.ReadUInt32();

				if (bitsByte5[1])
					inner.damage = reader.ReadUInt16();

				if (bitsByte5[2])
					inner.knockBack = reader.ReadSingle();

				if (bitsByte5[3])
					inner.useAnimation = reader.ReadUInt16();

				if (bitsByte5[4])
					inner.useTime = reader.ReadUInt16();

				if (bitsByte5[5])
					inner.shoot = reader.ReadInt16();

				if (bitsByte5[6])
					inner.shootSpeed = reader.ReadSingle();

				if (bitsByte5[7]) {
					bitsByte5 = reader.ReadByte();
					if (bitsByte5[2])
						inner.scale = reader.ReadSingle();

					if (bitsByte5[3])
						inner.ammo = reader.ReadInt16();

					if (bitsByte5[4])
						inner.useAmmo = reader.ReadInt16();

					if (bitsByte5[5])
						inner.notAmmo = reader.ReadBoolean();
				}

				break;
			}
			case 89: {
				if (Main.netMode != 2)
					break;

				int x = reader.ReadInt16();
				int y = reader.ReadInt16();

				int type = reader.ReadInt16();
				int prefix = reader.ReadByte();
				int stack = reader.ReadInt16();
				Item item = new Item();
				item.SetDefaults(type);
				item.stack = stack;
				item.Prefix(prefix);

				using (Item.DefaultAssignNewItemsToPlayer(whoAmI)) {
					TEItemFrame.TryPlacing(x, y, item, stack);
					break;
				}
			}
			case 91: {
				if (Main.netMode != 1)
					break;

				int num246 = reader.ReadInt32();
				WorldUIAnchor worldUIAnchor;
				switch (reader.ReadByte()) {
					case byte.MaxValue:
						if (EmoteBubble.byID.ContainsKey(num246))
							EmoteBubble.byID.Remove(num246);
						return;
					case 0:
						worldUIAnchor = new WorldUIAnchor(Main.npc[reader.ReadUInt16()]);
						break;
					case 1: {
						Player obj10 = Main.player[reader.ReadByte()];
						worldUIAnchor = new WorldUIAnchor(obj10);
						obj10.emoteTime = 360;
						break;
					}
					case 2: {
						worldUIAnchor = new WorldUIAnchor(((ProjectileKey)reader.ReadInt32()).TryGetActive(out var proj3) ? proj3 : Main.projectile[1000]);
						break;
					}
					default:
						worldUIAnchor = new WorldUIAnchor();
						break;
				}

				int num247 = reader.ReadUInt16();
				int num248 = reader.ReadByte();
				lock (EmoteBubble.byID) {
					if (!EmoteBubble.byID.ContainsKey(num246)) {
						EmoteBubble.byID[num246] = new EmoteBubble(num248, worldUIAnchor, num247);
					}
					else {
						EmoteBubble.byID[num246].lifeTime = num247;
						EmoteBubble.byID[num246].lifeTimeStart = num247;
						EmoteBubble.byID[num246].emote = num248;
						EmoteBubble.byID[num246].anchor = worldUIAnchor;
					}

					EmoteBubble.byID[num246].ID = num246;
					EmoteBubble.OnBubbleChange(num246);
					EmoteBubbleLoader.OnSpawn(EmoteBubble.byID[num246]);
					break;
				}
			}
			case 92: {
				int num232 = reader.ReadInt16();
				int num233 = reader.ReadInt32();
				float num234 = reader.ReadSingle();
				float num235 = reader.ReadSingle();
				if (num232 >= 0 && num232 <= Main.maxNPCs) {
					if (Main.netMode == 1) {
						Main.npc[num232].moneyPing(new Vector2(num234, num235));
						Main.npc[num232].extraValue = num233;
					}
					else {
						Main.npc[num232].extraValue += num233;
						NetMessage.TrySendData(92, -1, -1, null, num232, Main.npc[num232].extraValue, num234, num235);
					}
				}

				break;
			}
			case 94: {
				string text6 = reader.ReadString();
				int num229 = reader.ReadInt32();
				int num230 = (int)reader.ReadSingle();
				reader.ReadSingle();
				if (!DebugOptions.enableDebugCommands)
					break;

				switch (text6) {
					case "/showdebug":
						DebugOptions.Shared_ReportCommandUsage = num230 == 1;
						break;
					case "/randomizeprojslots":
						DebugOptions.Shared_RandomizeProjectileSlots = num230 == 1;
						break;
					case "/setserverping":
						DebugOptions.Shared_ServerPing = num230;
						DebugNetworkStream.Latency = (uint)(num230 / 2);
						break;
					case "/quickload-clientprobe":
						if (Main.netMode == 2)
							NetMessage.SendData(94, -1, whoAmI, NetworkText.FromLiteral(text6), whoAmI);
						else if (Netplay.ServerIPText == "127.0.0.1")
							NetMessage.SendData(94, -1, -1, NetworkText.FromLiteral("/quickload-clientresp " + QuickLoad.Serialize(new QuickLoad.JoinWorld().WithCurrentState())), num229);
						break;
					default: {
						if (!text6.StartsWith("/quickload-clientresp "))
							break;

						if (Main.netMode == 2) {
							NetMessage.SendData(94, num229, -1, NetworkText.FromLiteral(text6));
							break;
						}

						QuickLoad.JoinWorld joinWorld = (QuickLoad.JoinWorld)QuickLoad.Deserialize(text6.Substring("/quickload-clientresp ".Length));
						if (QuickLoad.TryRead(out var config) && config is QuickLoad.JoinWorld) {
							QuickLoad.JoinWorld obj9 = (QuickLoad.JoinWorld)config;
							obj9.ExtraClients.Add(joinWorld);
							QuickLoad.Set(obj9);
							ChatHelper.DisplayMessage(NetworkText.FromLiteral("/quickload added " + Path.GetFileName(joinWorld.PlayerPath)), new Color(250, 250, 0), byte.MaxValue);
						}

						break;
					}
				}

				break;
			}
			case 95: {
				ushort num224 = reader.ReadUInt16();
				int num225 = reader.ReadByte();
				if (Main.netMode != 2)
					break;

				for (int num226 = 0; num226 < 1000; num226++) {
					if (Main.projectile[num226].owner == num224 && Main.projectile[num226].active && Main.projectile[num226].type == 602 && Main.projectile[num226].ai[1] == (float)num225) {
						Main.projectile[num226].Kill();
						NetMessage.TrySendData(29, -1, -1, null, Main.projectile[num226].key);
						break;
					}
				}

				break;
			}
			case 96: {
				int num209 = reader.ReadByte();
				if (Main.netMode == 2)
					num209 = whoAmI;

				Player obj8 = Main.player[num209];
				int num210 = reader.ReadInt16();
				Vector2 newPos2 = reader.ReadVector2();
				Vector2 velocity6 = reader.ReadVector2();
				int lastPortalColorIndex2 = num210 + ((num210 % 2 == 0) ? 1 : (-1));
				obj8.lastPortalColorIndex = lastPortalColorIndex2;
				obj8.Teleport(newPos2, 4, num210);
				obj8.velocity = velocity6;
				if (Main.netMode == 2)
					NetMessage.SendData(96, -1, num209, null, num209, newPos2.X, newPos2.Y, num210);

				break;
			}
			case 97:
				if (Main.netMode == 1)
					AchievementsHelper.NotifyNPCKilledDirect(Main.player[Main.myPlayer], reader.ReadInt16());
				break;
			case 98:
				if (Main.netMode == 1)
					AchievementsHelper.NotifyProgressionEvent(reader.ReadInt16());
				break;
			case 99: {
				int num190 = reader.ReadByte();
				if (Main.netMode == 2)
					num190 = whoAmI;

				Main.player[num190].MinionRestTargetPoint = reader.ReadVector2();
				if (Main.netMode == 2)
					NetMessage.TrySendData(99, -1, whoAmI, null, num190);

				break;
			}
			case 115: {
				int num184 = reader.ReadByte();
				if (Main.netMode == 2)
					num184 = whoAmI;

				Main.player[num184].MinionAttackTargetNPC = reader.ReadInt16();
				if (Main.netMode == 2)
					NetMessage.TrySendData(115, -1, whoAmI, null, num184);

				break;
			}
			case 100: {
				int num180 = reader.ReadUInt16();
				NPC obj6 = Main.npc[num180];
				int num181 = reader.ReadInt16();
				Vector2 newPos = reader.ReadVector2();
				Vector2 velocity5 = reader.ReadVector2();
				int lastPortalColorIndex = num181 + ((num181 % 2 == 0) ? 1 : (-1));
				obj6.lastPortalColorIndex = lastPortalColorIndex;
				obj6.Teleport(newPos, 4, num181);
				obj6.velocity = velocity5;
				obj6.netOffset *= 0f;
				break;
			}
			case 101:
				if (Main.netMode != 2) {
					NPC.ShieldStrengthTowerSolar = reader.ReadUInt16();
					NPC.ShieldStrengthTowerVortex = reader.ReadUInt16();
					NPC.ShieldStrengthTowerNebula = reader.ReadUInt16();
					NPC.ShieldStrengthTowerStardust = reader.ReadUInt16();
					if (NPC.ShieldStrengthTowerSolar < 0)
						NPC.ShieldStrengthTowerSolar = 0;

					if (NPC.ShieldStrengthTowerVortex < 0)
						NPC.ShieldStrengthTowerVortex = 0;

					if (NPC.ShieldStrengthTowerNebula < 0)
						NPC.ShieldStrengthTowerNebula = 0;

					if (NPC.ShieldStrengthTowerStardust < 0)
						NPC.ShieldStrengthTowerStardust = 0;

					if (NPC.ShieldStrengthTowerSolar > NPC.LunarShieldPowerMax)
						NPC.ShieldStrengthTowerSolar = NPC.LunarShieldPowerMax;

					if (NPC.ShieldStrengthTowerVortex > NPC.LunarShieldPowerMax)
						NPC.ShieldStrengthTowerVortex = NPC.LunarShieldPowerMax;

					if (NPC.ShieldStrengthTowerNebula > NPC.LunarShieldPowerMax)
						NPC.ShieldStrengthTowerNebula = NPC.LunarShieldPowerMax;

					if (NPC.ShieldStrengthTowerStardust > NPC.LunarShieldPowerMax)
						NPC.ShieldStrengthTowerStardust = NPC.LunarShieldPowerMax;
				}
				break;
			case 102: {
				int num136 = reader.ReadByte();
				ushort num137 = reader.ReadUInt16();
				Vector2 other = reader.ReadVector2();
				if (Main.netMode == 2) {
					num136 = whoAmI;
					NetMessage.TrySendData(102, -1, -1, null, num136, (int)num137, other.X, other.Y);
					break;
				}

				Player player13 = Main.player[num136];
				for (int num138 = 0; num138 < 255; num138++) {
					Player player14 = Main.player[num138];
					if (!player14.active || player14.dead || (player13.team != 0 && player13.team != player14.team) || !(player14.Distance(other) < 700f))
						continue;

					Vector2 value2 = player13.Center - player14.Center;
					Vector2 vector4 = Vector2.Normalize(value2);
					if (!vector4.HasNaNs()) {
						int type11 = 90;
						float num139 = 0f;
						float num140 = (float)Math.PI / 15f;
						Vector2 spinningpoint = new Vector2(0f, -8f);
						Vector2 vector5 = new Vector2(-3f);
						float num141 = 0f;
						float num142 = 0.005f;
						switch (num137) {
							case 179:
								type11 = 86;
								break;
							case 173:
								type11 = 90;
								break;
							case 176:
								type11 = 88;
								break;
						}

						for (int num143 = 0; (float)num143 < value2.Length() / 6f; num143++) {
							Vector2 position3 = player14.Center + 6f * (float)num143 * vector4 + spinningpoint.RotatedBy(num139) + vector5;
							num139 += num140;
							int num144 = Dust.NewDust(position3, 6, 6, type11, 0f, 0f, 100, default(Color), 1.5f);
							Main.dust[num144].noGravity = true;
							Main.dust[num144].velocity = Vector2.Zero;
							num141 = (Main.dust[num144].fadeIn = num141 + num142);
							Main.dust[num144].velocity += vector4 * 1.5f;
						}
					}

					player14.NebulaLevelup(num137);
				}

				break;
			}
			case 103:
				if (Main.netMode == 1) {
					NPC.MaxMoonLordCountdown = reader.ReadInt32();
					NPC.MoonLordCountdown = reader.ReadInt32();
				}
				break;
			case 104:
				if (Main.netMode == 1 && Main.npcShop > 0) {
					Item[] item3 = Main.instance.shop[Main.npcShop].item;
					int num126 = reader.ReadByte();
					int type10 = reader.ReadInt16();
					int stack4 = reader.ReadInt16();
					int prefixWeWant2 = reader.ReadByte();
					int value = reader.ReadInt32();
					BitsByte bitsByte29 = reader.ReadByte();
					if (num126 < item3.Length) {
						item3[num126] = new Item();
						item3[num126].SetDefaults(type10);
						item3[num126].stack = stack4;
						item3[num126].Prefix(prefixWeWant2);
						item3[num126].value = value;
						item3[num126].buyOnce = bitsByte29[0];
					}
				}
				break;
			case 105:
				if (Main.netMode != 1) {
					short i3 = reader.ReadInt16();
					int j3 = reader.ReadInt16();
					bool on = reader.ReadBoolean();
					WorldGen.ToggleGemLock(i3, j3, on);
				}
				break;
			case 106:
				if (Main.netMode == 1) {
					HalfVector2 halfVector = default(HalfVector2);
					halfVector.PackedValue = reader.ReadUInt32();
					Utils.PoofOfSmoke(halfVector.ToVector2());
				}
				break;
			case 107:
				if (Main.netMode == 1) {
					Color c = reader.ReadRGB();
					string text4 = NetworkText.Deserialize(reader).ToString();
					int widthLimit = reader.ReadInt16();
					Main.NewTextMultiline(text4, force: false, c, widthLimit);
				}
				break;
			case 108:
				if (Main.netMode == 1) {
					int damage2 = reader.ReadInt16();
					float knockBack = reader.ReadSingle();
					int x8 = reader.ReadInt16();
					int y8 = reader.ReadInt16();
					int angle = reader.ReadInt16();
					int ammo = reader.ReadInt16();
					int num113 = reader.ReadByte();
					if (num113 == Main.myPlayer)
						WorldGen.ShootFromCannon(x8, y8, angle, ammo, damage2, knockBack, num113, fromWire: true);
				}
				break;
			case 109:
				if (Main.netMode == 2) {
					short x6 = reader.ReadInt16();
					int y6 = reader.ReadInt16();
					int x7 = reader.ReadInt16();
					int y7 = reader.ReadInt16();
					byte toolMode = reader.ReadByte();
					int num112 = whoAmI;
					WiresUI.Settings.MultiToolMode toolMode2 = WiresUI.Settings.ToolMode;
					WiresUI.Settings.ToolMode = (WiresUI.Settings.MultiToolMode)toolMode;
					Wiring.MassWireOperation(new Point(x6, y6), new Point(x7, y7), Main.player[num112]);
					WiresUI.Settings.ToolMode = toolMode2;
				}
				break;
			case 110: {
				if (Main.netMode != 1)
					break;

				int type7 = reader.ReadInt16();
				int num107 = reader.ReadInt16();
				int num108 = reader.ReadByte();
				if (num108 == Main.myPlayer) {
					Player player10 = Main.player[num108];
					for (int num109 = 0; num109 < num107; num109++) {
						player10.ConsumeItem(type7);
					}

					player10.wireOperationsCooldown = 0;
				}

				break;
			}
			case 111:
				if (Main.netMode == 2)
					BirthdayParty.ToggleManualParty();
				break;
			case 112: {
				int num102 = reader.ReadByte();
				int num103 = reader.ReadInt32();
				int num104 = reader.ReadInt32();
				int num105 = reader.ReadByte();
				int num106 = reader.ReadInt16();
				bool flag12 = reader.ReadByte() == 1;
				switch (num102) {
					case 1:
						if (Main.netMode == 1)
							WorldGen.TreeGrowFX(num103, num104, num105, num106, flag12);
						if (Main.netMode == 2)
							NetMessage.TrySendData(b, -1, -1, null, num102, num103, num104, num105, num106, flag12 ? 1 : 0);
						break;
					case 2:
						NPC.FairyEffects(new Vector2(num103, num104), num106);
						break;
				}

				break;
			}
			case 113: {
				int x3 = reader.ReadInt16();
				int y3 = reader.ReadInt16();
				if (Main.netMode == 2 && !Main.snowMoon && !Main.pumpkinMoon) {
					if (DD2Event.WouldFailSpawningHere(x3, y3))
						DD2Event.FailureMessage(whoAmI);

					DD2Event.SummonCrystal(x3, y3, whoAmI);
				}

				break;
			}
			case 114:
				if (Main.netMode == 1)
					DD2Event.WipeEntities();
				break;
			case 116:
				if (Main.netMode == 1)
					DD2Event.TimeLeftBetweenWaves = reader.ReadInt32();
				break;
			case 117: {
				int num38 = reader.ReadByte();
				bool directHurt = false;
				if (num38 == 255) {
					num38 = reader.ReadByte();
					directHurt = true;
				}

				if (Main.netMode != 2 || whoAmI == num38 || (Main.player[num38].hostile && Main.player[whoAmI].hostile)) {
					if (directHurt)
						goto ReadDirectHurt;

					PlayerDeathReason playerDeathReason2 = PlayerDeathReason.FromReader(reader);
					int damage = reader.ReadInt16();
					int num39 = reader.ReadByte() - 1;
					BitsByte bitsByte20 = reader.ReadByte();
					bool flag4 = bitsByte20[0];
					bool pvp2 = bitsByte20[1];
					bool dodgeable = bitsByte20[2];
					int num40 = reader.ReadSByte();
					Main.player[num38].Hurt(playerDeathReason2, damage, num39, pvp2, quiet: true, flag4, num40, dodgeable);
					if (Main.netMode == 2)
						NetMessage.SendPlayerHurt(num38, playerDeathReason2, damage, num39, flag4, pvp2, num40, dodgeable, -1, whoAmI);

					break;

					ReadDirectHurt:
					BitsByte pack = reader.ReadByte();
					var args = new Player.HurtInfo {
						DamageSource = PlayerDeathReason.FromReader(reader),
						PvP = pack[0],
						CooldownCounter = reader.ReadSByte(),
						Dodgeable = pack[1],
						SourceDamage = reader.Read7BitEncodedInt(),
						Damage = reader.Read7BitEncodedInt(),
						HitDirection = reader.ReadSByte(),
						Knockback = reader.ReadSingle(),
						DustDisabled = pack[2],
						SoundDisabled = pack[3]
					};
					Main.player[num38].Hurt(args, quiet: true);
					if (Main.netMode == 2)
						NetMessage.SendPlayerHurt(num38, args, ignoreClient: whoAmI);
				}

				break;
			}
			case 118: {
				int num28 = reader.ReadByte();
				if (Main.netMode == 2)
					num28 = whoAmI;

				PlayerDeathReason playerDeathReason = PlayerDeathReason.FromReader(reader);
				int num29 = reader.ReadInt16();
				int num30 = reader.ReadByte() - 1;
				bool pvp = ((BitsByte)reader.ReadByte())[0];
				Main.player[num28].KillMe(playerDeathReason, num29, num30, pvp);
				if (Main.netMode == 2)
					NetMessage.SendPlayerDeath(num28, playerDeathReason, num29, num30, pvp, -1, whoAmI);

				break;
			}
			case 120: {
				int num16 = reader.ReadByte();
				if (Main.netMode == 2)
					num16 = whoAmI;

				int num17 = reader.ReadByte();
				if (num17 >= 0 && num17 < EmoteBubbleLoader.EmoteBubbleCount && Main.netMode == 2) {
					EmoteBubble.NewBubble(num17, new WorldUIAnchor(Main.player[num16]), 360);
					EmoteBubble.CheckForNPCsToReactToEmoteBubble(num17, Main.player[num16]);
				}

				break;
			}
			case 121: {
				int num2 = reader.ReadByte();
				if (Main.netMode == 2)
					num2 = whoAmI;

				int num3 = reader.ReadInt32();
				int num4 = reader.ReadByte();
				int num5 = reader.ReadByte();
				if (!TileEntity.TryGet<TEDisplayDoll>(num3, out var result)) {
					TEDisplayDoll.ReadDummySync(num4, num5, reader);
					break;
				}

				result.ReadData(num4, num5, reader);
				if (Main.netMode == 2)
					NetMessage.TrySendData(b, -1, num2, null, num2, num3, num4, num5);

				break;
			}
			case 122: {
				int num227 = reader.ReadInt32();
				int num228 = reader.ReadByte();
				if (Main.netMode == 2)
					num228 = whoAmI;

				if (Main.netMode == 2) {
					if (num227 == -1) {
						Main.player[num228].tileEntityAnchor.Clear();
						NetMessage.TrySendData(b, -1, -1, null, num227, num228);
						break;
					}

					if (!TileEntity.IsOccupied(num227, out var _) && TileEntity.TryGet<TileEntity>(num227, out var result6)) {
						Main.player[num228].tileEntityAnchor.Set(num227, result6.Position.X, result6.Position.Y);
						NetMessage.TrySendData(b, -1, -1, null, num227, num228);
					}
				}

				if (Main.netMode == 1) {
					TileEntity result7;
					if (num227 == -1)
						Main.player[num228].tileEntityAnchor.Clear();
					else if (TileEntity.TryGet<TileEntity>(num227, out result7))
						TileEntity.SetInteractionAnchor(Main.player[num228], result7.Position.X, result7.Position.Y, num227);
				}

				break;
			}
			case 123: {
				if (Main.netMode != 2)
					break;

				int x14 = reader.ReadInt16();
				int y14 = reader.ReadInt16();

				int type19 = reader.ReadInt16();
				int prefix4 = reader.ReadByte();
				int stack8 = reader.ReadInt16();
				Item item = new Item();
				item.SetDefaults(type19);
				item.stack = stack8;
				item.Prefix(prefix4);

				using (Item.DefaultAssignNewItemsToPlayer(whoAmI)) {
					TEWeaponsRack.TryPlacing(x14, y14, item, stack8);
					break;
				}
			}
			case 124: {
				int num206 = reader.ReadByte();
				if (Main.netMode == 2)
					num206 = whoAmI;

				int num207 = reader.ReadInt32();
				int num208 = reader.ReadByte();
				bool flag22 = false;
				if (num208 >= 2) {
					flag22 = true;
					num208 -= 2;
				}

				if (!TileEntity.TryGet<TEHatRack>(num207, out var result5) || num208 >= 2) {
					reader.ReadInt32();
					reader.ReadByte();
					break;
				}

				result5.ReadItem(num208, reader, flag22);
				if (Main.netMode == 2)
					NetMessage.TrySendData(b, -1, num206, null, num206, num207, num208, flag22.ToInt());

				break;
			}
			case 125: {
				int num196 = reader.ReadByte();
				int num197 = reader.ReadInt16();
				int num198 = reader.ReadInt16();
				int num199 = reader.ReadByte();
				if (Main.netMode == 2)
					num196 = whoAmI;

				if (Main.netMode == 1)
					Main.player[Main.myPlayer].GetOtherPlayersPickTile(num197, num198, num199);

				if (Main.netMode == 2)
					NetMessage.TrySendData(125, -1, num196, null, num196, num197, num198, num199);

				break;
			}
			case 126:
				if (Main.netMode == 1)
					NPC.RevengeManager.AddMarkerFromReader(reader);
				break;
			case 127: {
				int markerUniqueID = reader.ReadInt32();
				if (Main.netMode == 1)
					NPC.RevengeManager.DestroyMarker(markerUniqueID);

				break;
			}
			case 128: {
				int num185 = reader.ReadByte();
				int num186 = reader.ReadUInt16();
				int num187 = reader.ReadUInt16();
				int num188 = reader.ReadUInt16();
				int num189 = reader.ReadUInt16();
				if (Main.netMode == 2)
					NetMessage.SendData(128, -1, num185, null, num185, num188, num189, 0f, num186, num187);
				else
					GolfHelper.ContactListener.PutBallInCup_TextAndEffects(new Point(num186, num187), num185, num188, num189);

				break;
			}
			case 129:
				if (Main.netMode == 1) {
					if (Main.LocalPlayer.team > 0)
						NetMessage.SendData(45, -1, -1, null, Main.myPlayer);

					Main.FixUIScale();
					Main.TrySetPreparationState(Main.WorldPreparationState.ProcessingData);
				}
				break;
			case 130: {
				if (Main.netMode != 2)
					break;

				int num174 = reader.ReadUInt16();
				int num175 = reader.ReadUInt16();
				int num176 = reader.ReadInt16();
				if (num176 == 682) {
					if (NPC.unlockedSlimeRedSpawn)
						break;

					NPC.unlockedSlimeRedSpawn = true;
					NetMessage.TrySendData(7);
				}

				num174 *= 16;
				num175 *= 16;
				NPC nPC4 = new NPC();
				nPC4.SetDefaults(num176);
				int type16 = nPC4.type;
				int netID = nPC4.netID;
				int num177 = NPC.NewNPC(new EntitySource_FishedOut(Main.player[whoAmI]), num174, num175, num176);
				if (netID != type16) {
					Main.npc[num177].SetDefaults(netID);
					NetMessage.TrySendData(23, -1, -1, null, num177);
				}

				if (num176 == 682)
					WorldGen.CheckAchievement_RealEstateAndTownSlimes();

				break;
			}
			case 131:
				if (Main.netMode == 1) {
					int num164 = reader.ReadUInt16();
					NPC nPC3 = null;
					nPC3 = ((num164 >= Main.maxNPCs) ? new NPC() : Main.npc[num164]);
					int num165 = reader.ReadByte();
					if (num165 == 1) {
						int time2 = reader.ReadInt32();
						int fromWho = reader.ReadInt16();
						nPC3.GetImmuneTime(fromWho, time2);
					}
				}
				break;
			case 132:
				if (Main.netMode == 1) {
					Point point2 = reader.ReadVector2().ToPoint();
					ushort key = reader.ReadUInt16();
					LegacySoundStyle legacySoundStyle = SoundID.SoundByIndex[key];
					BitsByte bitsByte30 = reader.ReadByte();
					/*
					int num148 = -1;
					float num149 = 1f;
					float num150 = 0f;
					SoundEngine.PlaySound(Style: (!bitsByte30[0]) ? legacySoundStyle.Style : reader.ReadInt32(), volumeScale: (!bitsByte30[1]) ? legacySoundStyle.Volume : MathHelper.Clamp(reader.ReadSingle(), 0f, 1f), pitchOffset: (!bitsByte30[2]) ? legacySoundStyle.GetRandomPitch() : MathHelper.Clamp(reader.ReadSingle(), -1f, 1f), type: legacySoundStyle.SoundId, x: point2.X, y: point2.Y);
					*/

					if (bitsByte30[0])
						legacySoundStyle.Variants = new int[] { reader.ReadInt32() };

					if (bitsByte30[1])
						legacySoundStyle.Volume = MathHelper.Clamp(reader.ReadSingle(), 0f, 1f);

					if (bitsByte30[2])
						legacySoundStyle.Pitch = MathHelper.Clamp(reader.ReadSingle(), 0f, 1f);

					SoundEngine.PlaySound(legacySoundStyle, point2.ToVector2());
				}
				break;
			case 133: {
				if (Main.netMode != 2)
					break;

				int x9 = reader.ReadInt16();
				int y9 = reader.ReadInt16();

				int type12 = reader.ReadInt16();
				int prefix3 = reader.ReadByte();
				int stack5 = reader.ReadInt16();
				Item item = new Item();
				item.SetDefaults(type12);
				item.stack = stack5;
				item.Prefix(prefix3);

				using (Item.DefaultAssignNewItemsToPlayer(whoAmI)) {
					TEFoodPlatter.TryPlacing(x9, y9, item, stack5);
					break;
				}
			}
			case 134: {
				int num135 = reader.ReadByte();
				int ladyBugLuckTimeLeft = reader.ReadInt32();
				float torchLuck = reader.ReadSingle();
				byte luckPotion = reader.ReadByte();
				bool hasGardenGnomeNearby = reader.ReadBoolean();
				bool brokenMirrorBadLuck = reader.ReadBoolean();
				float equipmentBasedLuckBonus = reader.ReadSingle();
				float coinLuck = reader.ReadSingle();
				byte kiteLuckLevel = reader.ReadByte();
				if (Main.netMode == 2)
					num135 = whoAmI;

				Player obj4 = Main.player[num135];
				obj4.ladyBugLuckTimeLeft = ladyBugLuckTimeLeft;
				obj4.torchLuck = torchLuck;
				obj4.luckPotion = luckPotion;
				obj4.HasGardenGnomeNearby = hasGardenGnomeNearby;
				obj4.brokenMirrorBadLuck = brokenMirrorBadLuck;
				obj4.equipmentBasedLuckBonus = equipmentBasedLuckBonus;
				obj4.coinLuck = coinLuck;
				obj4.kiteLuckLevel = kiteLuckLevel;
				obj4.RecalculateLuck();
				if (Main.netMode == 2)
					NetMessage.SendData(134, -1, num135, null, num135);

				break;
			}
			case 135: {
				int num134 = reader.ReadByte();
				if (Main.netMode == 1)
					Main.player[num134].immuneAlpha = 255;

				break;
			}
			case 136: {
				if (Main.netMode == 2)
					break;

				for (int num127 = 0; num127 < 2; num127++) {
					for (int num128 = 0; num128 < 3; num128++) {
						NPC.cavernMonsterType[num127, num128] = reader.ReadUInt16();
					}
				}

				break;
			}
			case 137:
				if (Main.netMode == 2) {
					int num125 = reader.ReadInt16();
					int buffTypeToRemove = reader.ReadUInt16();
					if (num125 >= 0 && num125 < Main.maxNPCs)
						Main.npc[num125].RequestBuffRemoval(buffTypeToRemove);
				}
				break;
			case 139:
				if (Main.netMode != 2) {
					int num124 = reader.ReadByte();
					bool flag13 = reader.ReadBoolean();
					Main.countsAsHostForGameplay[num124] = flag13;
				}
				break;
			case 140: {
				int num122 = reader.ReadByte();
				int num123 = reader.ReadInt32();
				switch (num122) {
					case 0:
						if (Main.netMode == 1)
							CreditsRollEvent.SetRemainingTimeDirect(num123);
						break;
					case 1:
						if (Main.netMode == 2)
							NPC.TransformCopperSlime(num123);
						break;
					case 2:
						if (Main.netMode == 2)
							NPC.TransformElderSlime(num123);
						break;
				}

				break;
			}
			case 141: {
				LucyAxeMessage.MessageSource messageSource = (LucyAxeMessage.MessageSource)reader.ReadByte();
				byte b7 = reader.ReadByte();
				Vector2 velocity2 = reader.ReadVector2();
				int num117 = reader.ReadInt32();
				int num118 = reader.ReadInt32();
				if (Main.netMode == 2)
					NetMessage.SendData(141, -1, whoAmI, null, (int)messageSource, (int)b7, velocity2.X, velocity2.Y, num117, num118);
				else
					LucyAxeMessage.CreateFromNet(messageSource, b7, new Vector2(num117, num118), velocity2);

				break;
			}
			case 142: {
				int num115 = reader.ReadByte();
				if (Main.netMode == 2)
					num115 = whoAmI;

				Player obj3 = Main.player[num115];
				obj3.piggyBankProjTracker.Read(reader);
				obj3.voidLensChest.Read(reader);
				if (Main.netMode == 2)
					NetMessage.TrySendData(142, -1, whoAmI, null, num115);

				break;
			}
			case 143:
				if (Main.netMode == 2)
					DD2Event.AttemptToSkipWaitTime();
				break;
			case 144:
				if (Main.netMode == 2)
					NPC.HaveDryadDoStardewAnimation();
				break;
			case 146:
				if (Main.netMode == 1) {
					switch (reader.ReadByte()) {
						case 0:
							WorldItem.ShimmerEffect(reader.ReadVector2());
							break;
						case 1: {
							Vector2 coinPosition = reader.ReadVector2();
							int coinAmount = reader.ReadInt32();
							Main.player[Main.myPlayer].AddCoinLuck(coinPosition, coinAmount);
							break;
						}
					}
				}
				break;
			case 147: {
				int num110 = reader.ReadByte();
				if (Main.netMode == 2)
					num110 = whoAmI;

				int num111 = reader.ReadByte();
				Main.player[num110].TrySwitchingLoadout(num111);
				ReadAccessoryVisibility(reader, Main.player[num110].hideVisibleAccessory);
				if (Main.netMode == 2)
					NetMessage.TrySendData(b, -1, num110, null, num110, num111);

				break;
			}
			case 149: {
				if (Main.netMode != 2)
					break;

				int x4 = reader.ReadInt16();
				int y4 = reader.ReadInt16();
				int type8 = reader.ReadInt16();
				int prefix2 = reader.ReadByte();
				int stack3 = reader.ReadInt16();
				Item item = new Item();
				item.SetDefaults(type8);
				item.stack = stack3;
				item.Prefix(prefix2);
				using (Item.DefaultAssignNewItemsToPlayer(whoAmI)) {
					TEDeadCellsDisplayJar.TryPlacing(x4, y4, item, stack3);
					break;
				}
			}
			case 150: {
				int num90 = reader.ReadByte();
				if (Main.netMode == 2)
					num90 = whoAmI;

				int num91 = reader.ReadInt16();
				Player player7 = Main.player[num90];
				if (Main.netMode == 2) {
					if (num91 >= 0) {
						player7.SetOrRequestSpectating(num91);
						break;
					}

					player7.spectating = -1;
					NetMessage.SendData(150, -1, whoAmI, null, whoAmI, num91);
				}
				else if (player7 != Main.LocalPlayer || player7.spectating >= 0) {
					player7.spectating = num91;
				}

				break;
			}
			case 152: {
				int num80 = reader.ReadByte();
				if (Main.netMode == 2)
					num80 = whoAmI;

				if (Main.netMode == 2)
					NetMessage.TrySendData(152, -1, whoAmI, null, num80);

				if (Main.netMode == 1) {
					Player player6 = Main.player[num80];
					Item item2 = player6.inventory[player6.selectedItem];
					if (item2.UseSound != null)
						SoundEngine.PlaySound(item2.UseSound, player6.Center /*, item2.useSoundPitch*/);
				}

				break;
			}
			case 153: {
				int num78 = reader.ReadByte();
				int num79 = reader.ReadInt16();
				Main.npc[num78].GetHurtByDebuff(num79);
				if (Main.netMode == 2)
					NetMessage.TrySendData(153, -1, whoAmI, null, num78, num79);

				break;
			}
			case 154:
				if (Main.netMode == 2)
					NetMessage.TrySendData(154, whoAmI);
				else
					Ping.PingRecieved();
				break;
			case 155: {
				short num44 = reader.ReadInt16();
				short newSize = reader.ReadInt16();
				if (num44 >= 0 && num44 < 8000)
					Main.chest[num44].Resize(newSize);

				break;
			}
			case 156:
				if (Main.netMode == 2) {
					Point16 point = new Point16(reader.ReadInt16(), reader.ReadInt16());
					int itemType = reader.ReadInt16();
					if (TileEntity.TryGetAt<TELeashedEntityAnchorWithItem>(point.X, point.Y, out var result2))
						result2.InsertItem(itemType);
				}
				break;
			case 158:
				if (Main.netMode != 2) {
					byte b3 = reader.ReadByte();
					Main.player[b3].Spawn(PlayerSpawnContext.TeamSwap);
				}
				break;
			case 159:
				if (Main.netMode == 2) {
					int sectionX = reader.ReadUInt16();
					int sectionY = reader.ReadUInt16();
					NetMessage.SendSection(whoAmI, sectionX, sectionY);
				}
				break;
			case 160:
				if (Main.netMode != 2) {
					int num32 = reader.ReadInt16();
					Vector2 position = reader.ReadVector2();
					Main.item[num32].position = position;
				}
				break;
			case 161: {
				string text = reader.ReadString();
				Main.player[whoAmI].host = !string.IsNullOrWhiteSpace(Netplay.HostToken) && Netplay.HostToken == text;
				break;
			}
			case 165: {
				int number4 = reader.Read7BitEncodedInt();
				if (Main.netMode == 1)
					NetMessage.TrySendData(165, -1, -1, null, number4);

				break;
			}
			case 163:
				if (Main.netMode == 1) {
					reader.ReadInt32();
					reader.ReadString();
					reader.ReadString();
					reader.ReadUInt16();
					reader.ReadBoolean();
					reader.ReadInt32();
					byte maxNetPlayers = reader.ReadByte();
					reader.ReadByte();
					Main.maxNetPlayers = maxNetPlayers;
					reader.ReadString();
					Main.ServerHasRemoteIP = reader.ReadBoolean();
					Console.WriteLine($"Has Remote IP:{Main.ServerHasRemoteIP}");
					if (Main.ServerHasRemoteIP) {
						IPAddress.TryParse(reader.ReadString(), out Main.ServerRemoteIP);
						Main.ServerRemotePort = reader.ReadInt32();
					}
				}
				else if (Main.netMode == 2) {
					NetMessage.SendData(163, whoAmI, -1, null, -1, -1f, -1f, -1f);
				}
				break;
			case 164: {
				int num6 = reader.ReadByte();
				PlatformUser.Platform platform = (PlatformUser.Platform)reader.ReadByte();
				string id = reader.ReadString();
				string platformName = string.Empty;
				if (platform == PlatformUser.Platform.Nintendo)
					platformName = reader.ReadString();

				bool host = reader.ReadBoolean();
				if (Main.netMode != 2 || num6 == whoAmI)
					Main.player[num6].UserData = new PlatformUser(id, platform, platformName, host);

				break;
			}
			case MessageID.InGameChangeConfig:
				ModLoader.Config.ConfigManager.HandleInGameChangeConfigPacket(reader, whoAmI);
				return;
			case MessageID.ModPacket:
				ModNet.HandleModPacket(reader, whoAmI, length);
				return;
			case MessageID.SyncMods:
				if (Main.netMode == 1) {
					ModNet.SyncClientMods(reader);
				}
				else {
					ModNet.SendNetIDs(whoAmI);
					NetMessage.SendData(3, whoAmI);
				}
				return;
			case MessageID.ModFile:
				if (Main.netMode == 1)
					ModNet.ReceiveMod(reader);
				else
					ModNet.SendMod(reader.ReadString(), whoAmI);
				return;
			case MessageID.KeepAliveDuringModReload:
				string keepAlive = "Keep Alive During Mod Reload";
				ModNet.Log(whoAmI, keepAlive);
				// Logging.ServerConsoleLine doesn't log client info and ModNet.Log doesn't output to console, so manually replicate here.
				var client = Netplay.Clients[whoAmI];
				Console.WriteLine($"[{whoAmI}][{client.Socket?.GetRemoteAddress()?.GetFriendlyName()} ({client.Name})]: {keepAlive}");
				// Does nothing. "Netplay.Clients[whoAmI].TimeOutTimer = 0;" at top of method should keep the connection alive
				return;
			default:
				if (Main.netMode == 2 && Netplay.Clients[whoAmI].State == 0)
					NetMessage.BootPlayer(whoAmI, Lang.mp[2].ToNetworkText());
				break;
			case 15:
			case 25:
			case 26:
			case 44:
			case 67:
			case 83:
			case 93:
				break;
		}
	}

	private static void ReadAccessoryVisibility(BinaryReader reader, bool[] hideVisibleAccessory)
	{
		ushort num = reader.ReadUInt16();
		for (int i = 0; i < hideVisibleAccessory.Length; i++) {
			hideVisibleAccessory[i] = (num & (1 << i)) != 0;
		}
	}

	private static void TrySendingItemArray(int plr, Item[] array, int slotStartIndex)
	{
		for (int i = 0; i < array.Length; i++) {
			NetMessage.TrySendData(5, -1, -1, null, plr, slotStartIndex + i);
		}
	}
}
