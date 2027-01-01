using Godot;
using System;

namespace Before6AM.Assets
{
	[Tool]
	public partial class LemariKacaAsset : ProceduralAssetBase
	{
		protected override void BuildAsset()
		{
			var matKayu = MakeMat("KayuLemariKaca", 0.45f, 0.26f, 0.13f, 0.52f);
			var matDalam = MakeMat("KayuDalamLemari", 0.30f, 0.16f, 0.07f, 0.65f);
			var matEmas = MakeMat("EmasPiala", 0.85f, 0.65f, 0.14f, 0.22f, 0.90f);
			var matPerak = MakeMat("PerakPiala", 0.76f, 0.78f, 0.80f, 0.24f, 0.88f);
			var matMarmer = MakeMat("AlasPialaHitam", 0.08f, 0.07f, 0.07f, 0.40f);

			AddBox(this, "PanelBelakang", 0, 0.205f, 1.035f, 1.30f, 0.04f, 2.03f, matDalam);
			AddBox(this, "SisiKiri", -0.63f, 0, 1.035f, 0.04f, 0.45f, 2.03f, matKayu);
			AddBox(this, "SisiKanan", 0.63f, 0, 1.035f, 0.04f, 0.45f, 2.03f, matKayu);
			AddBox(this, "TutupAtas", 0, 0, 2.03f, 1.30f, 0.45f, 0.04f, matKayu);
			AddBox(this, "AlasBawah", 0, 0, 0.06f, 1.30f, 0.45f, 0.04f, matKayu);
			AddBox(this, "SekatTengah", 0, 0, 0.78f, 1.22f, 0.43f, 0.04f, matKayu);
			AddBox(this, "SekatRak_1_2", 0, 0.01f, 1.40f, 1.22f, 0.40f, 0.035f, matKayu);
			AddBox(this, "SekatLaci_3_4", 0, -0.01f, 0.42f, 0.035f, 0.43f, 0.68f, matKayu);
			AddBox(this, "LaciAlasTengah", 0, 0, 0.42f, 1.22f, 0.43f, 0.03f, matDalam);

			foreach (float kx in new[] { -0.58f, 0.58f })
				foreach (float ky in new[] { 0.17f, -0.17f })
					AddBox(this, $"Kaki_{kx}_{ky}", kx, ky, 0.02f, 0.05f, 0.05f, 0.04f, matKayu);

			(float px, float sc)[] atas = { (-0.38f, 0.92f), (-0.15f, 0.78f), (0.15f, 1.00f), (0.38f, 0.82f) };
			for (int i = 0; i < atas.Length; i++)
				AddPiala(atas[i].px, 0, 1.42f, atas[i].sc, i % 2 == 0 ? matEmas : matPerak, matMarmer, $"Atas_{i}");

			(float px, float sc)[] bawah = { (-0.38f, 0.85f), (-0.15f, 1.02f), (0.15f, 0.80f), (0.38f, 0.92f) };
			for (int i = 0; i < bawah.Length; i++)
				AddPiala(bawah[i].px, 0, 0.80f, bawah[i].sc, i % 2 == 0 ? matPerak : matEmas, matMarmer, $"Bawah_{i}");
		}

		private void AddPiala(float px, float py, float pz, float s, Material matCup, Material matMarmer, string tag)
		{
			AddBox(this, $"PialaAlas_{tag}", px, py, pz + 0.035f * s, 0.11f * s, 0.11f * s, 0.07f * s, matMarmer);
			AddCylinder(this, $"PialaBatang_{tag}", px, py, pz + 0.115f * s, 0.022f * s, 0.10f * s, matCup, radialSegments: 14);
			AddCylinder(this, $"PialaCawan_{tag}", px, py, pz + 0.225f * s, 0.024f * s, 0.13f * s, matCup, radialSegments: 16, topRadius: 0.068f * s);
			AddBox(this, $"PialaKupingL_{tag}", px - 0.068f * s, py, pz + 0.235f * s, 0.024f * s, 0.015f * s, 0.085f * s, matCup);
			AddBox(this, $"PialaKupingR_{tag}", px + 0.068f * s, py, pz + 0.235f * s, 0.024f * s, 0.015f * s, 0.085f * s, matCup);
		}
	}
}
