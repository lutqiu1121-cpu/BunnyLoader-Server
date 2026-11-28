using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Text;

using BunnyLoader.Server.Protocol;

namespace BunnyLoader.Server.Experiment;

/// <summary>
/// R6 候选注入 v3：按 1.4.5.7 / 协议 326 的字段顺序构造，不再扫长度。
///
/// 字段顺序转录自 terrustia-proto（MIT，按 1.4.5.7 客户端 MessageBuffer.GetData
/// / NetMessage.SendData 转录；1.4.5.8 只把 release 从 325 提到 326，wire 不变）。
/// 未复制 TShock / OTAPI / Terraria 任何源码。
///
/// 帧封装维持 [u16 小端总长][u8 id][payload]，由 Codec.Frame 负责。
///
/// 与 v2 的关键差别：
///   - 21 SyncItem 的真实顺序是 i16 index / vec2 pos / vec2 vel /
///     i16 stack / u8 prefix / u8 flags / i16 itemId，flags 的 bit2/bit3
///     分别门控 shimmer(bool+f32) 与 grabDelay(u8) 两个可选尾巴。
///   - 23 SyncNpc 在 1.4.5 多了 u8 generation，且用两个 flag 字节位压缩
///     AI 槽 / 满血 / 血量字节数；不再是「index + 一串裸字段」。
///   - 22 ItemOwner 在 1.4.5 是 14 字节（含两个 7-bit varint），不是旧资料的 3 字节。
///     服务端广播 21 之后要补 22 把物品保留给玩家，客户端才会走拾取流程。
///   - 24 / 44 在 1.4.5 已废弃，本轮完全不发。
///
/// 判据在 Session 侧改了：21/23 是单向 s2c，客户端认了也未必回同 id，
/// 所以不再只等「回同 id」，而是记录窗口内全量入帧变化。
///
/// 这些仍是探针，不是 serializer：真机验证通过前绝不并入正式路径。
/// 本文件只造帧，不碰 socket、不碰状态机；发送一律走 Session.SendAsync。
/// </summary>
public static class CandidateInjector
{
    public const string LayoutVanilla = "vanilla";
    public const string LayoutLegacy = "legacy";

    /// <summary>R7 头宽 A/B：payload 头部插 1 个 0x00（头 3B）。其余字节一字不动。</summary>
    public const string LayoutShiftP1 = "shiftP1";

    /// <summary>R7 头宽 A/B：payload 头部删 1 个字节（头 1B）。其余字节一字不动。</summary>
    public const string LayoutShiftM1 = "shiftM1";

    /// <summary>1.4.5 里 target 的「无目标」值。</summary>
    private const ushort NoTarget = 255;

    /// <summary>SSC 档案里已存在的物品，客户端一定认识，避免用未定义 netID。</summary>
    private const short KnownItemNetId = 3507;

    /// <summary>常见非可捕捉敌怪（Green Slime）。可捕捉类型要额外追加 1 字节 release_owner。</summary>
    private const short NpcNetId = 1;

    /// <summary>
    /// 返回 (Index, Id, Note, Frame, FollowUp)。
    /// FollowUp 是需要紧跟主帧发出的配套帧（例如 21 之后补 22）。
    /// </summary>
    public static List<(int Index, byte Id, string Note, byte[] Frame, byte[]? FollowUp)> Build(
        int spawnTileX, int spawnTileY, string layout = LayoutVanilla)
        => layout switch
        {
            LayoutLegacy => BuildLegacy(spawnTileX, spawnTileY),
            LayoutShiftP1 => BuildShifted(spawnTileX, spawnTileY, +1),
            LayoutShiftM1 => BuildShifted(spawnTileX, spawnTileY, -1),
            _ => BuildVanilla(spawnTileX, spawnTileY),
        };

