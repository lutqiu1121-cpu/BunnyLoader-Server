#!/usr/bin/env python3
import socket, struct, json, sys, time
PORT=int(sys.argv[1]) if len(sys.argv)>1 else 7793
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
def proof_payload(token, game, role=b'NingLauncher/2/client'):
    return b'RGN'+role+struct.pack('<I',token)+struct.pack('<Q',game)
def connect():
    s=socket.create_connection(('127.0.0.1',PORT),timeout=15); s.settimeout(15); return s
def read_proof_and_info(s):
    p=recv_packet(s)
    assert p[:3]==b'RGN' and p[3:24]==b'NingLauncher/2/server', p[:30]
    q=recv_packet(s)
    assert q[0]==163, q[0]
def do_proof(s, data): s.sendall(struct.pack('<H',len(data)+2)+data)
def do_hello(s, version='Terraria329'): s.sendall(packet(1,wstr(version)))
def do_68(s, text): s.sendall(packet(68,wstr(text)))
def read_until(s, ids, timeout=8):
    t0=time.time(); seen=[]
    while time.time()-t0<timeout:
        try: p=recv_packet(s)
        except socket.timeout: break
        seen.append((p[0],len(p)))
        if p[0] in ids: return p, seen
    return None, seen
def kick_payload(p):
    return p[1:].hex() if p else None
s=connect(); read_proof_and_info(s)
if mode=='good':
    do_proof(s, proof_payload(431,301763)); do_hello(s)
    p,seen=read_until(s,{3,2}); assert p and p[0]==3, (p and p[0], seen)
    mods=[{'uid':'ae638aa6-fef0-5958-9587-5ac35faa698c','id':'CalamityMod','name':'灾厄（非官方移植）','version':'2.2.4-r.29'}]
    do_68(s, 'bunnyloader-sync:'+json.dumps({'mods':mods,'textures':0,'code':''},ensure_ascii=False))
    s.sendall(packet(6)); p,seen=read_until(s,{7,2})
    print('RESULT good', 'JOIN_GATE_PASSED' if p and p[0]==7 else 'NO_WORLD_INFO', seen)
elif mode=='badmod':
    do_proof(s, proof_payload(431,301763)); do_hello(s)
    p,seen=read_until(s,{3,2}); assert p and p[0]==3
    mods=[{'uid':'ae638aa6-fef0-5958-9587-5ac35faa698c','id':'CalamityMod','name':'灾厄（非官方移植）','version':'2.2.4-r.28'}]
    do_68(s, 'bunnyloader-sync:'+json.dumps({'mods':mods,'textures':0,'code':''},ensure_ascii=False))
    p,seen=read_until(s,{2,7})
    print('RESULT badmod', 'KICKED' if p and p[0]==2 else 'NO_KICK', seen, kick_payload(p))
elif mode=='badtoken':
    do_proof(s, proof_payload(430,301763)); do_hello(s)
    p,seen=read_until(s,{3,2}); 
    if not p: print('RESULT badtoken IMMEDIATE_OR_NO_RESPONSE', seen); sys.exit(0)
    # server shouldn't send serverinfo to a bad proof? It currently might, but send hello/proof state and msg6
    s.sendall(packet(6)); p2,seen2=read_until(s,{7,2})
    print('RESULT badtoken', 'KICKED' if p2 and p2[0]==2 else ('GOT_WORLD' if p2 and p2[0]==7 else 'NO_WORLD'), seen, seen2)
elif mode=='badrole':
    do_proof(s, proof_payload(431,301763, b'NingLauncher/2/server')); do_hello(s)
    p,seen=read_until(s,{3,2});
    if not p: print('RESULT badrole IMMEDIATE_OR_NO_RESPONSE', seen); sys.exit(0)
    s.sendall(packet(6)); p2,seen2=read_until(s,{7,2})
    print('RESULT badrole', 'KICKED' if p2 and p2[0]==2 else ('GOT_WORLD' if p2 and p2[0]==7 else 'NO_WORLD'), seen, seen2)
elif mode=='wrongversion':
    do_proof(s, proof_payload(431,301763)); do_hello(s, 'Terraria328')
    p,seen=read_until(s,{2,3,7}); print('RESULT wrongversion', seen, kick_payload(p))
elif mode=='nobunny':
    do_proof(s, proof_payload(431,301763)); do_hello(s)
    p,seen=read_until(s,{3,2});
    if not p: print('RESULT nobunny IMMEDIATE_OR_NO_RESPONSE', seen); sys.exit(0)
    do_68(s, '0123456789abcdef0123456789abcdef'); s.sendall(packet(6)); p2,seen2=read_until(s,{7,2})
    print('RESULT nobunny', 'KICKED' if p2 and p2[0]==2 else ('GOT_WORLD' if p2 and p2[0]==7 else 'NO_WORLD'), seen, seen2)
elif mode=='noproof':
    do_hello(s); p,seen=read_until(s,{3,2});
    if p and p[0]==3:
        mods=[{'uid':'ae638aa6-fef0-5958-9587-5ac35faa698c','id':'CalamityMod','name':'灾厄（非官方移植）','version':'2.2.4-r.29'}]
        do_68(s, 'bunnyloader-sync:'+json.dumps({'mods':mods,'textures':0,'code':''},ensure_ascii=False)); s.sendall(packet(6)); p2,seen2=read_until(s,{7,2})
        print('RESULT noproof', 'KICKED' if p2 and p2[0]==2 else ('GOT_WORLD' if p2 and p2[0]==7 else 'NO_WORLD'), seen, seen2)
    else:
        print('RESULT noproof', seen)
else:
    raise SystemExit('unknown mode')
