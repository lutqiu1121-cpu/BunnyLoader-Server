import re
p='facade_out/BunnyLoader_Compatibility_Items.g.cs'
s=open(p).read()
start=s.index('public sealed unsafe class Item {')
end=s.index('\n}\npublic unsafe class PrefixRules')
head, cls, tail = s[:start], s[start:end], s[end:]

# insert field and ctor
cls = cls.replace('public sealed unsafe class Item {\n', 'public sealed unsafe class Item {\n\tprivate readonly tml::Terraria.Item __v;\n\tpublic Item(tml::Terraria.Item v) { __v = v; }\n', 1)
cls = cls.replace('\tpublic Item() { }', '\tpublic Item() { __v = new tml::Terraria.Item(); }', 1)
cls = re.sub(r'\tpublic Item\(global::System\.Int32 setDefaultsToType, global::System\.Int32 stack, global::System\.Int32 prefix\) \{ \}', '\tpublic Item(global::System.Int32 setDefaultsToType, global::System.Int32 stack, global::System.Int32 prefix) { __v = new tml::Terraria.Item(setDefaultsToType, stack, prefix); }', cls, 1)

def body_replace(cls, sig_start, newbody):
    # replace a single-line method body: match line containing sig_start up to closing } at line end
    lines=cls.split('\n')
    out=[]; done=False
    for ln in lines:
        if not done and sig_start in ln:
            # split at first " {"
            idx=ln.find(' {')
            if idx!=-1:
                prefix=ln[:idx]
                suffix=''
                # preserve trailing where clause if any after ? unlikely
                ln=prefix+' { '+newbody+' }'
                done=True
        out.append(ln)
    if not done: print('NOT FOUND', sig_start)
    return '\n'.join(out)

# conversion methods
cls=body_replace(cls,'public static global::BunnyLoader.Compatibility.Items.Item FromNative','return new Item(@value.__Tml);')
cls=body_replace(cls,'public static global::Terraria.Item ToNative','return new global::Terraria.Item(__v);')
cls=body_replace(cls,'public static global::BunnyLoader.Compatibility.Items.Item op_Implicit(global::Terraria.Item','return new Item(item.__Tml);')
cls=body_replace(cls,'public static global::Terraria.Item op_Implicit(global::BunnyLoader.Compatibility.Items.Item','return new global::Terraria.Item(item.__v);')
cls=body_replace(cls,'public global::Terraria.ModLoader.ModItem get_ModItem()','return __v.ModItem as global::Terraria.ModLoader.ModItem;')
cls=body_replace(cls,'public static ref global::System.Int32 get_CommonMaxStack()','return ref tml::Terraria.Item.CommonMaxStack;')

