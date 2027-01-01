using Godot;
using System;

namespace Before6AM.Assets
{
	[Tool]
	public partial class MejaTamuAsset : ProceduralAssetBase
	{
		protected override void BuildAsset()
		{
			var matKayu = MakeMat("KayuMejaTamu", 0.34f, 0.18f, 0.08f, 0.50f);
			AddBox(this, "PapanMejaTamu", 0, 0, 0.43f, 0.85f, 1.35f, 0.045f, matKayu);
			AddBox(this, "RakBawahMeja", 0, 0, 0.16f, 0.72f, 1.18f, 0.025f, matKayu);
			foreach (float kx in new[] { -0.36f, 0.36f })
				foreach (float ky in new[] { -0.58f, 0.58f })
					AddBox(this, $"KakiMejaTamu_{kx}_{ky}", kx, ky, 0.215f, 0.06f, 0.06f, 0.43f, matKayu);
		}
	}
}
