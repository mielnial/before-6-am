using Godot;
using System;

namespace Before6AM.Assets
{
	[Tool]
	public partial class TvRetroAsset : ProceduralAssetBase
	{
		protected override void BuildAsset()
		{
			var matBody = MakeMat("BodyTVRetro", 0.12f, 0.11f, 0.10f, 0.45f);
			var matLayar = MakeMat("LayarTVKaca", 0.18f, 0.22f, 0.21f, 0.15f, 0.15f);
			var matMetal = MakeMat("MetalAntena", 0.65f, 0.67f, 0.70f, 0.25f, 0.85f);
			var matGelap = MakeMat("PanelGelapTV", 0.07f, 0.07f, 0.07f, 0.5f);

			AddBox(this, "BodyTV", 0, 0, 0.24f, 0.66f, 0.40f, 0.48f, matBody);
			AddBox(this, "LayarTV", -0.06f, -0.205f, 0.25f, 0.44f, 0.02f, 0.36f, matLayar);
			AddBox(this, "PanelTombolTV", 0.23f, -0.205f, 0.25f, 0.10f, 0.02f, 0.36f, matGelap);
			AddCylinder(this, "AntenaKiri", -0.12f, 0, 0.63f, 0.006f, 0.36f, matMetal, ryDeg: -28f, radialSegments: 12);
			AddCylinder(this, "AntenaKanan", 0.12f, 0, 0.63f, 0.006f, 0.36f, matMetal, ryDeg: 28f, radialSegments: 12);
		}
	}
}