# getters: name -> body expression (without return)
getters = {
 'width':'__v.width','height':'__v.height','value':'__v.value','rare':'__v.rare','accessory':'__v.accessory',
 'channel':'__v.channel','stack':'__v.stack','maxStack':'__v.maxStack','pick':'__v.pick','axe':'__v.axe','hammer':'__v.hammer',
 'tileBoost':'__v.tileBoost','createTile':'__v.createTile','createWall':'__v.createWall','damage':'__v.damage',
 'knockBack':'__v.knockBack','healLife':'__v.healLife','healMana':'__v.healMana','potion':'__v.potion','consumable':'__v.consumable',
 'autoReuse':'__v.autoReuse','mana':'__v.mana','noUseGraphic':'__v.noUseGraphic','noMelee':'__v.noMelee','defense':'__v.defense',
 'social':'__v.social','vanity':'__v.vanity','noWet':'__v.noWet','buffType':'__v.buffType','buffTime':'__v.buffTime',
 'crit':'__v.crit','reuseDelay':'__v.reuseDelay','favorited':'__v.favorited','expertOnly':'__v.expertOnly','expert':'__v.expert',
 'dye':'__v.dye','fishingPole':'__v.fishingPole','holdStyle':'(byte)__v.holdStyle','useStyle':'(byte)__v.useStyle',
 'useAnimation':'__v.useAnimation','useTime':'__v.useTime','shoot':'__v.shoot','shootSpeed':'__v.shootSpeed','ammo':'__v.ammo',
 'useAmmo':'__v.useAmmo','notAmmo':'__v.notAmmo','noGrabDelay':'__v.noGrabDelay','timeSinceItemSpawned':'__v.timeSinceItemSpawned',
 'playerIndexTheItemIsReservedFor':'__v.playerIndexTheItemIsReservedFor','whoAmI':'__v.whoAmI','active':'__v.active',
 'beingGrabbed':'__v.beingGrabbed','wet':'__v.wet','wingSlot':'(sbyte)__v.wingSlot','headSlot':'__v.headSlot','bodySlot':'__v.bodySlot',
 'legSlot':'__v.legSlot','scale':'__v.scale','alpha':'__v.alpha','type':'__v.type','prefix':'(byte)__v.prefix',
 'makeNPC':'(short)__v.makeNPC','Name':'__v.Name','OriginalDamage':'__v.OriginalDamage','IsACoin':'__v.IsACoin','IsAir':'__v.IsAir',
 'useLimitPerAnimation':'__v.useLimitPerAnimation',
}
setters = {
 'width':'__v.width = @value;','height':'__v.height = @value;','value':'__v.value = @value;','rare':'__v.rare = @value;',
 'accessory':'__v.accessory = @value;','channel':'__v.channel = @value;','stack':'__v.stack = @value;','maxStack':'__v.maxStack = @value;',
 'pick':'__v.pick = @value;','axe':'__v.axe = @value;','hammer':'__v.hammer = @value;','tileBoost':'__v.tileBoost = @value;',
 'createTile':'__v.createTile = @value;','createWall':'__v.createWall = @value;','damage':'__v.damage = @value;',
 'knockBack':'__v.knockBack = @value;','healLife':'__v.healLife = @value;','healMana':'__v.healMana = @value;','potion':'__v.potion = @value;',
 'consumable':'__v.consumable = @value;','autoReuse':'__v.autoReuse = @value;','mana':'__v.mana = @value;',
 'noUseGraphic':'__v.noUseGraphic = @value;','noMelee':'__v.noMelee = @value;','defense':'__v.defense = @value;',
 'vanity':'__v.vanity = @value;','noWet':'__v.noWet = @value;','buffType':'__v.buffType = @value;','buffTime':'__v.buffTime = @value;',
 'crit':'__v.crit = @value;','reuseDelay':'__v.reuseDelay = @value;','favorited':'__v.favorited = @value;','expert':'__v.expert = @value;',
 'dye':'__v.dye = @value;','fishingPole':'__v.fishingPole = @value;','bait':'__v.bait = @value;','holdStyle':'__v.holdStyle = @value;',
 'useStyle':'__v.useStyle = @value;','useAnimation':'__v.useAnimation = @value;','useTime':'__v.useTime = @value;',
 'shoot':'__v.shoot = @value;','shootSpeed':'__v.shootSpeed = @value;','ammo':'__v.ammo = @value;','useAmmo':'__v.useAmmo = @value;',
 'notAmmo':'__v.notAmmo = @value;','noGrabDelay':'__v.noGrabDelay = @value;','beingGrabbed':'__v.beingGrabbed = @value;',
 'wet':'__v.wet = @value;','wingSlot':'__v.wingSlot = @value;','scale':'__v.scale = @value;','type':'__v.type = @value;',
 'prefix':'__v.prefix = @value;','makeNPC':'__v.makeNPC = @value;','lifeRegen':'__v.lifeRegen = @value;',
 'mountType':'__v.mountType = @value;','shootsEveryUse':'__v.shootsEveryUse = @value;','sentry':'__v.sentry = @value;',
 'placeStyle':'__v.placeStyle = @value;','shimmerWet':'__v.shimmerWet = @value;','mech':'__v.mech = @value;',
 'useTurn':'__v.useTurn = @value;','ResearchUnlockCount':'__v.ResearchUnlockCount = @value;',
 'attackSpeedOnlyAffectsWeaponAnimation':'__v.attackSpeedOnlyAffectsWeaponAnimation = @value;',
 'consumeAmmoOnFirstShotOnly':'__v.consumeAmmoOnFirstShotOnly = @value;',
 'consumeAmmoOnLastShotOnly':'__v.consumeAmmoOnLastShotOnly = @value;',
 'useLimitPerAnimation':'__v.useLimitPerAnimation = @value;',
}
lines=cls.split('\n')
for i,ln in enumerate(lines):
    m=re.match(r'\tpublic (.+?) get_(\w+)\(\) \{ return default!; \}$', ln)
    if m and m.group(2) in getters:
        lines[i]=f'\tpublic {m.group(1)} get_{m.group(2)}() {{ return {getters[m.group(2)]}; }}'
        continue
    m=re.match(r'\tpublic void set_(\w+)\((.+?) @value\) \{ \}$', ln)
    if m and m.group(1) in setters:
        lines[i]=f'\tpublic void set_{m.group(1)}({m.group(2)} @value) {{ {setters[m.group(1)]} }}'
        continue
cls='\n'.join(lines)

