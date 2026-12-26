#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace BunnyLoader.Compatibility.DataStructures {
public unsafe interface IEntitySource {
	public abstract global::System.String get_Context();
}
public sealed unsafe class EntitySource_Death : global::BunnyLoader.Compatibility.DataStructures.EntitySource_Parent, global::BunnyLoader.Compatibility.DataStructures.IEntitySource, global::BunnyLoader.Interop.IGameObject {
	public global::System.IntPtr get_Pointer() { return default!; }
	public EntitySource_Death(global::Terraria.Entity entity, global::System.String context) : base((global::Terraria.Entity)entity, (global::System.String)context) { }
	global::System.String global::BunnyLoader.Compatibility.DataStructures.IEntitySource.get_Context() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe class EntitySource_BossSpawn : global::BunnyLoader.Compatibility.DataStructures.NativeEntitySource, global::BunnyLoader.Compatibility.DataStructures.IEntitySource, global::BunnyLoader.Interop.IGameObject {
	public global::System.IntPtr get_Pointer() { return default!; }
	public EntitySource_BossSpawn(global::Terraria.Entity target, global::System.String context) : base((global::System.IntPtr)default!, (global::System.String)context) { }
	global::System.String global::BunnyLoader.Compatibility.DataStructures.IEntitySource.get_Context() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public abstract unsafe class NativeEntitySource : global::BunnyLoader.Compatibility.DataStructures.IEntitySource, global::BunnyLoader.Interop.IGameObject {
	public NativeEntitySource(global::System.IntPtr pointer, global::System.String context) { }
	public virtual global::System.IntPtr get_Pointer() { return default!; }
	public virtual global::System.String get_Context() { return default!; }
	public static global::Terraria.DataStructures.IEntitySource op_Implicit(global::BunnyLoader.Compatibility.DataStructures.NativeEntitySource source) { return default!; }
	global::System.String global::BunnyLoader.Compatibility.DataStructures.IEntitySource.get_Context() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe class EntitySource_TileInteraction : global::BunnyLoader.Compatibility.DataStructures.AEntitySource_Tile, global::BunnyLoader.Compatibility.DataStructures.IEntitySource, global::BunnyLoader.Interop.IGameObject {
	public global::System.IntPtr get_Pointer() { return default!; }
	public EntitySource_TileInteraction(global::Terraria.Entity entity, global::System.Int32 tileCoordsX, global::System.Int32 tileCoordsY, global::System.String context) : base((global::System.IntPtr)default!, (global::System.String)context) { }
	global::System.String global::BunnyLoader.Compatibility.DataStructures.IEntitySource.get_Context() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public sealed unsafe class EntitySource_TileEntity : global::BunnyLoader.Compatibility.DataStructures.IEntitySource {
	public EntitySource_TileEntity(global::Terraria.ModLoader.ModTileEntity tileEntity, global::System.String context) { }
	global::System.String global::BunnyLoader.Compatibility.DataStructures.IEntitySource.get_Context() { return default!; }
}
public unsafe class EntitySource_ItemUse : global::BunnyLoader.Compatibility.DataStructures.EntitySource_Parent, global::BunnyLoader.Compatibility.DataStructures.IEntitySource_WithStatsFromItem, global::BunnyLoader.Compatibility.DataStructures.IEntitySource, global::BunnyLoader.Interop.IGameObject {
	public global::System.IntPtr get_Pointer() { return default!; }
	public EntitySource_ItemUse(global::Terraria.Player player, global::Terraria.Item item, global::System.String context) : base((global::Terraria.Entity)default!, (global::System.String)context) { }
	public virtual global::Terraria.Item get_Item() { return default!; }
	global::Terraria.Player global::BunnyLoader.Compatibility.DataStructures.IEntitySource_WithStatsFromItem.get_Player() { return default!; }
	global::Terraria.Item global::BunnyLoader.Compatibility.DataStructures.IEntitySource_WithStatsFromItem.get_Item() { return default!; }
	global::System.String global::BunnyLoader.Compatibility.DataStructures.IEntitySource.get_Context() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public sealed unsafe class EntitySource_Misc : global::BunnyLoader.Compatibility.DataStructures.NativeEntitySource, global::BunnyLoader.Compatibility.DataStructures.IEntitySource, global::BunnyLoader.Interop.IGameObject {
	public global::System.IntPtr get_Pointer() { return default!; }
	public EntitySource_Misc(global::System.String context) : base((global::System.IntPtr)default!, (global::System.String)context) { }
	global::System.String global::BunnyLoader.Compatibility.DataStructures.IEntitySource.get_Context() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe class EntitySource_TileBreak : global::BunnyLoader.Compatibility.DataStructures.AEntitySource_Tile, global::BunnyLoader.Compatibility.DataStructures.IEntitySource, global::BunnyLoader.Interop.IGameObject {
	public global::System.IntPtr get_Pointer() { return default!; }
	public EntitySource_TileBreak(global::System.Int32 tileCoordsX, global::System.Int32 tileCoordsY, global::System.String context) : base((global::System.IntPtr)default!, (global::System.String)context) { }
	global::System.String global::BunnyLoader.Compatibility.DataStructures.IEntitySource.get_Context() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe class EntitySource_ItemUse_WithAmmo : global::BunnyLoader.Compatibility.DataStructures.EntitySource_ItemUse, global::BunnyLoader.Compatibility.DataStructures.IEntitySource_WithStatsFromItem, global::BunnyLoader.Compatibility.DataStructures.IEntitySource, global::BunnyLoader.Interop.IGameObject {
	public global::System.IntPtr get_Pointer() { return default!; }
	public EntitySource_ItemUse_WithAmmo(global::Terraria.Player player, global::Terraria.Item item, global::System.Int32 ammoItemId, global::System.String context) : base((global::Terraria.Player)player, (global::Terraria.Item)item, (global::System.String)context) { }
	global::Terraria.Player global::BunnyLoader.Compatibility.DataStructures.IEntitySource_WithStatsFromItem.get_Player() { return default!; }
	global::Terraria.Item global::BunnyLoader.Compatibility.DataStructures.IEntitySource_WithStatsFromItem.get_Item() { return default!; }
	global::System.String global::BunnyLoader.Compatibility.DataStructures.IEntitySource.get_Context() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public sealed unsafe class EntitySource_OnHit : global::BunnyLoader.Compatibility.DataStructures.NativeEntitySource, global::BunnyLoader.Compatibility.DataStructures.IEntitySource, global::BunnyLoader.Interop.IGameObject {
	public global::System.IntPtr get_Pointer() { return default!; }
	public EntitySource_OnHit() : base((global::System.IntPtr)default!, (global::System.String)default!) { }
	global::System.String global::BunnyLoader.Compatibility.DataStructures.IEntitySource.get_Context() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe class EntitySource_Parent : global::BunnyLoader.Compatibility.DataStructures.NativeEntitySource, global::BunnyLoader.Compatibility.DataStructures.IEntitySource, global::BunnyLoader.Interop.IGameObject {
	public global::System.IntPtr get_Pointer() { return default!; }
	public EntitySource_Parent(global::Terraria.Entity entity, global::System.String context) : base((global::System.IntPtr)default!, (global::System.String)context) { }
	public static global::System.Boolean TryGetEntity(global::BunnyLoader.Compatibility.DataStructures.IEntitySource source, out global::Terraria.NPC npc) { npc = default!; return default!; }
	public static global::System.Boolean TryGetEntity(global::BunnyLoader.Compatibility.DataStructures.IEntitySource source, out global::Terraria.Player player) { player = default!; return default!; }
	public static global::System.Boolean TryGetEntity(global::BunnyLoader.Compatibility.DataStructures.IEntitySource source, out global::Terraria.Projectile projectile) { projectile = default!; return default!; }
	global::System.String global::BunnyLoader.Compatibility.DataStructures.IEntitySource.get_Context() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public sealed unsafe class EntitySource_OnHurt : global::BunnyLoader.Compatibility.DataStructures.EntitySource_Parent, global::BunnyLoader.Compatibility.DataStructures.IEntitySource, global::BunnyLoader.Interop.IGameObject {
	public global::System.IntPtr get_Pointer() { return default!; }
	public EntitySource_OnHurt(global::Terraria.Entity victim, global::System.Nullable<global::Terraria.Entity> attacker, global::System.String context) : base((global::Terraria.Entity)victim, (global::System.String)context) { }
	global::System.String global::BunnyLoader.Compatibility.DataStructures.IEntitySource.get_Context() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe class EntitySource_SpawnNPC : global::BunnyLoader.Compatibility.DataStructures.NativeEntitySource, global::BunnyLoader.Compatibility.DataStructures.IEntitySource, global::BunnyLoader.Interop.IGameObject {
	public global::System.IntPtr get_Pointer() { return default!; }
	public EntitySource_SpawnNPC(global::System.String context) : base((global::System.IntPtr)default!, (global::System.String)context) { }
	global::System.String global::BunnyLoader.Compatibility.DataStructures.IEntitySource.get_Context() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public sealed unsafe class EntitySource_Gift : global::BunnyLoader.Compatibility.DataStructures.EntitySource_Parent, global::BunnyLoader.Compatibility.DataStructures.IEntitySource, global::BunnyLoader.Interop.IGameObject {
	public global::System.IntPtr get_Pointer() { return default!; }
	public EntitySource_Gift(global::Terraria.Entity entity, global::System.String context) : base((global::Terraria.Entity)entity, (global::System.String)context) { }
	global::System.String global::BunnyLoader.Compatibility.DataStructures.IEntitySource.get_Context() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public sealed unsafe class EntitySource_Loot : global::BunnyLoader.Compatibility.DataStructures.EntitySource_Parent, global::BunnyLoader.Compatibility.DataStructures.IEntitySource, global::BunnyLoader.Interop.IGameObject {
	public global::System.IntPtr get_Pointer() { return default!; }
	public EntitySource_Loot(global::Terraria.Entity entity, global::System.String context) : base((global::Terraria.Entity)entity, (global::System.String)context) { }
	global::System.String global::BunnyLoader.Compatibility.DataStructures.IEntitySource.get_Context() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public sealed unsafe class EntitySource_DropAsItem : global::BunnyLoader.Compatibility.DataStructures.EntitySource_Parent, global::BunnyLoader.Compatibility.DataStructures.IEntitySource, global::BunnyLoader.Interop.IGameObject {
	public global::System.IntPtr get_Pointer() { return default!; }
	public EntitySource_DropAsItem(global::Terraria.Entity entity, global::System.String context) : base((global::Terraria.Entity)entity, (global::System.String)context) { }
	global::System.String global::BunnyLoader.Compatibility.DataStructures.IEntitySource.get_Context() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public sealed unsafe class EntitySource_Mount : global::BunnyLoader.Compatibility.DataStructures.EntitySource_Parent, global::BunnyLoader.Compatibility.DataStructures.IEntitySource, global::BunnyLoader.Interop.IGameObject {
	public global::System.IntPtr get_Pointer() { return default!; }
	public EntitySource_Mount(global::Terraria.Player player, global::System.Int32 mountId, global::System.String context) : base((global::Terraria.Entity)default!, (global::System.String)context) { }
	global::System.String global::BunnyLoader.Compatibility.DataStructures.IEntitySource.get_Context() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public abstract unsafe class AEntitySource_Tile : global::BunnyLoader.Compatibility.DataStructures.NativeEntitySource, global::BunnyLoader.Compatibility.DataStructures.IEntitySource, global::BunnyLoader.Interop.IGameObject {
	public global::System.IntPtr get_Pointer() { return default!; }
	public AEntitySource_Tile(global::System.IntPtr pointer, global::System.String context) : base((global::System.IntPtr)pointer, (global::System.String)context) { }
	global::System.String global::BunnyLoader.Compatibility.DataStructures.IEntitySource.get_Context() { return default!; }
	global::System.IntPtr global::BunnyLoader.Interop.IGameObject.get_Pointer() { return default!; }
}
public unsafe interface IEntitySource_WithStatsFromItem {
	public abstract global::Terraria.Player get_Player();
	public abstract global::Terraria.Item get_Item();
}
}
