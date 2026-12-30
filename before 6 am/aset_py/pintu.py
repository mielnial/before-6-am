import bpy
import os

# 1. Bersihkan scene
bpy.ops.object.select_all(action='SELECT')
bpy.ops.object.delete()

# 2. Fungsi material
def buat_warna(nama, r, g, b, metallic=0.0, roughness=0.5, alpha=1.0):
    mat = bpy.data.materials.new(name=nama)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes["Principled BSDF"]
    bsdf.inputs["Base Color"].default_value = (r, g, b, 1)
    bsdf.inputs["Metallic"].default_value = metallic
    bsdf.inputs["Roughness"].default_value = roughness
    bsdf.inputs["Alpha"].default_value = alpha
    if alpha < 1.0:
        mat.blend_method = 'BLEND' if hasattr(mat, 'blend_method') else 'OPAQUE'
    return mat

def buat_box(nama, loc, dim, mat):
    bpy.ops.mesh.primitive_cube_add(size=1, location=loc)
    obj = bpy.context.active_object
    obj.name = nama
    obj.scale = dim
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    obj.data.materials.append(mat)
    return obj

mat_kayu_jati = buat_warna("KayuJatiMinimalis", 0.48, 0.20, 0.055, roughness=0.68)
mat_kayu_nat = buat_warna("NatKayuGelap", 0.18, 0.07, 0.02, roughness=0.78)
mat_kusen = buat_warna("KusenHitam", 0.08, 0.08, 0.09, metallic=0.35, roughness=0.45)
mat_kaca = buat_warna("KacaPintu", 0.60, 0.76, 0.82, metallic=0.1, roughness=0.08, alpha=0.28)
mat_logam = buat_warna("GagangStainless", 0.78, 0.79, 0.82, metallic=0.9, roughness=0.22)

# 3. Rangka daun pintu utama (lebar total daun 0.90 m, tinggi 2.00 m, tebal 0.05 m)
# Tiang kiri, tiang kanan, palang bawah, palang atas, dan pembatas kaca tengah
buat_box("StileKiri", (-0.405, 0, 1.00), (0.09, 0.05, 2.00), mat_kayu_jati)
buat_box("StileKanan", (0.405, 0, 1.00), (0.09, 0.05, 2.00), mat_kayu_jati)
buat_box("RailBawah", (0.0, 0, 0.08), (0.72, 0.05, 0.16), mat_kayu_jati)
buat_box("RailAtas", (0.0, 0, 1.94), (0.72, 0.05, 0.12), mat_kayu_jati)
buat_box("PembatasKaca", (0.135, 0, 1.02), (0.05, 0.05, 1.72), mat_kayu_jati)

# 4. Panel kayu kiri (X = -0.36..+0.11 -> pusat -0.125, lebar 0.47 m) dengan 3 kelompok garis nat horizontal
buat_box("IntiPanelKiri", (-0.125, 0, 1.02), (0.47, 0.036, 1.72), mat_kayu_nat)
# Susunan segmen papan depan & belakang (Z = 0.16..1.88) agar garis nat terlihat tegas di kedua sisi
segmen_z = [
    (0.16, 0.34),
    (0.35, 0.39), (0.40, 0.44), (0.45, 0.49), (0.50, 0.54),
    (0.55, 0.85),
    (0.86, 0.90), (0.91, 0.95), (0.96, 1.00), (1.01, 1.05),
    (1.06, 1.36),
    (1.37, 1.41), (1.42, 1.46), (1.47, 1.51), (1.52, 1.56),
    (1.57, 1.88),
]
for idx, (z0, z1) in enumerate(segmen_z):
    zc = (z0 + z1) * 0.5
    zh = z1 - z0
    buat_box(f"PanelSegmen_{idx}", (-0.125, 0, zc), (0.47, 0.048, zh), mat_kayu_jati)

# 5. Kaca vertikal panjang di sisi kanan pintu (X = +0.16..+0.36 -> pusat +0.26, lebar 0.20 m)
buat_box("KacaVertikalPintu", (0.26, 0, 1.02), (0.20, 0.016, 1.72), mat_kaca)

# 6. Gagang lever stainless + lubang kunci (depan & belakang di sisi kanan)
for y_sign, label in [(-1, "Depan"), (1, "Belakang")]:
    buat_box(f"PlatGagang_{label}", (0.405, y_sign * 0.028, 0.96), (0.035, 0.01, 0.035), mat_logam)
    buat_box(f"LeverGagang_{label}", (0.355, y_sign * 0.048, 0.96), (0.12, 0.018, 0.02), mat_logam)
    buat_box(f"LubangKunci_{label}", (0.405, y_sign * 0.028, 0.89), (0.03, 0.01, 0.045), mat_logam)

# 7. Auto-export ke GLB (daun pintu murni 0.90 x 2.00 m agar bisa dipakai 1 pintu maupun 2 pintu di dalam kusen hitam)
out_glb = r"D:\Belajar\Semester 3\KOMGRAF\TUBES2\before 6 am\assets\models\pintu.glb"
os.makedirs(os.path.dirname(out_glb), exist_ok=True)
bpy.ops.export_scene.gltf(filepath=out_glb, export_format='GLB')
print("Tersimpan:", out_glb)