    /// <summary>
    /// R7 头宽 A/B：只取 vanilla 的 21 最简帧与 23 满血最简帧，对 payload 头部
    /// 插/删恰好 1 个字节，其余字节（含坐标 f32、flags、netId）完全不动。
    /// 每轮只发 2 帧，屏幕上最多一只怪 + 一个掉落物，单变量可读。
    /// </summary>
    private static List<(int, byte, string, byte[], byte[]?)> BuildShifted(
        float spawnTileX, float spawnTileY, int delta)
    {
        float px = spawnTileX * 16f + 8f;
        float py = spawnTileY * 16f + 8f;

        byte[] item = SyncItem(px, py, flags: 0, withTrailers: false);
        byte[] npc = SyncNpc(px, py, fullHealth: true, ai0: 0f, life: 0);

        string tag = delta > 0 ? "头宽3B(+1)" : "头宽1B(-1)";
        var list = new List<(int, byte, string, byte[], byte[]?)>();
        list.Add((1, MessageId.ItemDrop,
            $"R7 21 SyncItem {tag}：仅 payload 头部位移，其余字节不动",
            Codec.Frame(MessageId.ItemDrop, ShiftPayload(item, delta)),
            null));
        list.Add((2, MessageId.NpcUpdate,
            $"R7 23 SyncNpc {tag}：仅 payload 头部位移，其余字节不动",
            Codec.Frame(MessageId.NpcUpdate, ShiftPayload(npc, delta)),
            null));
        return list;
    }

    /// <summary>
    /// delta = +1 → 头部插 0x00；delta = -1 → 删掉第 1 个字节。
    /// 只动这一个字节，不重排任何字段、不改任何值。
    /// </summary>
    private static byte[] ShiftPayload(byte[] payload, int delta)
    {
        if (delta == +1)
        {
            var b = new byte[payload.Length + 1];
            b[0] = 0x00;
            Buffer.BlockCopy(payload, 0, b, 1, payload.Length);
            return b;
        }
        if (delta == -1)
        {
            var b = new byte[payload.Length - 1];
            Buffer.BlockCopy(payload, 1, b, 0, b.Length);
            return b;
        }
        return payload;
    }

    private static List<(int, byte, string, byte[], byte[]?)> BuildVanilla(float spawnTileX, float spawnTileY)
    {
        float px = spawnTileX * 16f + 8f;
        float py = spawnTileY * 16f + 8f;

        var list = new List<(int, byte, string, byte[], byte[]?)>();

        // idx 1：掉落物完整对。21 广播 + 22 保留，客户端才会执行本地拾取。
        list.Add((1, MessageId.ItemDrop,
            "21 SyncItem 原版最简(24B) + 22 ItemOwner 原版(14B)",
            Codec.Frame(MessageId.ItemDrop, SyncItem(px, py, flags: 0, withTrailers: false)),
            Codec.Frame(22, ItemOwner(0, owner: 1, px, py))));

        // idx 2：21 的两个可选尾巴，验证 flags bit2/bit3 的解析。
        list.Add((2, MessageId.ItemDrop,
            "21 SyncItem 全字段(30B)：flags=0x0C + shimmer + grabDelay",
            Codec.Frame(MessageId.ItemDrop, SyncItem(px, py, flags: 0x0C, withTrailers: true)),
            null));

        // idx 3：NPC 最简。满血(bit7)、无 AI、非可捕捉 → 不写 life / AI / release_owner。
        list.Add((3, MessageId.NpcUpdate,
            "23 SyncNpc 原版最简(24B)：u8 index + u8 generation + flag 位压缩",
            Codec.Frame(MessageId.NpcUpdate, SyncNpc(px, py, fullHealth: true, ai0: 0f, life: 0)),
            null));

        // idx 4：非满血 → net_id 后追加 u8 字节数 + 1 字节血量。
        list.Add((4, MessageId.NpcUpdate,
            "23 SyncNpc 非满血(26B)：flags1 去掉 bit7，补 life 段",
            Codec.Frame(MessageId.NpcUpdate, SyncNpc(px, py, fullHealth: false, ai0: 0f, life: 10)),
            null));

        // idx 5：bit2 置位 → 紧接写 1 个 ai[0] 浮点，其余 AI 槽不写。
        list.Add((5, MessageId.NpcUpdate,
            "23 SyncNpc 带 AI[0](28B)：验证位压缩 AI 槽",
            Codec.Frame(MessageId.NpcUpdate, SyncNpc(px, py, fullHealth: true, ai0: 1f, life: 0)),
            null));

        return list;
    }

