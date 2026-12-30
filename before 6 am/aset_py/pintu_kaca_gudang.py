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

mat_frame = buat_warna("AluminiumHitam", 0.08, 0.08, 0.09, metallic=0.45, roughness=0.42)
mat_kaca = buat_warna("KacaGudang", 0.55, 0.72, 0.78, metallic=0.1, roughness=0.08, alpha=0.28)
mat_handle = buat_warna("HandleHitam", 0.05, 0.05, 0.06, metallic=0.6, roughness=0.35)

# 3. Kusen luar hitam (untuk bukaan lebar 1.0 m x tinggi 2.2 m)
buat_box("KusenKiri", (-0.47, 0, 1.10), (0.06, 0.14, 2.20), mat_frame)
buat_box("KusenKanan", (0.47, 0, 1.10), (0.06, 0.14, 2.20), mat_frame)
buat_box("KusenAtas", (0.0, 0, 2.17), (1.00, 0.14, 0.06), mat_frame)

# 4. Rangka daun pintu kaca aluminium hitam
buat_box("StileKiri", (-0.405, 0, 1.07), (0.07, 0.05, 2.14), mat_frame)
buat_box("StileKanan", (0.405, 0, 1.07), (0.07, 0.05, 2.14), mat_frame)
buat_box("RailBawah", (0.0, 0, 0.06), (0.74, 0.05, 0.12), mat_frame)
buat_box("RailAtas", (0.0, 0, 2.10), (0.74, 0.05, 0.08), mat_frame)

# 5. Panel kaca penuh di tengah
buat_box("KacaPenuh", (0.0, 0, 1.09), (0.74, 0.02, 1.94), mat_kaca)

# 6. Gagang tarik vertikal (depan & belakang)
for y_sign, label in [(-1, "Depan"), (1, "Belakang")]:
    buat_box(f"GagangTarik_{label}", (0.31, y_sign * 0.045, 1.05), (0.03, 0.04, 0.28), mat_handle)

# 7. Auto-export ke GLB
out_glb = r"D:\Belajar\Semester 3\KOMGRAF\TUBES2\before 6 am\assets\models\pintu_kaca_gudang.glb"
os.makedirs(os.path.dirname(out_glb), exist_ok=True)
bpy.ops.export_scene.gltf(filepath=out_glb, export_format='GLB')
print("Tersimpan:", out_glb)
