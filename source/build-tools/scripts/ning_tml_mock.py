#!/usr/bin/env python3
import socket, struct, json, sys, time
HOST='127.0.0.1'; PORT=int(sys.argv[1]) if len(sys.argv)>1 else 7790
mode=sys.argv[2] if len(sys.argv)>2 else 'good'
def w7(n):
    b=bytearray()
    while True:
        x=n&0x7f; n>>=7
        if n: b.append(x|0x80)
        else: b.append(x); break
    return bytes(b)
def wstr(s):
    d=s.encode('utf-8') if isinstance(s,str) else s
    return w7(len(d))+d
def packet(mid,payload=b''):
    body=bytes([mid])+payload
    return struct.pack('<H',len(body)+2)+body
def recv_exact(s,n):
    b=b''
    while len(b)<n:
        x=s.recv(n-len(b))
        if not x: raise EOFError('closed')
        b+=x
    return b
def recv_packet(s):
    h=recv_exact(s,2); ln=struct.unpack('<H',h)[0]
    return recv_exact(s,ln-2)
s=socket.create_connection((HOST,PORT),timeout=15)
s.settimeout(15)
p=recv_packet(s)
print('proof:', p[:3].decode(errors='replace'), len(p), p[3:24].decode(errors='replace'), struct.unpack('<I',p[24:28])[0], struct.unpack('<Q',p[28:36])[0])
assert p[:3]==b'RGN' and p[3:24]==b'NingLauncher/2/server'
p=recv_packet(s)
print('after proof id=',p[0],'len=',len(p))
assert p[0]==163
proof=b'RGN'+b'NingLauncher/2/client'+struct.pack('<I',431)+struct.pack('<Q',301763)
s.sendall(struct.pack('<H',len(proof)+2)+proof)
s.sendall(packet(1,wstr('Terraria329')))
p=recv_packet(s); print('after hello id=',p[0],'payload=',p[1:].hex())
if p[0]!=3:
    print('HANDSHAKE FAILED'); sys.exit(1)
mods=[{'uid':'ae638aa6-fef0-5958-9587-5ac35faa698c','id':'CalamityMod','name':'灾厄（非官方移植）','version':'2.2.4-r.29' if mode=='good' else '2.2.4-r.28'}]
hello='bunnyloader-sync:'+json.dumps({'mods':mods,'textures':0,'code':''},ensure_ascii=False)
s.sendall(packet(68,wstr(hello)))
if mode=='good':
    s.sendall(packet(6))
    t0=time.time(); seen=[]
    while time.time()-t0<15:
        try:
            p=recv_packet(s)
        except socket.timeout:
            break
        seen.append((p[0],len(p)))
        if p[0]==7:
            print('world info received after bunny hello and request 6 -> JOIN GATE PASSED')
            print('frames:',seen)
            sys.exit(0)
        if p[0]==2:
            print('kicked after hello:',p[1:].hex(), 'frames:',seen); sys.exit(1)
    print('no world info; frames:',seen); sys.exit(1)
else:
    t0=time.time(); seen=[]
    while time.time()-t0<5:
        try: p=recv_packet(s)
        except socket.timeout: break
        seen.append((p[0],len(p),p[1:80].hex()))
        if p[0]==2:
            print('bad-mods client kicked (expected), frames:',seen); sys.exit(0)
    print('no kick seen:',seen); sys.exit(1)