    // ---- 原版 21：SyncItem ----
    // i16 index, f32 posX, f32 posY, f32 velX, f32 velY,
    // i16 stack, u8 prefix, u8 flags, i16 itemId,
    // [flags&0x04] bool shimmered + f32 shimmer_time,
    // [flags&0x08] u8 enemy_grab_delay
    private static byte[] SyncItem(float px, float py, byte flags, bool withTrailers)
        => Payload(w =>
        {
            w.Write((short)0);              // item entity index
            w.Write(px); w.Write(py);       // position
            w.Write(0f); w.Write(0f);       // velocity
            w.Write((short)1);              // stack
            w.Write((byte)0);               // prefix
            w.Write(flags);
            w.Write(KnownItemNetId);        // item net id

            if (withTrailers)
            {
                w.Write(true);              // shimmered
                w.Write(0f);                // shimmer_time
                w.Write((byte)1);           // enemy_grab_delay
            }
        });

    // ---- 原版 22：ItemOwner ----
    // i16 index, u8 owner, var_u32 keep_reservation_ticks,
    // u8 grab_delay_player, var_u32 grab_delay_ticks, vec2 position
    private static byte[] ItemOwner(short index, byte owner, float px, float py)
        => Payload(w =>
        {
            w.Write(index);
            w.Write(owner);
            Write7Bit(w, 0);                // keep_reservation_ticks
            w.Write((byte)255);             // NO_OWNER
            Write7Bit(w, 0);                // grab_delay_ticks
            w.Write(px); w.Write(py);
        });

    // ---- 原版 23：SyncNpc ----
    // u8 index, u8 generation, vec2 pos, vec2 vel, u16 target,
    // u8 flags1, u8 flags2, [f32 ai[n] 只写非零且 bit 置位的槽],
    // i16 net_id, [!fullHealth] u8 byteCount + life, [catchable] u8 release_owner
    private static byte[] SyncNpc(float px, float py, bool fullHealth, float ai0, int life)
        => Payload(w =>
        {
            w.Write((byte)0);               // npc slot index
            w.Write((byte)0);               // generation (1.4.5 新增)
            w.Write(px); w.Write(py);       // anchored position（type 1 的 anchor 为 0）
            w.Write(0f); w.Write(0f);       // velocity
            w.Write(NoTarget);              // target = 255

            byte flags1 = 0x01 | 0x40;     // 朝右 + sprite 朝右
            if (ai0 != 0f) flags1 |= 0x04; // ai[0] 存在
            if (fullHealth) flags1 |= 0x80;
            w.Write(flags1);
            w.Write((byte)0);               // flags2：无 playerCountScale / strengthMultiplier

            if (ai0 != 0f) w.Write(ai0);   // 只写被置位的 AI 槽

            w.Write(NpcNetId);              // net id（非可捕捉类型，不追加 release_owner）

            if (!fullHealth)
            {
                w.Write((byte)1);           // life 占 1 字节
                w.Write((sbyte)life);
            }
        });

    private static byte[] Payload(Action<BinaryWriter> write)
    {
        using var ms = new MemoryStream();
        using (var bw = new BinaryWriter(ms, Encoding.UTF8, leaveOpen: true))
        {
            write(bw);
            bw.Flush();
        }
        return ms.ToArray();
    }

    /// <summary>BinaryReader.Read7BitEncodedInt / BinaryWriter 的 var_u32，零值即单字节 0。</summary>
    private static void Write7Bit(BinaryWriter w, uint value)
    {
        uint v = value;
        do
        {
            byte b = (byte)(v & 0x7F);
            v >>= 7;
            if (v > 0) b |= 0x80;
            w.Write(b);
        }
        while (v > 0);
    }

