using Godot;
using System;

namespace Before6AM.Assets
{
	[Tool]
	public partial class WastafelCerminAsset : ProceduralAssetBase
	{
		protected override void BuildAsset()
		{
			var matKayu = MakeMat("KayuWastafel", 0.28f, 0.16f, 0.08f, 0.55f);
			var matTop = MakeMat("TopBatuWastafel", 0.72f, 0.70f, 0.67f, 0.35f);
			var matSink = MakeMat("WastafelPutih", 0.90f, 0.90f, 0.89f, 0.2f);
			var matHitam = MakeMat("HitamWastafel", 0.06f, 0.06f, 0.07f, 0.35f, 0.7f);
			var matCermin = MakeMat("KacaCerminPolos", 0.62f, 0.68f, 0.72f, 0.08f, 0.92f);
			var matBotol = MakeMat("BotolLotion", 0.18f, 0.14f, 0.10f, 0.35f);
			var matKeset = MakeMat("KesetKamarMandi", 0.68f, 0.66f, 0.62f, 0.95f);

			AddBox(this, "KabinetWastafel", 0, 0, 0.52f, 1.02f, 0.48f, 0.46f, matKayu);
			AddBox(this, "CelahLaci", 0, -0.242f, 0.52f, 0.98f, 0.01f, 0.015f, matHitam);
			AddBox(this, "TopBatu", 0, 0, 0.77f, 1.06f, 0.52f, 0.045f, matTop);
			AddBox(this, "BaskomWastafel", 0, -0.02f, 0.795f, 0.52f, 0.34f, 0.02f, matSink);
			AddCylinder(this, "TiangKeran", 0, 0.19f, 0.86f, 0.016f, 0.14f, matHitam);
			AddCylinder(this, "UjungKeran", 0, 0.12f, 0.92f, 0.012f, 0.14f, matHitam, rxDeg: 90f);
			AddCylinder(this, "BotolSabunKiri", -0.38f, 0.06f, 0.86f, 0.032f, 0.14f, matBotol);
			AddCylinder(this, "BotolSabunKanan_1", 0.36f, 0.08f, 0.86f, 0.032f, 0.14f, matBotol);
			AddCylinder(this, "BotolSabunKanan_2", 0.43f, -0.04f, 0.84f, 0.026f, 0.10f, matTop);
			AddBox(this, "BingkaiCermin", 0, 0.23f, 1.50f, 0.82f, 0.03f, 1.02f, matHitam);
			AddBox(this, "KacaCermin", 0, 0.212f, 1.50f, 0.76f, 0.015f, 0.96f, matCermin);
			AddBox(this, "KesetLantaiKM", 0, -0.58f, 0.012f, 0.76f, 0.48f, 0.024f, matKeset);
		}
	}
}
