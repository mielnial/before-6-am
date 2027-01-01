using Godot;
using System;

namespace Before6AM.Assets
{
	[Tool]
	public partial class LemariTerbukaAsset : ProceduralAssetBase
	{
		protected override void BuildAsset()
		{
			var matKayu = MakeMat("KayuRakDarkOak", 0.22f, 0.11f, 0.045f, 0.58f);
			var matBelakang = MakeMat("KayuBelakangDarkOak", 0.15f, 0.075f, 0.03f, 0.7f);
			var matK1 = MakeMat("KardusCreamCoklat", 0.48f, 0.31f, 0.16f, 0.86f);
			var matK2 = MakeMat("KardusCoklatKraft", 0.40f, 0.25f, 0.12f, 0.88f);
			var matK3 = MakeMat("KardusCreamHangat", 0.55f, 0.37f, 0.20f, 0.84f);
			var matLakban = MakeMat("LakbanKardus", 0.65f, 0.50f, 0.28f, 0.45f);

			AddBox(this, "PanelBelakang", 0, 0.27f, 1.275f, 3.40f, 0.04f, 2.55f, matBelakang);
			AddBox(this, "SisiKiri", -1.675f, 0, 1.275f, 0.05f, 0.58f, 2.55f, matKayu);
			AddBox(this, "SisiKanan", 1.675f, 0, 1.275f, 0.05f, 0.58f, 2.55f, matKayu);
			AddBox(this, "SekatTengah_Kiri", -0.55f, 0, 1.275f, 0.04f, 0.54f, 2.48f, matKayu);
			AddBox(this, "SekatTengah_Kanan", 0.55f, 0, 1.275f, 0.04f, 0.54f, 2.48f, matKayu);
			float[] rakZ = { 0.04f, 0.68f, 1.32f, 1.96f, 2.52f };
			for (int i = 0; i < rakZ.Length; i++)
				AddBox(this, $"PapanRak_{i}", 0, 0, rakZ[i], 3.32f, 0.56f, 0.045f, matKayu);

			void Kardus(string n, float cx, float cy, float zb, float w, float d, float h, Material m)
			{
				AddBox(this, n, cx, cy, zb + h * 0.5f, w, d, h, m);
				AddBox(this, n + "_L", cx, cy, zb + h + 0.002f, w * 0.96f, 0.05f, 0.004f, matLakban);
			}

			Kardus("K_R1_1", -1.32f, -0.02f, 0.063f, 0.55f, 0.44f, 0.46f, matK1);
			Kardus("K_R1_2", -0.82f, 0.01f, 0.063f, 0.38f, 0.40f, 0.36f, matK2);
			Kardus("K_R1_3", -0.26f, -0.02f, 0.063f, 0.46f, 0.42f, 0.48f, matK3);
			Kardus("K_R1_4", 0.25f, 0.0f, 0.063f, 0.44f, 0.42f, 0.32f, matK1);
			Kardus("K_R1_4b", 0.25f, 0.0f, 0.387f, 0.36f, 0.34f, 0.22f, matK2);
			Kardus("K_R1_5", 0.90f, -0.01f, 0.063f, 0.54f, 0.44f, 0.50f, matK2);
			Kardus("K_R1_6", 1.40f, 0.01f, 0.063f, 0.40f, 0.40f, 0.40f, matK1);

			Kardus("K_R2_1", -1.34f, -0.01f, 0.703f, 0.52f, 0.42f, 0.46f, matK2);
			Kardus("K_R2_2", -0.82f, 0.01f, 0.703f, 0.42f, 0.38f, 0.34f, matK1);
			Kardus("K_R2_3", 0.32f, 0.02f, 0.703f, 0.34f, 0.36f, 0.38f, matK3);
			Kardus("K_R2_4", 0.88f, -0.02f, 0.703f, 0.52f, 0.42f, 0.44f, matK1);
			Kardus("K_R2_5", 1.40f, 0.0f, 0.703f, 0.40f, 0.40f, 0.48f, matK2);

			Kardus("K_R3_1", -1.35f, 0.0f, 1.343f, 0.48f, 0.40f, 0.44f, matK3);
			Kardus("K_R3_2", -0.84f, -0.02f, 1.343f, 0.44f, 0.42f, 0.50f, matK1);
			Kardus("K_R3_3", -0.24f, -0.01f, 1.343f, 0.50f, 0.42f, 0.42f, matK2);
			Kardus("K_R3_4", 0.28f, 0.01f, 1.343f, 0.42f, 0.38f, 0.34f, matK1);
			Kardus("K_R3_5", 0.86f, -0.02f, 1.343f, 0.48f, 0.42f, 0.46f, matK3);
			Kardus("K_R3_6", 1.38f, 0.0f, 1.343f, 0.44f, 0.40f, 0.38f, matK2);

			Kardus("K_R4_1", -1.32f, -0.01f, 1.983f, 0.54f, 0.42f, 0.42f, matK1);
			Kardus("K_R4_2", -0.82f, 0.01f, 1.983f, 0.38f, 0.38f, 0.36f, matK3);
			Kardus("K_R4_3", -0.25f, -0.02f, 1.983f, 0.46f, 0.40f, 0.44f, matK2);
			Kardus("K_R4_4", 0.26f, 0.0f, 1.983f, 0.44f, 0.40f, 0.34f, matK1);
			Kardus("K_R4_5", 0.88f, -0.01f, 1.983f, 0.50f, 0.42f, 0.40f, matK2);
			Kardus("K_R4_6", 1.38f, 0.01f, 1.983f, 0.42f, 0.38f, 0.44f, matK3);
		}
	}
}
