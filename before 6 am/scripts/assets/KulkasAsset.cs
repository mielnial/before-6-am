using Godot;
using System;

namespace Before6AM.Assets
{
	[Tool]
	public partial class KulkasAsset : ProceduralAssetBase
	{
		protected override void BuildAsset()
		{
			var matSteel = MakeMat("StainlessKulkas", 0.66f, 0.68f, 0.70f, 0.28f, 0.80f);
			var matDalam = MakeMat("DalamKulkas", 0.85f, 0.88f, 0.90f, 0.35f);

			AddBox(this, "KulkasBelakang", 0, 0.31f, 0.92f, 0.72f, 0.06f, 1.84f, matSteel);
			AddBox(this, "KulkasKiri", -0.33f, 0, 0.92f, 0.06f, 0.68f, 1.84f, matSteel);
			AddBox(this, "KulkasKanan", 0.33f, 0, 0.92f, 0.06f, 0.68f, 1.84f, matSteel);
			AddBox(this, "KulkasAtas", 0, 0, 1.81f, 0.72f, 0.68f, 0.06f, matSteel);
			AddBox(this, "KulkasBawah", 0, 0, 0.04f, 0.72f, 0.68f, 0.08f, matSteel);
			AddBox(this, "KulkasSekatFreezer", 0, 0.02f, 1.25f, 0.64f, 0.60f, 0.05f, matDalam);
			AddBox(this, "KulkasRakDalam", 0, 0.04f, 0.70f, 0.62f, 0.54f, 0.02f, matDalam);
		}
	}
}
