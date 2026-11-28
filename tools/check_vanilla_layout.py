#!/usr/bin/env python3
"""零依赖自检：复现 CandidateInjector.cs 的 1.4.5.7/326 候选字节。

沙盒/CI 里没有 dotnet 也能核对「C# 写出来的帧到底长什么样」。
每帧输出 payload 长度、payload hex、整帧 hex，并断言预期长度。

字段顺序来源：terrustia-proto (MIT)，按 1.4.5.7 客户端
MessageBuffer.GetData / NetMessage.SendData 转录；1.4.5.8 = release 326，wire 不变。
"""
import struct

PX, PY = 2105 * 16 + 8.0, 312 * 16 + 8.0   # 与日志里的出生点一致
KNOWN_ITEM = 3507
NO_TARGET = 255
NPC_NET_ID = 1


def f32(v):
    return struct.pack("<f", v)


def i16(v):
    return struct.pack("<h", v)


def u16(v):
    return struct.pack("<H", v)


def u8(v):
    return struct.pack("<B", v)


def i8(v):
    return struct.pack("<b", v)


def var_u32(v):
    out = bytearray()
    while True:
        b = v & 0x7F
        v >>= 7
        if v:
            b |= 0x80
        out.append(b)
        if not v:
            return bytes(out)


def sync_item(flags, trailers=False):
    p = b"".join([
        i16(0), f32(PX), f32(PY), f32(0.0), f32(0.0),
        i16(1), u8(0), u8(flags), i16(KNOWN_ITEM),
    ])
    if trailers:
        p += u8(1) + f32(0.0) + u8(1)      # shimmered(bool) + shimmer_time + grabDelay
    return p


def item_owner(index=0, owner=1):
    return b"".join([
        i16(index), u8(owner), var_u32(0), u8(255), var_u32(0),
        f32(PX), f32(PY),
    ])


def sync_npc(full_health, ai0=0.0, life=0):
    flags1 = 0x01 | 0x40                    # 朝右 + sprite 朝右
    if ai0 != 0.0:
        flags1 |= 0x04                      # ai[0] 存在
    if full_health:
        flags1 |= 0x80
    p = b"".join([
        u8(0), u8(0),                      # index + generation(1.4.5 新增)
        f32(PX), f32(PY), f32(0.0), f32(0.0),
        u16(NO_TARGET), u8(flags1), u8(0),
    ])
    if ai0 != 0.0:
        p += f32(ai0)
    p += i16(NPC_NET_ID)
    if not full_health:
        p += u8(1) + i8(life)
    return p


def frame(msg_id, payload):
    total = len(payload) + 3
    return struct.pack("<H", total) + u8(msg_id) + payload


CASES = [
    ("21 SyncItem 最简",        21, sync_item(0x00),              24),
    ("22 ItemOwner 配套",       22, item_owner(),                  14),
    ("21 SyncItem 全字段",      21, sync_item(0x0C, True),        30),
    ("23 SyncNpc 满血最简",     23, sync_npc(True),               24),
    ("23 SyncNpc 非满血",       23, sync_npc(False, life=10),     26),
    ("23 SyncNpc 带 AI[0]",     23, sync_npc(True, ai0=1.0),      28),
]


def main():
    ok = True
    print(f"spawn px={PX} py={PY}\n")
    for name, mid, payload, expected in CASES:
        whole = frame(mid, payload)
        good = len(payload) == expected
        ok &= good
        print(f"[{'OK' if good else 'FAIL'}] {name}")
        print(f"  payloadLen={len(payload)} (expect {expected})  frameLen={len(whole)}")
        print(f"  payload = {payload.hex(' ')}")
        print(f"  frame   = {whole.hex(' ')}")
        print()
    print("ALL PASS" if ok else "MISMATCH")
    return 0 if ok else 1


if __name__ == "__main__":
    raise SystemExit(main())
