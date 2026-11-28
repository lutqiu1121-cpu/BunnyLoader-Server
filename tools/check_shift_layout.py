#!/usr/bin/env python3
"""R7 头宽 A/B 离线自检：零依赖，不需要 dotnet。"""
import struct, sys

PX, PY = 2105*16+8.0, 312*16+8.0
f  = lambda v: struct.pack('<f', float(v))
i16= lambda v: struct.pack('<h', v)
frame = lambda mid,p: struct.pack('<H', len(p)+3) + bytes([mid]) + p

item = i16(0)+f(PX)+f(PY)+f(0)+f(0)+i16(1)+bytes([0,0])+i16(3507)
npc  = bytes([0,0])+f(PX)+f(PY)+f(0)+f(0)+struct.pack('<H',255)+bytes([0xC1,0])+i16(1)
P1 = lambda p: bytes([0])+p
M1 = lambda p: p[1:]

def payload(fr): return fr[3:]

cases = [
    ('vanilla 21 基准', frame(21,item), item, 27),
    ('vanilla 23 基准', frame(23,npc),  npc,  27),
    ('shiftP1 21',     frame(21,P1(item)), P1(item), 28),
    ('shiftP1 23',     frame(23,P1(npc)),  P1(npc),  28),
    ('shiftM1 21',     frame(21,M1(item)), M1(item), 26),
    ('shiftM1 23',     frame(23,M1(npc)),  M1(npc),  26),
]

ok = True
def chk(cond, msg):
    global ok
    print(('  OK  ' if cond else ' FAIL ') + msg)
    if not cond: ok = False

print('--- 帧封装 ---')
for name, fr, pl, tot in cases:
    chk(len(fr)==tot, f'{name}: 总长 {len(fr)} == {tot}')
    chk(struct.unpack('<H',fr[:2])[0]==tot, f'{name}: u16 长度头正确')
    chk(fr[2]==(21 if '21' in name else 23), f'{name}: 消息号正确')
    chk(payload(fr)==pl, f'{name}: payload 与预期一致')

print('--- 单变量：除头部外字节一字不动 ---')
for base, label in [(item,'21'),(npc,'23')]:
    chk(P1(base)[1:]==base, f'{label} shiftP1: 插入 0x00 后其余字节不变')
    chk(M1(base)==base[1:], f'{label} shiftM1: 删首字节后其余字节不变')
    chk(P1(base)[0]==0x00,  f'{label} shiftP1: 插入的确是 0x00')
    chk(len(P1(base))==len(base)+1 and len(M1(base))==len(base)-1,
        f'{label}: 长度恰好 ±1')

print('--- 基准与真机日志对齐 ---')
chk(payload(frame(23,npc)).hex(' ').startswith('00 00 00 98 03 47 00 40 9c 45'),
    '23 基准头部与 c2 日志 idx3 一致')
chk(payload(frame(21,item)).hex(' ').startswith('00 00 00 98 03 47 00 40 9c 45'),
    '21 基准头部与 c2 日志 idx1 一致')

print()
print('ALL PASS' if ok else 'SOME FAILED')
sys.exit(0 if ok else 1)
