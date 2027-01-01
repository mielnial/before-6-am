using Godot;
using System;

namespace Before6AM.Assets
{
	[Tool]
	public abstract partial class ProceduralAssetBase : Node3D
	{
		// Matriks konversi koordinat Blender (X, Y, Z_up) -> glTF/Godot (X, Z_up, -Y)
		private static readonly Basis BlenderToGodot = new Basis(
			new Vector3(1, 0, 0),
			new Vector3(0, 0, -1),
			new Vector3(0, 1, 0)
		);

		public override void _Ready()
		{
			Rebuild();
		}

		public void Rebuild()
		{
			foreach (Node child in GetChildren())
			{
				if (child.Name.ToString().StartsWith("_Proc") || child.Name == "PanelKiri" || child.Name == "PanelKanan")
				{
					RemoveChild(child);
					child.QueueFree();
				}
			}
			BuildAsset();
		}

		protected abstract void BuildAsset();

		private static float LinearToSrgb(float c)
		{
			c = Mathf.Clamp(c, 0f, 1f);
			return c <= 0.0031308f ? 12.92f * c : 1.055f * Mathf.Pow(c, 1f / 2.4f) - 0.055f;
		}

		protected static StandardMaterial3D MakeMat(
			string name, float r, float g, float b,
			float roughness = 0.5f, float metallic = 0.0f, float alpha = 1.0f, bool doubleSided = false)
		{
			var mat = new StandardMaterial3D
			{
				ResourceName = name,
				AlbedoColor = new Color(LinearToSrgb(r), LinearToSrgb(g), LinearToSrgb(b), alpha),
				Roughness = roughness,
				Metallic = metallic,
			};
			if (alpha < 1.0f)
			{
				mat.Transparency = BaseMaterial3D.TransparencyEnum.Alpha;
			}
			if (doubleSided)
			{
				mat.CullMode = BaseMaterial3D.CullModeEnum.Disabled;
			}
			return mat;
		}

		protected static Vector3 BPos(float bx, float by, float bz) => new Vector3(bx, bz, -by);

		protected static Vector3 BScale(float sx, float sy, float sz) => new Vector3(sx, sz, sy);

		protected static Basis BRotDeg(float rxDeg, float ryDeg, float rzDeg)
		{
			if (Mathf.IsZeroApprox(rxDeg) && Mathf.IsZeroApprox(ryDeg) && Mathf.IsZeroApprox(rzDeg))
				return Basis.Identity;

			var rx = new Basis(Vector3.Right, Mathf.DegToRad(rxDeg));
			var ry = new Basis(Vector3.Up, Mathf.DegToRad(ryDeg));
			var rz = new Basis(Vector3.Back, Mathf.DegToRad(rzDeg));
			Basis rb = rz * ry * rx;
			return BlenderToGodot * rb * BlenderToGodot.Transposed();
		}

		protected MeshInstance3D AddBox(
			Node3D parent, string name,
			float bx, float by, float bz,
			float sx, float sy, float sz,
			Material mat,
			float rxDeg = 0f, float ryDeg = 0f, float rzDeg = 0f)
		{
			var mesh = new BoxMesh { Size = BScale(sx, sy, sz) };
			var mi = new MeshInstance3D
			{
				Name = "_Proc_" + name,
				Mesh = mesh,
				MaterialOverride = mat,
				Transform = new Transform3D(BRotDeg(rxDeg, ryDeg, rzDeg), BPos(bx, by, bz))
			};
			parent.AddChild(mi);
			return mi;
		}

		protected MeshInstance3D AddCylinder(
			Node3D parent, string name,
			float bx, float by, float bz,
			float radius, float height,
			Material mat,
			float sx = 1f, float sy = 1f, float sz = 1f,
			float rxDeg = 0f, float ryDeg = 0f, float rzDeg = 0f,
			int radialSegments = 16,
			float topRadius = -1f)
		{
			var mesh = new CylinderMesh
			{
				BottomRadius = radius,
				TopRadius = topRadius >= 0f ? topRadius : radius,
				Height = height,
				RadialSegments = radialSegments,
				Rings = 1
			};
			Basis b = BRotDeg(rxDeg, ryDeg, rzDeg).Scaled(BScale(sx, sy, sz));
			var mi = new MeshInstance3D
			{
				Name = "_Proc_" + name,
				Mesh = mesh,
				MaterialOverride = mat,
				Transform = new Transform3D(b, BPos(bx, by, bz))
			};
			parent.AddChild(mi);
			return mi;
		}

		protected MeshInstance3D AddSphere(
			Node3D parent, string name,
			float bx, float by, float bz,
			float radius, Material mat,
			float sx = 1f, float sy = 1f, float sz = 1f,
			int rings = 8, int radialSegments = 12)
		{
			var mesh = new SphereMesh
			{
				Radius = radius,
				Height = radius * 2f,
				Rings = rings,
				RadialSegments = radialSegments
			};
			Basis b = Basis.Identity.Scaled(BScale(sx, sy, sz));
			var mi = new MeshInstance3D
			{
				Name = "_Proc_" + name,
				Mesh = mesh,
				MaterialOverride = mat,
				Transform = new Transform3D(b, BPos(bx, by, bz))
			};
			parent.AddChild(mi);
			return mi;
		}

		protected MeshInstance3D AddTorus(
			Node3D parent, string name,
			float bx, float by, float bz,
			float majorRadius, float minorRadius,
			Material mat,
			float rxDeg = 0f, float ryDeg = 0f, float rzDeg = 0f)
		{
			var mesh = new TorusMesh
			{
				InnerRadius = Mathf.Max(0.001f, majorRadius - minorRadius),
				OuterRadius = majorRadius + minorRadius,
				Rings = 16,
				RingSegments = 8
			};
			var mi = new MeshInstance3D
			{
				Name = "_Proc_" + name,
				Mesh = mesh,
				MaterialOverride = mat,
				Transform = new Transform3D(BRotDeg(rxDeg, ryDeg, rzDeg), BPos(bx, by, bz))
			};
			parent.AddChild(mi);
			return mi;
		}
	}
}
