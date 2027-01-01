using Godot;
using System;

namespace Before6AM.Assets
{
	[Tool]
	public partial class MejaAsset : ProceduralAssetBase
	{
		protected override void BuildAsset()
		{
			var matKayu = MakeMat("KayuMeja", 0.45f, 0.27f, 0.13f, 0.55f);
			var matKaki = MakeMat("KakiMeja", 0.30f, 0.17f, 0.08f, 0.65f);

			AddBox(this, "PapanMeja", 0f, 0f, 0.73f, 1.40f, 0.80f, 0.05f, matKayu);
			AddBox(this, "RangkaMeja", 0f, 0f, 0.68f, 1.24f, 0.64f, 0.06f, matKaki);

			(float kx, float ky)[] kaki = {
				(-0.60f, -0.30f), (0.60f, -0.30f),
				(-0.60f,  0.30f), (0.60f,  0.30f)
			};
			for (int i = 0; i < kaki.Length; i++)
				AddBox(this, $"KakiMeja_{i}", kaki[i].kx, kaki[i].ky, 0.35f, 0.07f, 0.07f, 0.70f, matKaki);
		}
	}
}
