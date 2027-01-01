using Godot;
using System;

namespace Before6AM.Assets
{
	[Tool]
	public partial class PiringAsset : ProceduralAssetBase
	{
		protected override void BuildAsset()
		{
			var mat = MakeMat("KeramikPutihPiring", 0.92f, 0.92f, 0.90f, 0.18f);
			AddCylinder(this, "Piring", 0, 0, 0.011f, 0.09f, 0.022f, mat, radialSegments: 24, topRadius: 0.135f);
		}
	}
}
