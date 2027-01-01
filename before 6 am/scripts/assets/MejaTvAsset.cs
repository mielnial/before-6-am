using Godot;
using System;

namespace Before6AM.Assets
{
	[Tool]
	public partial class MejaTvAsset : ProceduralAssetBase
	{
		protected override void BuildAsset()
		{
			var matKayu = MakeMat("KayuBufetTV", 0.32f, 0.16f, 0.07f, 0.5f);
			var matGelap = MakeMat("KayuGelapTV", 0.14f, 0.08f, 0.04f, 0.6f);

			AddBox(this, "BelakangBufet", 0, 0.21f, 0.39f, 1.60f, 0.04f, 0.44f, matGelap);
			AddBox(this, "AtasBufet", 0, 0, 0.59f, 1.60f, 0.46f, 0.04f, matKayu);
			AddBox(this, "BawahBufet", 0, 0, 0.19f, 1.60f, 0.46f, 0.04f, matKayu);
			AddBox(this, "SisiKiriBufet", -0.78f, 0, 0.39f, 0.04f, 0.46f, 0.44f, matKayu);
			AddBox(this, "SisiKananBufet", 0.78f, 0, 0.39f, 0.04f, 0.46f, 0.44f, matKayu);
			AddBox(this, "SekatKiriBufet", -0.26f, 0, 0.39f, 0.03f, 0.42f, 0.38f, matGelap);
			AddBox(this, "SekatKananBufet", 0.26f, 0, 0.39f, 0.03f, 0.42f, 0.38f, matGelap);
			AddBox(this, "RakTengahVCD", 0, 0, 0.38f, 0.50f, 0.42f, 0.03f, matKayu);
			foreach (float kx in new[] { -0.72f, 0.72f })
				foreach (float ky in new[] { 0.18f, -0.18f })
					AddCylinder(this, $"KakiBufet_{kx}_{ky}", kx, ky, 0.09f, 0.024f, 0.18f, matKayu, radialSegments: 12);
		}
	}
}
