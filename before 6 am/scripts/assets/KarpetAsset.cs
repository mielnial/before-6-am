using Godot;
using System;

namespace Before6AM.Assets
{
	[Tool]
	public partial class KarpetAsset : ProceduralAssetBase
	{
		protected override void BuildAsset()
		{
			var matLuar = MakeMat("KarpetTepiCoklat", 0.36f, 0.22f, 0.13f, 0.92f);
			var matDalam = MakeMat("KarpetDalamKrem", 0.68f, 0.57f, 0.42f, 0.92f);
			AddBox(this, "KarpetLuar", 0, 0, 0.006f, 2.00f, 2.70f, 0.012f, matLuar);
			AddBox(this, "KarpetDalam", 0, 0, 0.008f, 1.65f, 2.30f, 0.012f, matDalam);
		}
	}
}
