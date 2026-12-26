import sys, struct, hashlib, os

def wstr(s):
    b = s.encode('utf-8')
    # 7-bit encoded length
    out = bytearray()
    n = len(b)
    while True:
        x = n & 0x7f
        n >>= 7
        if n:
            out.append(x | 0x80)
        else:
            out.append(x)
            break
    return bytes(out) + b

def info_bytes(author, version, display, description, dllrefs, modrefs):
    out = bytearray()
    out += wstr("author") + wstr(author)
    out += wstr("version") + wstr(version)
    out += wstr("displayName") + wstr(display)
    out += wstr("description") + wstr(description)
    if dllrefs:
        out += wstr("dllReferences")
        for r in dllrefs: out += wstr(r)
        out += wstr("")
    if modrefs:
        out += wstr("modReferences")
        for r in modrefs: out += wstr(r)
        out += wstr("")
    out += wstr("!hideCode")
    out += wstr("!hideResources")
    out += wstr("")
    return bytes(out)

def pack(outpath, name, version, info, files):
    # files: list of (entry_name, bytes)
    data = bytearray()
    data += wstr(name) + wstr(version)
    data += struct.pack('<i', len(files))
    for fn, b in files:
        data += wstr(fn) + struct.pack('<ii', len(b), len(b))
    for fn, b in files:
        data += b
    hash_ = hashlib.sha1(data).digest()
    header = b"TMOD" + wstr("9999.0.0.0") + hash_ + b"\0"*256 + struct.pack('<i', len(data))
    with open(outpath, 'wb') as f:
        f.write(header + data)
    print("wrote", outpath, len(header+data), "bytes; data", len(data))

if __name__ == "__main__":
    name = sys.argv[1]
    out = sys.argv[2]
    dll = sys.argv[3]
    facade = sys.argv[4]
    author = sys.argv[5] if len(sys.argv)>5 else "DSH"
    version = sys.argv[6] if len(sys.argv)>6 else "1.0"
    display = sys.argv[7] if len(sys.argv)>7 else name
    desc = sys.argv[8] if len(sys.argv)>8 else ""
    info = info_bytes(author, version, display, desc, ["BunnyLoader"], [])
    files = [("Info", info), (name + ".dll", open(dll,'rb').read()), ("lib/BunnyLoader.dll", open(facade,'rb').read())]
    pack(out, name, version, info, files)
