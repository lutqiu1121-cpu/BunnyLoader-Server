#!/usr/bin/env python3
import socket, struct, json, sys, time
PORT=int(sys.argv[1]) if len(sys.argv)>1 else 7811
mode=sys.argv[2] if len(sys.argv)>2 else 'nomod'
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
def connect():
    s=socket.create_connection(('127.0.0.1',PORT),timeout=15); s.settimeout(15); return s
def read_proof_and_info(s):
    p=recv_packet(s); assert p[:3]==b'RGN' and p[3:24]==b'NingLauncher/2/server', p[:30]
    q=recv_packet(s); assert q[0]==163, q[0]
def send_proof(s):
    data=b'RGN'+b'NingLauncher/2/client'+struct.pack('<I',431)+struct.pack('<Q',301763)
    s.sendall(struct.pack('<H',len(data)+2)+data)
def send_hello(s, version='Terraria329'):
    s.sendall(packet(1,wstr(version)))
def send_bunny(s, mods):
    text='bunnyloader-sync:'+json.dumps({'mods':mods,'textures':0,'code':''},ensure_ascii=False)
    s.sendall(packet(68,wstr(text)))
def read_until(s, ids, timeout=10):
    t0=time.time(); seen=[]
    while time.time()-t0<timeout:
        try: p=recv_packet(s)
        except socket.timeout: break
        seen.append((p[0],len(p)))
        if p[0] in ids: return p, seen
    return None, seen

s=connect(); read_proof_and_info(s)
mods=[]
if mode=='withmod':
    mods=[{'uid':'11111111-2222-3333-4444-555555555555','id':'SomeBlMod','name':'某模组','version':'1.0.0'}]
elif mode=='nomod':
    mods=[]
elif mode=='noproof':
    mods=[]
else:
    raise SystemExit('mode must be nomod/withmod/noproof')
if mode!='noproof':
    send_proof(s)
send_hello(s)
p,seen=read_until(s,{3,2})
if not p or p[0]!=3:
    print('RESULT',mode,'NO_SERVERINFO',seen,p[0] if p else None); sys.exit(2)
send_bunny(s, mods)
if mode=='withmod':
    # 服务端应发送 sync-plan（NetModule 82）并踢出
    p2,seen2=read_until(s,{2,7})
    print('RESULT withmod', 'KICKED' if p2 and p2[0]==2 else ('GOT_WORLD' if p2 and p2[0]==7 else 'NO_KICK'), seen2)
else:
    s.sendall(packet(6))
    p2,seen2=read_until(s,{7,2})
    if mode=='nomod':
        print('RESULT nomod', 'JOIN_GATE_PASSED' if p2 and p2[0]==7 else 'NOT_JOINED', seen2)
    else:
        print('RESULT noproof', 'KICKED' if p2 and p2[0]==2 else ('GOT_WORLD' if p2 and p2[0]==7 else 'NO_WORLD'), seen2)
