using Godot;
using System;

namespace Before6AM.Assets
{
	[Tool]
	public partial class PintuKamarMandiAsset : ProceduralAssetBase
	{
		protected override void BuildAsset()
		{
			var matKayu = MakeMat("KayuJatiSolid", 0.48f, 0.20f, 0.055f, 0.68f);
			var matNat = MakeMat("NatKayuGelap", 0.18f, 0.07f, 0.02f, 0.78f);
			var matLogam = MakeMat("GagangStainless", 0.78f, 0.79f, 0.82f, 0.22f, 0.9f);

			AddBox(this, "StileKiri", -0.405f, 0, 1.00f, 0.09f, 0.05f, 2.00f, matKayu);
			AddBox(this, "StileKanan", 0.405f, 0, 1.00f, 0.09f, 0.05f, 2.00f, matKayu);
			AddBox(this, "RailBawah", 0, 0, 0.08f, 0.72f, 0.05f, 0.16f, matKayu);
			AddBox(this, "RailAtas", 0, 0, 1.94f, 0.72f, 0.05f, 0.12f, matKayu);
			AddBox(this, "IntiPanelTengah", 0, 0, 1.02f, 0.72f, 0.036f, 1.72f, matNat);

			(float z0, float z1)[] segmen = {
				(0.16f, 0.34f), (0.35f, 0.39f), (0.40f, 0.44f), (0.45f, 0.49f), (0.50f, 0.54f),
				(0.55f, 0.85f), (0.86f, 0.90f), (0.91f, 0.95f), (0.96f, 1.00f), (1.01f, 1.05f),
				(1.06f, 1.36f), (1.37f, 1.41f), (1.42f, 1.46f), (1.47f, 1.51f), (1.52f, 1.56f),
				(1.57f, 1.88f)
			};
			for (int i = 0; i < segmen.Length; i++)
			{
				float zc = (segmen[i].z0 + segmen[i].z1) * 0.5f;
				float zh = segmen[i].z1 - segmen[i].z0;
				AddBox(this, $"PanelSegmen_{i}", 0, 0, zc, 0.72f, 0.048f, zh, matKayu);
			}

			foreach (float ys in new[] { -1f, 1f })
			{
				string tag = ys < 0 ? "Depan" : "Belakang";
				AddBox(this, $"PlatGagang_{tag}", 0.405f, ys * 0.028f, 0.96f, 0.035f, 0.01f, 0.035f, matLogam);
				AddBox(this, $"LeverGagang_{tag}", 0.355f, ys * 0.048f, 0.96f, 0.12f, 0.018f, 0.02f, matLogam);
				AddBox(this, $"LubangKunci_{tag}", 0.405f, ys * 0.028f, 0.89f, 0.03f, 0.01f, 0.045f, matLogam);
			}
		}
	}
}
