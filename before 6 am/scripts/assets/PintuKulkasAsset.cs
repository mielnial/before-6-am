using Godot;
using System;

namespace Before6AM.Assets
{
	[Tool]
	public partial class PintuKulkasAsset : ProceduralAssetBase
	{
		protected override void BuildAsset()
		{
			var matSteel = MakeMat("StainlessKulkas", 0.66f, 0.68f, 0.70f, 0.28f, 0.80f);
			var matHitam = MakeMat("HitamKulkas", 0.06f, 0.06f, 0.07f, 0.38f, 0.60f);
			AddBox(this, "DaunPintuKulkas", 0.35f, 0, 0, 0.70f, 0.05f, 1.0f, matSteel);
			AddBox(this, "HandleKulkas", 0.62f, -0.04f, 0, 0.025f, 0.03f, 0.28f, matHitam);
		}
	}
}
