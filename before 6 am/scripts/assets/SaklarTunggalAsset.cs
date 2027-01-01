using Godot;
using System;

namespace Before6AM.Assets
{
	[Tool]
	public partial class SaklarTunggalAsset : ProceduralAssetBase
	{
		protected override void BuildAsset()
		{
			var matFrame = MakeMat("FrameSaklar", 0.10f, 0.10f, 0.11f, 0.35f, 0.3f);
			var matTombol = MakeMat("TombolSaklar", 0.86f, 0.85f, 0.82f, 0.35f);
			var matAksen = MakeMat("AksenKuningan", 0.72f, 0.56f, 0.20f, 0.3f, 0.8f);

			AddBox(this, "PlatSaklar", 0, -0.014f, 0, 0.12f, 0.028f, 0.14f, matFrame);
			AddBox(this, "Tombol_Lampu", 0, -0.029f, 0, 0.070f, 0.018f, 0.085f, matTombol);
			AddBox(this, "GarisIndikator", 0, -0.039f, 0.025f, 0.040f, 0.004f, 0.006f, matAksen);
		}
	}
}
