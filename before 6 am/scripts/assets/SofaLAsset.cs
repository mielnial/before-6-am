using Godot;
using System;

namespace Before6AM.Assets
{
	[Tool]
	public partial class SofaLAsset : ProceduralAssetBase
	{
		protected override void BuildAsset()
		{
			var matKayu = MakeMat("KayuJatiSofa", 0.30f, 0.15f, 0.06f, 0.50f);
			var matKain = MakeMat("KainSofaKremHangat", 0.72f, 0.61f, 0.44f, 0.88f);
			var matBantal1 = MakeMat("BantalCoklatTua", 0.38f, 0.19f, 0.10f, 0.85f);
			var matBantal2 = MakeMat("BantalEmasBatik", 0.62f, 0.42f, 0.20f, 0.85f);

			AddBox(this, "RangkaBawahUtama", 0, 0, 0.24f, 2.60f, 0.78f, 0.07f, matKayu);
			AddBox(this, "RangkaSandaranUtama", 0, 0.36f, 0.54f, 2.60f, 0.05f, 0.56f, matKayu);
			AddBox(this, "RangkaBawahL", -0.91f, -0.82f, 0.24f, 0.78f, 0.86f, 0.07f, matKayu);
			AddBox(this, "RangkaSandaranL", -1.275f, -0.42f, 0.54f, 0.05f, 1.62f, 0.56f, matKayu);

			(float kx, float ky)[] kaki = {
				(-1.26f, 0.36f), (1.26f, 0.36f), (1.26f, -0.36f),
				(-0.55f, -0.36f), (-1.26f, -1.22f), (-0.55f, -1.22f),
				(0, 0.36f), (0, -0.36f)
			};
			for (int i = 0; i < kaki.Length; i++)
				AddBox(this, $"KakiSofa_{i}", kaki[i].kx, kaki[i].ky, 0.11f, 0.055f, 0.055f, 0.22f, matKayu);

			AddBox(this, "ArmRelKanan", 1.26f, 0, 0.50f, 0.07f, 0.78f, 0.045f, matKayu);
			AddBox(this, "ArmTiangKananDepan", 1.26f, -0.35f, 0.37f, 0.055f, 0.055f, 0.26f, matKayu);
			AddBox(this, "ArmRelDepanL", -0.91f, -1.22f, 0.50f, 0.78f, 0.07f, 0.045f, matKayu);
			AddBox(this, "ArmTiangDepanL", -0.55f, -1.22f, 0.37f, 0.055f, 0.055f, 0.26f, matKayu);

			AddBox(this, "BusaDudukUtama", 0.01f, -0.02f, 0.34f, 2.48f, 0.72f, 0.14f, matKain);
			AddBox(this, "BusaDuduk_L", -0.88f, -0.78f, 0.34f, 0.70f, 0.84f, 0.14f, matKain);
			AddBox(this, "BusaSandaranUtama", 0.01f, 0.25f, 0.58f, 2.48f, 0.16f, 0.38f, matKain, rxDeg: -8f);
			AddBox(this, "BusaSandaran_L", -1.15f, -0.45f, 0.58f, 0.16f, 1.48f, 0.38f, matKain, ryDeg: 8f);

			AddBox(this, "BantalSudut", -0.92f, 0.02f, 0.56f, 0.34f, 0.11f, 0.30f, matBantal1, rxDeg: -12f, rzDeg: 45f);
			AddBox(this, "BantalTengah", 0, 0.11f, 0.56f, 0.34f, 0.11f, 0.30f, matBantal2, rxDeg: -12f);
			AddBox(this, "BantalKanan", 0.88f, 0.11f, 0.56f, 0.34f, 0.11f, 0.30f, matBantal1, rxDeg: -12f);
			AddBox(this, "BantalL_Sisi", -0.98f, -0.72f, 0.56f, 0.34f, 0.11f, 0.30f, matBantal2, rxDeg: -12f, rzDeg: 90f);
		}
	}
}
