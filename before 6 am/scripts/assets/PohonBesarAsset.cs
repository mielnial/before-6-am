using Godot;
using System;

namespace Before6AM.Assets
{
	[Tool]
	public partial class PohonBesarAsset : ProceduralAssetBase
	{
		protected override void BuildAsset()
		{
			var matBatang = MakeMat("BatangCokelatTua", 0.16f, 0.085f, 0.038f, 0.92f);
			var matDaunGelap = MakeMat("DaunDalam", 0.04f, 0.145f, 0.03f, 0.88f);
			var matDaunSedang = MakeMat("DaunTengah", 0.08f, 0.24f, 0.048f, 0.85f);
			var matDaunCerah = MakeMat("DaunPuncak", 0.17f, 0.35f, 0.065f, 0.82f);

			AddBranch("BatangBawah", BPos(0, 0, 0), BPos(0.04f, 0.02f, 1.35f), 0.42f, 0.30f, matBatang, 10);
			AddBranch("BatangAtas", BPos(0.04f, 0.02f, 1.30f), BPos(0, 0, 2.65f), 0.31f, 0.22f, matBatang, 10);

			for (int i = 0; i < 5; i++)
			{
				float ang = (i / 5.0f) * Mathf.Tau + 0.25f;
				float rx = Mathf.Cos(ang) * 0.75f;
				float ry = Mathf.Sin(ang) * 0.75f;
				AddBranch($"Akar_{i}", BPos(rx * 0.25f, ry * 0.25f, 0.55f), BPos(rx, ry, -0.02f), 0.18f, 0.06f, matBatang, 7);
			}

			var rng = new Random(314);
			float RandRange(float a, float b) => a + (float)rng.NextDouble() * (b - a);
			var tips = new System.Collections.Generic.List<Vector3>();

			for (int i = 0; i < 6; i++)
			{
				float ang = (i / 6.0f) * Mathf.Tau + RandRange(-0.15f, 0.15f);
				float zStart = 2.0f + (i % 2) * 0.35f;
				Vector3 pStart = new Vector3(Mathf.Cos(ang) * 0.12f, Mathf.Sin(ang) * 0.12f, zStart);
				float lenMain = RandRange(1.65f, 2.15f);
				Vector3 pMid = new Vector3(Mathf.Cos(ang) * lenMain, Mathf.Sin(ang) * lenMain, zStart + RandRange(0.95f, 1.35f));
				AddBranch($"CabangUtama_{i}", BPos(pStart.X, pStart.Y, pStart.Z), BPos(pMid.X, pMid.Y, pMid.Z), 0.16f, 0.09f, matBatang, 7);
				tips.Add(pMid);

				foreach (int side in new[] { -1, 1 })
				{
					float subAng = ang + side * RandRange(0.35f, 0.65f);
					float lenSub = RandRange(0.95f, 1.35f);
					Vector3 pEnd = new Vector3(pMid.X + Mathf.Cos(subAng) * lenSub, pMid.Y + Mathf.Sin(subAng) * lenSub, pMid.Z + RandRange(0.40f, 0.90f));
					AddBranch($"SubCabang_{i}_{side}", BPos(pMid.X, pMid.Y, pMid.Z), BPos(pEnd.X, pEnd.Y, pEnd.Z), 0.085f, 0.035f, matBatang, 6);
					tips.Add(pEnd);
				}
			}

			AddBranch("CabangPuncak", BPos(0, 0, 2.55f), BPos(0.05f, -0.05f, 4.45f), 0.15f, 0.05f, matBatang, 7);
			tips.Add(new Vector3(0.05f, -0.05f, 4.70f));
			tips.Add(new Vector3(0, 0, 5.20f));

			int idx = 0;
			foreach (var tip in tips)
			{
				for (int k = 0; k < 5; k++)
				{
					float lx = tip.X + RandRange(-0.75f, 0.75f);
					float ly = tip.Y + RandRange(-0.75f, 0.75f);
					float lz = tip.Z + RandRange(-0.25f, 0.55f);
					float rad = RandRange(0.42f, 0.74f);
					Material mat = lz < 3.55f ? matDaunGelap : (lz < 4.55f ? matDaunSedang : matDaunCerah);
					AddSphere(this, $"Daun_{idx++}", lx, ly, lz, rad, mat,
						sx: RandRange(0.95f, 1.25f), sy: RandRange(0.95f, 1.25f), sz: RandRange(0.62f, 0.85f),
						rings: 2, radialSegments: 5);
				}
			}
		}

		private void AddBranch(string name, Vector3 g0, Vector3 g1, float r0, float r1, Material mat, int segs)
		{
			Vector3 diff = g1 - g0;
			float len = diff.Length();
			if (len < 0.0001f) return;
			Vector3 mid = (g0 + g1) * 0.5f;
			Vector3 dir = diff / len;
			Vector3 up = Vector3.Up;
			Basis basis;
			if (Mathf.Abs(dir.Dot(up)) > 0.999f)
				basis = dir.Y > 0 ? Basis.Identity : new Basis(Vector3.Right, Mathf.Pi);
			else
			{
				Vector3 axis = up.Cross(dir).Normalized();
				float angle = Mathf.Acos(Mathf.Clamp(up.Dot(dir), -1f, 1f));
				basis = new Basis(axis, angle);
			}
			var mesh = new CylinderMesh
			{
				BottomRadius = r0,
				TopRadius = r1,
				Height = len,
				RadialSegments = segs,
				Rings = 1
			};
			AddChild(new MeshInstance3D
			{
				Name = "_Proc_" + name,
				Mesh = mesh,
				MaterialOverride = mat,
				Transform = new Transform3D(basis, mid)
			});
		}
	}
}
