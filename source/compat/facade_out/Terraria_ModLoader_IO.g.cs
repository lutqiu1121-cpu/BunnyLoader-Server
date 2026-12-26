#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace Terraria.ModLoader.IO {
public unsafe class TagCompound : tml::Terraria.ModLoader.IO.TagCompound {
	public TagCompound() : base() { }
	public new global::Terraria.ModLoader.IO.TagCompound GetCompound(global::System.String key) { return default!; }
}
public unsafe class ItemIO {
	public static global::Terraria.Item Load(global::Terraria.ModLoader.IO.TagCompound tag) { return default!; }
	public static void Send(global::Terraria.Item item, global::System.IO.BinaryWriter writer, global::System.Boolean writeStack, global::System.Boolean writeFavorite) { }
	public static global::Terraria.Item Receive(global::System.IO.BinaryReader reader, global::System.Boolean readStack, global::System.Boolean readFavorite) { return default!; }
}
public unsafe class BinaryIO {
	public static global::Terraria.BitsByte ReadBitsByte(global::System.IO.BinaryReader reader) { return default!; }
	public static void ReadFlags(global::System.IO.BinaryReader reader, out global::System.Boolean b0, out global::System.Boolean b1) { b0 = default!; b1 = default!; }
	public static void ReadFlags(global::System.IO.BinaryReader reader, out global::System.Boolean b0, out global::System.Boolean b1, out global::System.Boolean b2, out global::System.Boolean b3) { b0 = default!; b1 = default!; b2 = default!; b3 = default!; }
	public static void WriteFlags(global::System.IO.BinaryWriter writer, global::System.Boolean b1, global::System.Boolean b2, global::System.Boolean b3, global::System.Boolean b4, global::System.Boolean b5, global::System.Boolean b6, global::System.Boolean b7, global::System.Boolean b8) { tml::Terraria.ModLoader.IO.BinaryIO.WriteFlags(writer, b1, b2, b3, b4, b5, b6, b7, b8); return; }
	public static void ReadBytes(global::System.IO.Stream stream, global::System.Byte[] buf) { tml::Terraria.ModLoader.IO.BinaryIO.ReadBytes(stream, buf); return; }
	public static global::System.Byte[] ReadBytes(global::System.IO.Stream stream, global::System.Int32 len) { return tml::Terraria.ModLoader.IO.BinaryIO.ReadBytes(stream, len); }
	public static global::System.Byte[] ReadBytes(global::System.IO.Stream stream, global::System.Int64 len) { return tml::Terraria.ModLoader.IO.BinaryIO.ReadBytes(stream, len); }
}
public unsafe class BitWriter : tml::Terraria.ModLoader.IO.BitWriter {
	public BitWriter() : base() { }
}
public unsafe class BitReader : tml::Terraria.ModLoader.IO.BitReader {
	public BitReader(global::System.IO.BinaryReader reader) : base((global::System.IO.BinaryReader)reader) { }
}
}
