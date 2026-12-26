import sys, struct, hashlib, os
from pack_tmod import wstr, pack

name = "CalamityMod"
version = "2.2.4"
root = "/root/work/calamity_full/content"
facade = "/root/work/facade/bin/Release/net10.0/BunnyLoader.dll"
outpath = sys.argv[1] if len(sys.argv) > 1 else "/root/work/CalamityMod.tmod"
include_assets = "--no-assets" not in sys.argv
dlls = sorted(f for f in os.listdir(root) if f.endswith(".dll"))
companions = [d[:-4] for d in dlls if d != "CalamityMod.dll"]
dllrefs = ["BunnyLoader"] + companions
author = "The Calamity Dev Team"
display = "Calamity Mod"
desc = "Ning launcher .bl port loaded by BunnyLoader facade"

info = bytearray()
info += wstr("author") + wstr(author)
info += wstr("version") + wstr(version)
info += wstr("displayName") + wstr(display)
info += wstr("description") + wstr(desc)
info += wstr("dllReferences")
for r in dllrefs: info += wstr(r)
info += wstr("")
info += wstr("!hideCode") + wstr("!hideResources") + wstr("")
files = [("Info", bytes(info)),
         (name + ".dll", open(os.path.join(root, "CalamityMod.dll"), "rb").read()),
         ("lib/BunnyLoader.dll", open(facade, "rb").read())]
for d in dlls:
    if d == "CalamityMod.dll": continue
    files.append(("lib/" + d, open(os.path.join(root, d), "rb").read()))
if include_assets:
    skipped_ogg = 0
    n = 0
    for dirpath, dirnames, filenames in os.walk(root):
        dirnames.sort(); filenames.sort()
        for fn in filenames:
            if fn.endswith(".dll"): continue
            full = os.path.join(dirpath, fn)
            rel = os.path.relpath(full, root).replace(os.sep, "/")
            if fn.endswith(".ogg"):
                skipped_ogg += 1
                continue
            files.append((rel, open(full, "rb").read()))
            n += 1
    print("assets added", n, "skipped ogg", skipped_ogg)
pack(outpath, name, version, bytes(info), files)