# methods by name
method_bodies = {
 'CloneDefaults(int typeToClone)':'__v.CloneDefaults(typeToClone);',
 'Clone()':'return new Item(__v.Clone());',
 'DefaultToTorch(global::System.Int32 tileIDToPlace, global::System.Int32 tileStyleToPlace, global::System.Boolean allowWaterPlacement)':'__v.DefaultToTorch(tileIDToPlace, tileStyleToPlace, allowWaterPlacement);',
 'DefaultToCapturedCritter(global::System.Int32 npcIdToSpawnOnUse)':'__v.DefaultToCapturedCritter(npcIdToSpawnOnUse);',
 'DefaultToCapturedCritter(global::System.Int16 npcIdToSpawnOnUse)':'__v.DefaultToCapturedCritter(npcIdToSpawnOnUse);',
 'DefaultToPlaceableWall(global::System.Int32 wallToPlace)':'__v.DefaultToPlaceableWall(wallToPlace);',
 'DefaultToPlaceableWall(global::System.UInt16 wallToPlace)':'__v.DefaultToPlaceableWall(wallToPlace);',
 'DefaultToQuestFish()':'__v.DefaultToQuestFish();',
 'DefaultToSolution(global::System.Int32 projectileId)':'__v.DefaultToSolution(projectileId);',
 'DefaultToVanitypet(global::System.Int32 projId, global::System.Int32 buffID)':'__v.DefaultToVanitypet(projId, buffID);',
 'DefaultToPlaceableTile(global::System.Int32 tileIDToPlace, global::System.Int32 tileStyleToPlace)':'__v.DefaultToPlaceableTile(tileIDToPlace, tileStyleToPlace);',
 'DefaultToPlaceableTile(global::System.UInt16 tileIDToPlace, global::System.Int32 tileStyleToPlace)':'__v.DefaultToPlaceableTile(tileIDToPlace, tileStyleToPlace);',
 'MakeUsableWithChlorophyteExtractinator()':'__v.MakeUsableWithChlorophyteExtractinator();',
 'DefaultToMusicBox(global::System.Int32 style)':'__v.DefaultToMusicBox(style);',
 'TurnToAir()':'__v.TurnToAir();',
 'SetNameOverride(global::System.String name)':'__v.SetNameOverride(name);',
 'ClearNameOverride()':'__v.ClearNameOverride();',
 'CanHavePrefixes()':'return __v.CanHavePrefixes();',
 'Prefix(global::System.Int32 prefixWeWant)':'return __v.Prefix(prefixWeWant);',
}
newlines=[]
for ln in lines:
    done=False
    for sig,body in method_bodies.items():
        if ln.startswith('\tpublic ') and sig in ln and ln.rstrip().endswith('{ return default!; }'):
            # rebuild keeping signature through params, dropping return type? We need full method declaration up to ')' and constraints.
            idx=ln.find(' { return default!; }')
            decl=ln[:idx]
            # decl contains e.g. "public void CloneDefaults(...)" or "public global::... Clone()"
            tail=ln[idx+len(' { return default!; }'):]
            ln=decl+' { '+body+' }'+tail
            done=True; break
        if ln.startswith('\tpublic ') and sig in ln and ln.rstrip().endswith('{ }'):
            idx=ln.find(' { }')
            ln=ln[:idx]+' { '+body+' }'
            done=True; break
    newlines.append(ln)
cls='\n'.join(newlines)

# buy/sell static
for nm in ['buyPrice(global::System.Int32 platinum, global::System.Int32 gold, global::System.Int32 silver, global::System.Int32 copper)','sellPrice(global::System.Int32 platinum, global::System.Int32 gold, global::System.Int32 blue, global::System.Int32 copper)']:
    pass
cls=cls.replace('public static global::System.Int32 buyPrice(global::System.Int32 platinum, global::System.Int32 gold, global::System.Int32 silver, global::System.Int32 copper) { return default!; }','public static global::System.Int32 buyPrice(global::System.Int32 platinum, global::System.Int32 gold, global::System.Int32 silver, global::System.Int32 copper) { return tml::Terraria.Item.buyPrice(platinum, gold, silver, copper); }')
cls=cls.replace('public static global::System.Int32 sellPrice(global::System.Int32 platinum, global::System.Int32 gold, global::System.Int32 silver, global::System.Int32 copper) { return default!; }','public static global::System.Int32 sellPrice(global::System.Int32 platinum, global::System.Int32 gold, global::System.Int32 silver, global::System.Int32 copper) { return tml::Terraria.Item.sellPrice(platinum, gold, silver, copper); }')

out=head+cls+tail
open(p,'w').write(out)
print('patched items file')

# compat ModItem Item getter
p2='facade_out/BunnyLoader_Compatibility_ModLoader.g.cs'
s2=open(p2).read()
old='public new global::BunnyLoader.Compatibility.Items.Item Item { get { return default!; } }'
new='public new global::BunnyLoader.Compatibility.Items.Item Item { get { return new global::BunnyLoader.Compatibility.Items.Item(((tml::Terraria.ModLoader.ModItem)this).Item); } }'
if old in s2:
    s2=s2.replace(old,new,1); open(p2,'w').write(s2); print('patched ModItem.Item')
else: print('ModItem.Item pattern not found')
