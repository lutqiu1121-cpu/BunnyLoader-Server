#pragma warning disable 108,109,114,1168,169,414,649,67,661,8625,8600,8601,8602,8603,8604,8618,8619,8620,8621,8622,8623,8624
extern alias tml;
extern alias fna;
extern alias relogic;
namespace ReLogic.Content.Sources {
public unsafe interface IContentSource {
	public abstract global::System.Collections.Generic.IEnumerable<global::System.String> EnumerateAssets();
	public abstract global::System.IO.Stream OpenStream(global::System.String fullAssetName);
	public virtual global::BunnyLoader.Compatibility.Content.IContentValidator get_ContentValidator() { return default!; }
	public virtual void set_ContentValidator(global::BunnyLoader.Compatibility.Content.IContentValidator @value) { }
	public virtual global::BunnyLoader.Compatibility.Content.RejectedAssetCollection get_Rejections() { return default!; }
	public virtual global::System.String GetExtension(global::System.String assetName) { return default!; }
	public virtual global::System.Boolean HasAsset(global::System.String assetName) { return default!; }
	public virtual global::System.Collections.Generic.IEnumerable<global::System.String> GetAllAssetsStartingWith(global::System.String assetNameStart) { return default!; }
	public virtual global::System.Collections.Generic.IEnumerable<global::System.String> GetAllAssetsStartingWith(global::System.String assetNameStart, global::System.Boolean ignoreCase) { return default!; }
}
}
