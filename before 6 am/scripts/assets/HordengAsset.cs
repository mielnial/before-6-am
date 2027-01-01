using Godot;
using System;

namespace Before6AM.Assets
{
	[Tool]
	public partial class HordengAsset : ProceduralAssetBase
	{
		protected override void BuildAsset()
		{
			var matKain = MakeMat("KainHordengPutih", 0.84f, 0.83f, 0.80f, 0.86f);
			var matKainLipat = MakeMat("KainHordengPutihLipat", 0.75f, 0.74f, 0.71f, 0.90f);
			var matRel = MakeMat("RelHordengGunmetal", 0.10f, 0.10f, 0.11f, 0.38f, 0.65f);

			AddCylinder(this, "RelHordeng", 0, 0, 0, 0.014f, 1.12f, matRel, ryDeg: 90f, radialSegments: 14);
			AddSphere(this, "Finial_Kiri", -0.56f, 0, 0, 0.022f, matRel);
			AddSphere(this, "Finial_Kanan", 0.56f, 0, 0, 0.022f, matRel);
			AddBox(this, "Bracket_Kiri", -0.46f, 0.025f, 0, 0.02f, 0.05f, 0.025f, matRel);
			AddBox(this, "Bracket_Kanan", 0.46f, 0.025f, 0, 0.02f, 0.05f, 0.025f, matRel);

			BuildPanel("PanelKiri", -0.51f, -0.01f, -0.51f, matKain, matKainLipat, matRel);
			BuildPanel("PanelKanan", 0.01f, 0.51f, 0.51f, matKain, matKainLipat, matRel);
		}

		private void BuildPanel(string name, float xStart, float xEnd, float pivotX, Material matKain, Material matLipat, Material matRel)
		{
			var panel = new Node3D { Name = name, Position = BPos(pivotX, 0, 0) };
			AddChild(panel);
			int count = 8;
			float step = (xEnd - xStart) / count;
			for (int i = 0; i < count; i++)
			{
				float px = (xStart + (i + 0.5f) * step) - pivotX;
				float depthOffset = (i % 2 == 0) ? -0.012f : 0.012f;
				AddCylinder(panel, $"Lipat_{i}", px, depthOffset, -0.51f, step * 0.62f, 0.98f,
					(i % 2 == 0) ? matKain : matLipat, sx: 1f, sy: 0.75f, sz: 1f, radialSegments: 12);
				AddTorus(panel, $"Ring_{i}", px, 0, -0.005f, 0.019f, 0.004f, matRel, ryDeg: 90f);
			}
		}
	}
}
