using Godot;
using System;

namespace Before6AM.Assets
{
	[Tool]
	public partial class ShowerBoxAsset : ProceduralAssetBase
	{
		protected override void BuildAsset()
		{
			var matKeramik = MakeMat("KeramikShower", 0.25f, 0.29f, 0.33f, 0.55f);
			var matFrame = MakeMat("FrameHitamShower", 0.04f, 0.04f, 0.05f, 0.35f, 0.7f);
			var matKaca = MakeMat("KacaShower", 0.65f, 0.78f, 0.82f, 0.08f, 0.05f, 0.25f);
			var matBotol = MakeMat("BotolSabun", 0.14f, 0.10f, 0.07f, 0.3f);

			AddBox(this, "LantaiShower", 0, 0, 0.025f, 1.05f, 1.35f, 0.05f, matKeramik);
			AddBox(this, "DindingKeramikKiri", -0.51f, 0, 1.15f, 0.02f, 1.35f, 2.30f, matKeramik);
			AddBox(this, "DindingKeramikBelakang", 0, 0.66f, 1.15f, 1.05f, 0.02f, 2.30f, matKeramik);

			AddBox(this, "TiangSudutDepanKanan", 0.51f, -0.66f, 1.10f, 0.04f, 0.04f, 2.20f, matFrame);
			AddBox(this, "TiangSudutBelakangKanan", 0.51f, 0.64f, 1.10f, 0.04f, 0.04f, 2.20f, matFrame);
			AddBox(this, "TiangSudutDepanKiri", -0.49f, -0.66f, 1.10f, 0.04f, 0.04f, 2.20f, matFrame);
			AddBox(this, "FrameAtasDepan", 0.01f, -0.66f, 2.18f, 1.04f, 0.04f, 0.04f, matFrame);
			AddBox(this, "FrameBawahDepan", 0.01f, -0.66f, 0.06f, 1.04f, 0.04f, 0.04f, matFrame);
			AddBox(this, "FrameAtasKanan", 0.51f, -0.01f, 2.18f, 0.04f, 1.34f, 0.04f, matFrame);
			AddBox(this, "FrameBawahKanan", 0.51f, -0.01f, 0.06f, 0.04f, 1.34f, 0.04f, matFrame);

			AddBox(this, "KacaDepan", 0.01f, -0.66f, 1.12f, 0.96f, 0.012f, 2.08f, matKaca);
			AddBox(this, "KacaKanan", 0.51f, -0.01f, 1.12f, 0.012f, 1.26f, 2.08f, matKaca);
			AddBox(this, "HandlePintu", 0.47f, -0.45f, 1.08f, 0.06f, 0.025f, 0.28f, matFrame);

			AddCylinder(this, "PipaShowerVertikal", -0.46f, 0, 1.55f, 0.014f, 1.10f, matFrame);
			AddCylinder(this, "LenganShowerAtas", -0.34f, 0, 2.08f, 0.012f, 0.26f, matFrame, ryDeg: 90f);
			AddCylinder(this, "KepalaRainShower", -0.22f, 0, 2.05f, 0.12f, 0.02f, matFrame);
			AddBox(this, "MixerKeran", -0.47f, 0, 1.00f, 0.05f, 0.18f, 0.04f, matFrame);
			AddBox(this, "RakSabun", -0.42f, 0.35f, 1.05f, 0.14f, 0.24f, 0.02f, matFrame);
			AddCylinder(this, "BotolSabun_1", -0.42f, 0.30f, 1.14f, 0.025f, 0.16f, matBotol);
			AddCylinder(this, "BotolSabun_2", -0.42f, 0.40f, 1.13f, 0.025f, 0.14f, matBotol);
		}
	}
}
