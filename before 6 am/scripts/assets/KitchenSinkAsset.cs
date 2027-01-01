using Godot;
using System;

namespace Before6AM.Assets
{
	[Tool]
	public partial class KitchenSinkAsset : ProceduralAssetBase
	{
		protected override void BuildAsset()
		{
			var matKayu = MakeMat("KayuDapur", 0.45f, 0.26f, 0.13f, 0.52f);
			var matGelap = MakeMat("KayuDapurGelap", 0.30f, 0.16f, 0.07f, 0.62f);
			var matTop = MakeMat("GranitAbuDapur", 0.65f, 0.66f, 0.65f, 0.35f);
			var matSteel = MakeMat("StainlessSteel", 0.68f, 0.70f, 0.72f, 0.25f, 0.85f);
			var matToples = MakeMat("ToplesBumbu", 0.75f, 0.68f, 0.52f, 0.45f);

			AddBox(this, "SinkBelakang", 0.20f, 0.28f, 0.42f, 1.75f, 0.05f, 0.84f, matGelap);
			AddBox(this, "SinkSisiKiri", -0.65f, 0, 0.42f, 0.05f, 0.62f, 0.84f, matKayu);
			AddBox(this, "SinkSisiKanan", 1.05f, 0, 0.42f, 0.05f, 0.62f, 0.84f, matKayu);
			AddBox(this, "SinkAlas", 0.20f, 0, 0.04f, 1.75f, 0.62f, 0.08f, matKayu);
			foreach (float sx in new[] { -0.23f, 0.20f, 0.63f })
				AddBox(this, $"SinkSekat_{sx}", sx, 0.02f, 0.42f, 0.03f, 0.56f, 0.76f, matGelap);
			AddBox(this, "TopGranitSink", 0.20f, 0, 0.86f, 1.79f, 0.65f, 0.045f, matTop);
			AddBox(this, "BakCuci", 0.20f, -0.02f, 0.885f, 0.68f, 0.42f, 0.015f, matSteel);
			AddCylinder(this, "TiangKeranDapur", 0.20f, 0.22f, 1.00f, 0.016f, 0.24f, matSteel);
			AddCylinder(this, "LeherKeranDapur", 0.20f, 0.13f, 1.11f, 0.013f, 0.18f, matSteel, rxDeg: 90f);
			AddBox(this, "TalenanSandar", 0.76f, 0.22f, 1.04f, 0.24f, 0.03f, 0.32f, matKayu);
			AddCylinder(this, "SabunCuci", -0.25f, 0.18f, 0.95f, 0.032f, 0.14f, matToples);

			AddBox(this, "RakSisiKiri", -1.16f, 0.02f, 0.52f, 0.03f, 0.48f, 1.04f, matGelap);
			AddBox(this, "RakSisiKanan", -0.74f, 0.02f, 0.52f, 0.03f, 0.48f, 1.04f, matGelap);
			foreach (float rz in new[] { 0.12f, 0.45f, 0.76f, 1.02f })
				AddBox(this, $"PapanRakBumbu_{rz}", -0.95f, 0.02f, rz, 0.42f, 0.46f, 0.025f, matKayu);
			foreach (float tx in new[] { -1.02f, -0.88f })
				foreach (float tz in new[] { 0.83f, 1.09f })
					AddCylinder(this, $"Toples_{tx}_{tz}", tx, 0.02f, tz, 0.042f, 0.12f, matToples);
		}
	}
}
