using Godot;
using System;

namespace Before6AM.Assets
{
	[Tool]
	public partial class KitchenKananAsset : ProceduralAssetBase
	{
		protected override void BuildAsset()
		{
			var matKayu = MakeMat("KayuDapur2", 0.45f, 0.26f, 0.13f, 0.52f);
			var matGelap = MakeMat("KayuDapurGelap2", 0.30f, 0.16f, 0.07f, 0.62f);
			var matTop = MakeMat("GranitAbuDapur2", 0.65f, 0.66f, 0.65f, 0.35f);
			var matHitam = MakeMat("HitamHood", 0.06f, 0.06f, 0.07f, 0.38f, 0.6f);
			var matKeramik = MakeMat("BacksplashPutih", 0.84f, 0.84f, 0.82f, 0.45f);
			var matTungku = MakeMat("TungkuKompor", 0.66f, 0.68f, 0.70f, 0.28f, 0.8f);
			var matRice = MakeMat("BodyRiceCooker", 0.72f, 0.74f, 0.76f, 0.25f, 0.75f);
			var matTutupRice = MakeMat("TutupRiceCooker", 0.08f, 0.08f, 0.09f, 0.4f);
			var matCeret = MakeMat("CeretStainless", 0.70f, 0.72f, 0.74f, 0.22f, 0.88f);

			AddBox(this, "KabBelakang", 0.32f, 0.29f, 0.42f, 2.46f, 0.05f, 0.84f, matGelap);
			AddBox(this, "KabKiri", -0.89f, 0, 0.42f, 0.05f, 0.64f, 0.84f, matKayu);
			AddBox(this, "KabKanan", 1.53f, 0, 0.42f, 0.05f, 0.64f, 0.84f, matKayu);
			AddBox(this, "KabAlas", 0.32f, 0, 0.04f, 2.46f, 0.64f, 0.08f, matKayu);
			foreach (float sx in new[] { -0.30f, 0.32f, 0.94f })
				AddBox(this, $"KabSekat_{sx}", sx, 0.02f, 0.42f, 0.03f, 0.58f, 0.76f, matGelap);
			AddBox(this, "TopGranitKanan", 0.32f, 0, 0.86f, 2.50f, 0.66f, 0.045f, matTop);
			AddBox(this, "BacksplashDapur", 0.32f, 0.31f, 1.26f, 2.46f, 0.02f, 0.76f, matKeramik);

			AddBox(this, "KabAtasKiriBelakang", -0.68f, 0.27f, 2.02f, 0.64f, 0.04f, 0.72f, matGelap);
			AddBox(this, "KabAtasKiriSisi1", -0.98f, 0.10f, 2.02f, 0.04f, 0.38f, 0.72f, matKayu);
			AddBox(this, "KabAtasKiriSisi2", -0.38f, 0.10f, 2.02f, 0.04f, 0.38f, 0.72f, matKayu);
			AddBox(this, "KabAtasKiriAtas", -0.68f, 0.10f, 2.36f, 0.64f, 0.38f, 0.04f, matKayu);
			AddBox(this, "KabAtasKiriBawah", -0.68f, 0.10f, 1.68f, 0.64f, 0.38f, 0.04f, matKayu);

			AddBox(this, "RangeHood", 0.05f, 0.06f, 1.78f, 0.78f, 0.48f, 0.16f, matHitam);
			AddBox(this, "CerobongHood", 0.05f, 0.18f, 2.15f, 0.30f, 0.24f, 0.60f, matHitam);

			AddBox(this, "KabAtasKananBelakang", 0.98f, 0.27f, 2.02f, 1.12f, 0.04f, 0.72f, matGelap);
			AddBox(this, "KabAtasKananSisi1", 0.44f, 0.10f, 2.02f, 0.04f, 0.38f, 0.72f, matKayu);
			AddBox(this, "KabAtasKananSisi2", 1.52f, 0.10f, 2.02f, 0.04f, 0.38f, 0.72f, matKayu);
			AddBox(this, "KabAtasKananSekat", 0.98f, 0.10f, 2.02f, 0.03f, 0.34f, 0.66f, matGelap);
			AddBox(this, "KabAtasKananAtas", 0.98f, 0.10f, 2.36f, 1.12f, 0.38f, 0.04f, matKayu);
			AddBox(this, "KabAtasKananBawah", 0.98f, 0.10f, 1.68f, 1.12f, 0.38f, 0.04f, matKayu);

			AddCylinder(this, "RelGantungAlat", 0.95f, 0.27f, 1.48f, 0.01f, 0.72f, matHitam, ryDeg: 90f);
			AddCylinder(this, "WajanGantung", 0.72f, 0.26f, 1.24f, 0.11f, 0.025f, matHitam, rxDeg: 90f);
			AddBox(this, "TalenanGantung_1", 1.02f, 0.26f, 1.28f, 0.16f, 0.02f, 0.26f, matKayu);
			AddBox(this, "TalenanGantung_2", 1.22f, 0.26f, 1.30f, 0.14f, 0.02f, 0.22f, matGelap);

			AddBox(this, "BodyKompor", 0.05f, -0.02f, 0.913f, 0.74f, 0.46f, 0.06f, matHitam);
			AddCylinder(this, "TungkuKiri", -0.14f, -0.02f, 0.948f, 0.10f, 0.02f, matTungku);
			AddCylinder(this, "TungkuKanan", 0.24f, -0.02f, 0.948f, 0.10f, 0.02f, matTungku);
			AddCylinder(this, "BodyRiceCooker", 0.85f, 0, 0.988f, 0.13f, 0.21f, matRice);
			AddCylinder(this, "TutupRiceCooker", 0.85f, 0, 1.103f, 0.12f, 0.03f, matTutupRice);
			AddCylinder(this, "CeretAir", 0.24f, -0.02f, 1.015f, 0.095f, 0.14f, matCeret);
		}
	}
}
