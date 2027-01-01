using Godot;
using System;

namespace Before6AM.Assets
{
	[Tool]
	public partial class LaciAsset : ProceduralAssetBase
	{
		protected override void BuildAsset()
		{
			var matMuka = MakeMat("MukaLaciKayu", 0.47f, 0.28f, 0.14f, 0.50f);
			var matKotak = MakeMat("KotakDalamLaci", 0.30f, 0.16f, 0.07f, 0.65f);
			var matHandle = MakeMat("HandleLaciHitam", 0.06f, 0.06f, 0.07f, 0.35f, 0.75f);

			AddBox(this, "MukaLaci", 0, 0, 0, 0.54f, 0.03f, 0.24f, matMuka);
			AddBox(this, "KotakLaci", 0, 0.20f, -0.01f, 0.48f, 0.36f, 0.19f, matKotak);
			AddBox(this, "HandleLaci", 0, -0.025f, 0.02f, 0.14f, 0.02f, 0.022f, matHandle);
		}
	}
}
