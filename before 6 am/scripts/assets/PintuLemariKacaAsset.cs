using Godot;
using System;

namespace Before6AM.Assets
{
	[Tool]
	public partial class PintuLemariKacaAsset : ProceduralAssetBase
	{
		protected override void BuildAsset()
		{
			var matKayu = MakeMat("KayuLemariKaca", 0.45f, 0.26f, 0.13f, 0.52f);
			var matHandle = MakeMat("HandleHitam", 0.06f, 0.06f, 0.07f, 0.35f, 0.75f);
			var matKaca = MakeMat("KacaLemari", 0.72f, 0.84f, 0.88f, 0.06f, 0.05f, 0.24f);

			AddBox(this, "Atas", 0.30f, 0, 0.58f, 0.60f, 0.03f, 0.05f, matKayu);
			AddBox(this, "Bawah", 0.30f, 0, -0.575f, 0.60f, 0.03f, 0.05f, matKayu);
			AddBox(this, "Luar", 0.025f, 0, 0, 0.05f, 0.03f, 1.11f, matKayu);
			AddBox(this, "Dalam", 0.575f, 0, 0, 0.05f, 0.03f, 1.11f, matKayu);
			AddBox(this, "Kaca", 0.30f, 0, 0, 0.50f, 0.012f, 1.11f, matKaca);
			AddBox(this, "Handle", 0.55f, -0.025f, 0, 0.02f, 0.025f, 0.16f, matHandle);
		}
	}
}
