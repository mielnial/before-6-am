using Godot;
using System;

namespace Before6AM.Assets
{
	[Tool]
	public partial class KlosetRakKmAsset : ProceduralAssetBase
	{
		protected override void BuildAsset()
		{
			var matKeramik = MakeMat("KeramikPutihKloset", 0.90f, 0.90f, 0.88f, 0.22f);
			var matHitam = MakeMat("BesiHitamKM", 0.06f, 0.06f, 0.07f, 0.35f, 0.7f);
			var matKayu = MakeMat("KayuRakKM", 0.28f, 0.15f, 0.07f, 0.58f);
			var matH1 = MakeMat("HandukKrem", 0.78f, 0.73f, 0.65f, 0.92f);
			var matH2 = MakeMat("HandukAbu", 0.48f, 0.50f, 0.52f, 0.92f);
			var matRotan = MakeMat("KeranjangRotan", 0.52f, 0.36f, 0.20f, 0.82f);
			var matTisu = MakeMat("TisuPutih", 0.92f, 0.92f, 0.92f, 0.85f);

			AddBox(this, "TangkiKloset", -0.75f, 0.22f, 0.60f, 0.42f, 0.18f, 0.44f, matKeramik);
			AddBox(this, "TutupTangki", -0.75f, 0.22f, 0.83f, 0.44f, 0.20f, 0.03f, matKeramik);
			AddCylinder(this, "TombolFlush", -0.75f, 0.22f, 0.85f, 0.025f, 0.015f, matHitam, radialSegments: 18);
			AddCylinder(this, "KakiKloset", -0.75f, -0.02f, 0.19f, 0.17f, 0.38f, matKeramik, sx: 1f, sy: 1.35f, sz: 1f, radialSegments: 18);
			AddCylinder(this, "TutupDudukanKloset", -0.75f, -0.03f, 0.40f, 0.19f, 0.03f, matKeramik, sx: 1f, sy: 1.35f, sz: 1f, radialSegments: 18);

			AddBox(this, "BracketTisu", -0.42f, 0.31f, 0.58f, 0.04f, 0.04f, 0.04f, matHitam);
			AddCylinder(this, "GulunganTisu", -0.38f, 0.24f, 0.58f, 0.055f, 0.11f, matTisu, ryDeg: 90f, radialSegments: 18);

			AddCylinder(this, "KeranjangLaundry", 0, 0.12f, 0.28f, 0.21f, 0.56f, matRotan, radialSegments: 20);
			AddCylinder(this, "TutupKeranjang", 0, 0.12f, 0.57f, 0.22f, 0.03f, matKayu, radialSegments: 20);

			foreach (float rx in new[] { 0.46f, 0.98f })
				foreach (float ry in new[] { -0.04f, 0.28f })
					AddBox(this, $"TiangRakKM_{rx}_{ry}", rx, ry, 0.65f, 0.035f, 0.035f, 1.30f, matHitam);
			foreach (float rz in new[] { 0.18f, 0.65f, 1.15f })
				AddBox(this, $"PapanRakKM_{rz}", 0.72f, 0.12f, rz, 0.54f, 0.34f, 0.03f, matKayu);

			AddBox(this, "HandukLipat_1", 0.72f, 0.12f, 0.71f, 0.32f, 0.24f, 0.08f, matH1);
			AddBox(this, "HandukLipat_2", 0.72f, 0.12f, 0.79f, 0.30f, 0.22f, 0.07f, matH2);
			AddBox(this, "HandukLipat_3", 0.72f, 0.12f, 1.21f, 0.32f, 0.24f, 0.08f, matH1);

			AddCylinder(this, "RelHandukDinding", -0.15f, 0.27f, 1.45f, 0.012f, 0.70f, matHitam, ryDeg: 90f, radialSegments: 18);
			AddBox(this, "HandukGantung_1", -0.28f, 0.24f, 1.15f, 0.24f, 0.04f, 0.60f, matH1);
			AddBox(this, "HandukGantung_2", 0, 0.24f, 1.18f, 0.22f, 0.04f, 0.54f, matH2);
		}
	}
}
