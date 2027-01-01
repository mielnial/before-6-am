using Godot;
using System;

namespace Before6AM.Assets
{
	[Tool]
	public partial class SofaSingleAsset : ProceduralAssetBase
	{
		protected override void BuildAsset()
		{
			var matKayu = MakeMat("KayuJatiSofaSingle", 0.30f, 0.15f, 0.06f, 0.50f);
			var matKain = MakeMat("KainSofaSingle", 0.72f, 0.61f, 0.44f, 0.88f);
			var matBantal = MakeMat("BantalSofaSingle", 0.38f, 0.19f, 0.10f, 0.85f);

			AddBox(this, "RangkaBawah", 0, 0, 0.24f, 0.86f, 0.78f, 0.07f, matKayu);
			AddBox(this, "RangkaSandaran", 0, 0.36f, 0.54f, 0.86f, 0.05f, 0.56f, matKayu);
			foreach (float kx in new[] { -0.41f, 0.41f })
			{
				foreach (float ky in new[] { 0.36f, -0.36f })
					AddBox(this, $"KakiSofa_{kx}_{ky}", kx, ky, 0.11f, 0.055f, 0.055f, 0.22f, matKayu);
				AddBox(this, $"ArmRel_{kx}", kx, 0, 0.50f, 0.07f, 0.78f, 0.045f, matKayu);
				AddBox(this, $"ArmTiang_{kx}", kx, -0.35f, 0.37f, 0.055f, 0.055f, 0.26f, matKayu);
			}
			AddBox(this, "BusaDuduk", 0, -0.02f, 0.34f, 0.76f, 0.70f, 0.14f, matKain);
			AddBox(this, "BusaSandaran", 0, 0.24f, 0.58f, 0.76f, 0.16f, 0.38f, matKain, rxDeg: -8f);
			AddBox(this, "BantalSingle", 0, 0.10f, 0.56f, 0.34f, 0.11f, 0.30f, matBantal, rxDeg: -15f);
		}
	}
}
