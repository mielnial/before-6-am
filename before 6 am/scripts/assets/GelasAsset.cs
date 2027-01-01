using Godot;
using System;

namespace Before6AM.Assets
{
	[Tool]
	public partial class GelasAsset : ProceduralAssetBase
	{
		protected override void BuildAsset()
		{
			var mat = MakeMat("KacaGelasBening", 0.72f, 0.85f, 0.88f, 0.08f, 0.05f, 0.45f);
			AddCylinder(this, "Gelas", 0, 0, 0.065f, 0.042f, 0.13f, mat, radialSegments: 18);
		}
	}
}
