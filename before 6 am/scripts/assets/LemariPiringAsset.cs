using Godot;
using System;

namespace Before6AM.Assets
{
	[Tool]
	public partial class LemariPiringAsset : ProceduralAssetBase
	{
		protected override void BuildAsset()
		{
			var matKayu = MakeMat("KayuLemariPiring", 0.45f, 0.26f, 0.13f, 0.52f);
			var matDalam = MakeMat("KayuDalamPiring", 0.30f, 0.16f, 0.07f, 0.65f);
			var matHandle = MakeMat("HandleHitamPiring", 0.06f, 0.06f, 0.07f, 0.35f, 0.7f);
			var matPiring = MakeMat("KeramikPutihPiring", 0.92f, 0.92f, 0.90f, 0.18f);
			var matMangkuk = MakeMat("KeramikKremMangkuk", 0.82f, 0.78f, 0.70f, 0.22f);
			var matGelas = MakeMat("KacaGelasBening", 0.72f, 0.85f, 0.88f, 0.08f, 0.05f, 0.45f);
			var matBotolHijau = MakeMat("BotolKacaHijau", 0.14f, 0.45f, 0.22f, 0.12f, 0f, 0.72f);
			var matBotolAmber = MakeMat("BotolKacaAmber", 0.55f, 0.26f, 0.06f, 0.14f, 0f, 0.78f);
			var matKue = MakeMat("IsiToplesKue", 0.76f, 0.58f, 0.34f, 0.75f);
			var matTisu = MakeMat("KertasTisu", 0.96f, 0.96f, 0.94f, 0.9f);

			AddBox(this, "BufetBelakang", 0, 0.22f, 0.43f, 2.20f, 0.06f, 0.82f, matDalam);
			AddBox(this, "BufetSisiKiri", -1.07f, 0, 0.43f, 0.06f, 0.50f, 0.82f, matKayu);
			AddBox(this, "BufetSisiKanan", 1.07f, 0, 0.43f, 0.06f, 0.50f, 0.82f, matKayu);
			AddBox(this, "BufetAlas", 0, 0, 0.04f, 2.20f, 0.50f, 0.08f, matKayu);
			AddBox(this, "BufetSekatLaci", 0, 0, 0.625f, 2.16f, 0.48f, 0.03f, matKayu);
			foreach (float sx in new[] { -0.55f, 0.0f, 0.55f })
				AddBox(this, $"SekatDalamBufet_{sx}", sx, 0.02f, 0.44f, 0.03f, 0.44f, 0.76f, matDalam);
			AddBox(this, "TopMejaBufet", 0, -0.01f, 0.86f, 2.24f, 0.54f, 0.04f, matKayu);

			AddBox(this, "BelakangRakAtas", 0, 0.21f, 1.56f, 2.16f, 0.03f, 1.38f, matDalam);
			AddBox(this, "SisiKiriAtas", -1.06f, 0.03f, 1.56f, 0.04f, 0.38f, 1.38f, matKayu);
			AddBox(this, "SisiKananAtas", 1.06f, 0.03f, 1.56f, 0.04f, 0.38f, 1.38f, matKayu);
			AddBox(this, "SekatTengahAtas", 0, 0.03f, 1.56f, 0.035f, 0.36f, 1.34f, matKayu);
			AddBox(this, "MahkotaAtas", 0, 0.03f, 2.25f, 2.22f, 0.42f, 0.05f, matKayu);
			foreach (float rz in new[] { 1.32f, 1.78f })
				AddBox(this, $"PapanRakPiring_{rz}", 0, 0.03f, rz, 2.08f, 0.36f, 0.03f, matKayu);

			(float tx, float tr, float th)[] toples = {
				(-0.82f, 0.075f, 0.20f), (-0.62f, 0.065f, 0.17f), (-0.43f, 0.08f, 0.22f), (-0.23f, 0.06f, 0.15f)
			};
			for (int i = 0; i < toples.Length; i++)
			{
				var t = toples[i];
				AddCylinder(this, $"ToplesKaca_{i}", t.tx, 0.02f, 1.795f + t.th * 0.5f, t.tr, t.th, matGelas);
				AddCylinder(this, $"ToplesIsi_{i}", t.tx, 0.02f, 1.795f + t.th * 0.36f, t.tr * 0.84f, t.th * 0.68f, matKue);
				AddCylinder(this, $"ToplesTutup_{i}", t.tx, 0.02f, 1.795f + t.th + 0.014f, t.tr * 1.04f, 0.028f, i % 2 == 0 ? matKayu : matHandle);
			}

			(float bx, float bh, Material m)[] botol = {
				(0.24f, 0.26f, matBotolHijau), (0.38f, 0.22f, matBotolAmber),
				(0.52f, 0.28f, matBotolHijau), (0.68f, 0.24f, matBotolAmber), (0.83f, 0.20f, matBotolHijau)
			};
			for (int i = 0; i < botol.Length; i++)
			{
				var b = botol[i];
				AddCylinder(this, $"BotolBadan_{i}", b.bx, 0.03f, 1.795f + b.bh * 0.38f, 0.042f, b.bh * 0.76f, b.m);
				AddCylinder(this, $"BotolLeher_{i}", b.bx, 0.03f, 1.795f + b.bh * 0.86f, 0.016f, b.bh * 0.24f, b.m);
				AddCylinder(this, $"BotolTutup_{i}", b.bx, 0.03f, 1.795f + b.bh + 0.01f, 0.018f, 0.02f, matHandle);
			}

			AddBox(this, "NampanTeh", -0.54f, 0.02f, 1.347f, 0.76f, 0.26f, 0.024f, matKayu);
			AddCylinder(this, "TekoTehBadan", -0.70f, 0.02f, 1.435f, 0.085f, 0.15f, matPiring);
			AddCylinder(this, "TekoTehTutup", -0.70f, 0.02f, 1.52f, 0.052f, 0.025f, matPiring);
			AddCylinder(this, "TekoTehKnop", -0.70f, 0.02f, 1.54f, 0.016f, 0.02f, matHandle);
			AddBox(this, "TekoTehGagang", -0.80f, 0.02f, 1.44f, 0.04f, 0.02f, 0.09f, matPiring);
			AddBox(this, "TekoTehMoncong", -0.60f, 0.02f, 1.45f, 0.06f, 0.025f, 0.035f, matPiring);
			(float cx, float cy)[] cangkir = { (-0.46f, -0.04f), (-0.32f, -0.04f), (-0.39f, 0.06f) };
			for (int i = 0; i < cangkir.Length; i++)
				AddCylinder(this, $"CangkirTeh_{i}", cangkir[i].cx, cangkir[i].cy, 1.395f, 0.038f, 0.072f, matPiring);

			for (int s = 0; s < 4; s++)
				AddCylinder(this, $"MangkukSup_{s}", 0.34f, 0.02f, 1.362f + s * 0.032f, 0.115f, 0.052f, matMangkuk);
			for (int s = 0; s < 5; s++)
				AddCylinder(this, $"PiringSaji_{s}", 0.74f, 0.02f, 1.347f + s * 0.022f, 0.14f, 0.018f, matPiring);

			float[] basiX = { -0.72f, -0.34f };
			for (int i = 0; i < basiX.Length; i++)
			{
				AddCylinder(this, $"BasiSaji_{i}", basiX[i], 0.02f, 0.945f, 0.125f, 0.13f, matPiring);
				AddCylinder(this, $"BasiTutup_{i}", basiX[i], 0.02f, 1.02f, 0.13f, 0.025f, matMangkuk);
				AddCylinder(this, $"BasiKnop_{i}", basiX[i], 0.02f, 1.045f, 0.02f, 0.025f, matHandle);
			}

			AddBox(this, "KotakTisu", 0.36f, 0.02f, 0.925f, 0.24f, 0.13f, 0.09f, matKayu);
			AddBox(this, "HelaiTisu", 0.36f, 0.02f, 0.985f, 0.09f, 0.02f, 0.04f, matTisu);
			AddCylinder(this, "TempatSendok", 0.74f, 0.02f, 0.955f, 0.065f, 0.15f, matMangkuk);
			(float sx, float sy)[] sendok = { (0.72f, 0.01f), (0.75f, 0.03f), (0.76f, -0.01f), (0.73f, 0.04f) };
			for (int i = 0; i < sendok.Length; i++)
				AddCylinder(this, $"GagangSendok_{i}", sendok[i].sx, sendok[i].sy, 1.04f, 0.008f, 0.14f, matHandle);
		}
	}
}