    // ===================================================================
    // v2 的 8 个长度扫描候选，保留作回退（experiment.layout=legacy）。
    // 注意：ItemDrop24 的排布其实已撞对 21 的顺序，其余都是占位。
    // ===================================================================
    private static List<(int, byte, string, byte[], byte[]?)> BuildLegacy(float spawnTileX, float spawnTileY)
    {
        float px = spawnTileX * 16f + 8f;
        float py = spawnTileY * 16f + 8f;
        var list = new List<(int, byte, string, byte[], byte[]?)>();

        list.Add((1, MessageId.ItemDrop, "v1 白皮书 22B 推导（对照）",
            Codec.Frame(MessageId.ItemDrop, ItemDrop22(px, py)), null));
        list.Add((2, MessageId.ItemDrop, "v1 原版 24B 形态（对照）",
            Codec.Frame(MessageId.ItemDrop, ItemDrop24(px, py)), null));
        list.Add((3, MessageId.NpcUpdate, "v1 20B 占位（对照）",
            Codec.Frame(MessageId.NpcUpdate, NpcUpdate20(px, py)), null));
        list.Add((4, MessageId.ItemDrop, "25B：24B + u8 owner",
            Codec.Frame(MessageId.ItemDrop, ItemDrop25(px, py)), null));
        list.Add((5, MessageId.ItemDrop, "26B：itemId 为 i32",
            Codec.Frame(MessageId.ItemDrop, ItemDrop26(px, py)), null));
        list.Add((6, MessageId.ItemDrop, "28B：i32 itemIndex + 尾部 i16",
            Codec.Frame(MessageId.ItemDrop, ItemDrop28(px, py)), null));
        list.Add((7, MessageId.NpcUpdate, "28B：补 target/type/life/maxLife/flags/dir",
            Codec.Frame(MessageId.NpcUpdate, NpcUpdate28(px, py)), null));
        list.Add((8, MessageId.NpcUpdate, "36B：28B + f32×2（AI 占位）",
            Codec.Frame(MessageId.NpcUpdate, NpcUpdate36(px, py)), null));

        return list;
    }

    private static byte[] ItemDrop22(float px, float py)
    {
        var a = new byte[22];
        I16(a, 0, 0); PutF32(a, 2, px); PutF32(a, 6, py);
        PutF32(a, 10, 0f); PutF32(a, 14, 0f);
        I16(a, 18, 1); a[20] = 0; a[21] = 1;
        return a;
    }

    private static byte[] ItemDrop24(float px, float py)
    {
        var b = new byte[24];
        I16(b, 0, 0); PutF32(b, 2, px); PutF32(b, 6, py);
        PutF32(b, 10, 0f); PutF32(b, 14, 0f);
        I16(b, 18, 1); b[20] = 0; b[21] = 0;
        I16(b, 22, 1);
        return b;
    }

    private static byte[] ItemDrop25(float px, float py)
    {
        var c = new byte[25];
        Buffer.BlockCopy(ItemDrop24(px, py), 0, c, 0, 24);
        c[24] = 0;
        return c;
    }

    private static byte[] ItemDrop26(float px, float py)
    {
        var d = new byte[26];
        I16(d, 0, 0); PutF32(d, 2, px); PutF32(d, 6, py);
        PutF32(d, 10, 0f); PutF32(d, 14, 0f);
        I16(d, 18, 1); d[20] = 0; d[21] = 0;
        BinaryPrimitives.WriteInt32LittleEndian(d.AsSpan(22, 4), 1);
        return d;
    }

    private static byte[] ItemDrop28(float px, float py)
    {
        var e = new byte[28];
        BinaryPrimitives.WriteInt32LittleEndian(e.AsSpan(0, 4), 0);
        PutF32(e, 4, px); PutF32(e, 8, py); PutF32(e, 12, 0f); PutF32(e, 16, 0f);
        I16(e, 20, 1); e[22] = 0; e[23] = 0;
        I16(e, 24, 1); I16(e, 26, 0);
        return e;
    }

    private static byte[] NpcUpdate20(float px, float py)
    {
        var a = new byte[20];
        I16(a, 0, 0); PutF32(a, 2, px); PutF32(a, 6, py);
        PutF32(a, 10, 0f); PutF32(a, 14, 0f);
        I16(a, 18, 1);
        return a;
    }

    private static byte[] NpcUpdate28(float px, float py)
    {
        var b = new byte[28];
        I16(b, 0, 0); PutF32(b, 2, px); PutF32(b, 6, py);
        PutF32(b, 10, 0f); PutF32(b, 14, 0f);
        I16(b, 18, 0); I16(b, 20, 1); I16(b, 22, 100); I16(b, 24, 100);
        b[26] = 0; b[27] = 1;
        return b;
    }

    private static byte[] NpcUpdate36(float px, float py)
    {
        var c = new byte[36];
        Buffer.BlockCopy(NpcUpdate28(px, py), 0, c, 0, 28);
        PutF32(c, 28, 0f); PutF32(c, 32, 0f);
        return c;
    }

    private static void I16(byte[] dst, int offset, short value)
        => BinaryPrimitives.WriteInt16LittleEndian(dst.AsSpan(offset, 2), value);

    private static void PutF32(byte[] dst, int offset, float value)
        => BinaryPrimitives.WriteSingleLittleEndian(dst.AsSpan(offset, 4), value);
}
