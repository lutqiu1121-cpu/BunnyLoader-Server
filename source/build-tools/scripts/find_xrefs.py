import sys, subprocess, re
from capstone import Cs, CS_ARCH_ARM64, CS_MODE_ARM, CS_OP_IMM, CS_OP_REG
from capstone.arm64 import ARM64_OP_IMM, ARM64_OP_REG

path=sys.argv[1]; targets=set(int(x,16) for x in sys.argv[2:])
# get .text via readelf sections
out=subprocess.check_output(['readelf','-SW',path],text=True)
sec=None
for line in out.splitlines():
    m=re.match(r'\s*\[\s*\d+\]\s+(\.text)\s+\S+\s+([0-9a-f]+)\s+([0-9a-f]+)\s+([0-9a-f]+)', line)
    if m: sec=(int(m.group(2),16),int(m.group(3),16),int(m.group(4),16)); break
vaddr,off,size=sec
print('text',hex(vaddr),hex(off),hex(size))
data=open(path,'rb').read()[off:off+size]
md=Cs(CS_ARCH_ARM64,CS_MODE_ARM); md.detail=True
adrp={}  # reg -> page
hits=[]
insns=list(md.disasm(data,vaddr))
for i,ins in enumerate(insns):
    op=ins.op_str
    if ins.mnemonic=='adrp':
        try:
            reg=ins.operands[0].reg; imm=ins.operands[1].imm
            adrp[reg]=imm
        except: pass
    elif ins.mnemonic in ('add','ldr') and len(ins.operands)>=2:
        try:
            base=ins.operands[1]
            if base.type==ARM64_OP_REG and base.reg in adrp:
                if len(ins.operands)>=3 and ins.operands[2].type==ARM64_OP_IMM:
                    addr=adrp[base.reg]+ins.operands[2].imm
                    if addr in targets:
                        hits.append((ins.address,ins.mnemonic,ins.op_str,addr))
                elif ins.mnemonic=='ldr':
                    # ldr [xN, #imm]
                    pass
        except Exception as e: pass
for h in hits:
    print('HIT %x: %s %s -> %x'%h)
