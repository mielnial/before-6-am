using Godot;
using System;

namespace Before6AM.Assets
{
	[Tool]
	public partial class BathtubAsset : ProceduralAssetBase
	{
		protected override void BuildAsset()
		{
			var matKeramik = MakeMat("KeramikPutihTub", 0.90f, 0.90f, 0.88f, 0.22f);
			var matDalam = MakeMat("DalamTub", 0.78f, 0.80f, 0.82f, 0.25f);
			var matHitam = MakeMat("KeranHitam", 0.05f, 0.05f, 0.06f, 0.35f, 0.7f);
			var matHanduk = MakeMat("HandukAbu", 0.52f, 0.52f, 0.50f, 0.92f);

			AddBox(this, "AlasBathtub", 0, 0.05f, 0.06f, 2.30f, 1.02f, 0.12f, matKeramik);
			AddBox(this, "DindingTubBelakang", 0, 0.51f, 0.385f, 2.30f, 0.10f, 0.53f, matKeramik);
			AddBox(this, "DindingTubDepan", 0, -0.41f, 0.385f, 2.30f, 0.10f, 0.53f, matKeramik);
			AddBox(this, "DindingTubKiri", -1.10f, 0.05f, 0.385f, 0.10f, 0.82f, 0.53f, matKeramik);
			AddBox(this, "DindingTubKanan", 1.10f, 0.05f, 0.385f, 0.10f, 0.82f, 0.53f, matKeramik);
			AddBox(this, "DasarDalamTub", 0, 0.05f, 0.125f, 2.10f, 0.82f, 0.01f, matDalam);
			AddCylinder(this, "TiangKeranTub", 0, 0.51f, 0.52f, 0.024f, 0.72f, matHitam);
			AddCylinder(this, "LeherKeranTub", 0, 0.39f, 0.86f, 0.016f, 0.26f, matHitam, rxDeg: 90f);
			AddBox(this, "HandukTersampir", -0.55f, -0.43f, 0.50f, 0.34f, 0.08f, 0.34f, matHanduk);
		}
	}
}
