import bpy
import os

# 1. Bersihkan scene
bpy.ops.object.select_all(action='SELECT')
bpy.ops.object.delete()

# 2. Fungsi material
def buat_warna(nama, r, g, b, metallic=0.0, roughness=0.5):
    mat = bpy.data.materials.new(name=nama)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes["Principled BSDF"]
    bsdf.inputs["Base Color"].default_value = (r, g, b, 1)
    bsdf.inputs["Metallic"].default_value = metallic
    bsdf.inputs["Roughness"].default_value = roughness
    return mat

mat_kayu_daun = buat_warna("KayuPintu", 0.38, 0.21, 0.10, roughness=0.6)
mat_kayu_panel = buat_warna("KayuPanel", 0.28, 0.15, 0.07, roughness=0.65)
mat_kusen = buat_warna("KusenGelap", 0.18, 0.10, 0.05, roughness=0.7)
mat_logam = buat_warna("GagangLogam", 0.72, 0.65, 0.35, metallic=0.85, roughness=0.25)

# 3. Daun pintu utama (lebar 0.90m, tebal 0.05m, tinggi 2.00m)
bpy.ops.mesh.primitive_cube_add(size=1, location=(0, 0, 1.00))
daun = bpy.context.active_object
daun.name = "DaunPintu"
daun.scale = (0.90, 0.05, 2.00)
daun.data.materials.append(mat_kayu_daun)

# 4. Panel hiasan depan & belakang (atas dan bawah)
for z_pos, h_pan, idx in [(1.45, 0.70, "Atas"), (0.50, 0.65, "Bawah")]:
    bpy.ops.mesh.primitive_cube_add(size=1, location=(0, 0, z_pos))
    pan = bpy.context.active_object
    pan.name = f"Panel_{idx}"
    pan.scale = (0.64, 0.065, h_pan)
    pan.data.materials.append(mat_kayu_panel)

# 5. Kusen kiri, kanan, atas
bpy.ops.mesh.primitive_cube_add(size=1, location=(-0.48, 0, 1.02))
k_kiri = bpy.context.active_object
k_kiri.name = "KusenKiri"
k_kiri.scale = (0.06, 0.09, 2.04)
k_kiri.data.materials.append(mat_kusen)

bpy.ops.mesh.primitive_cube_add(size=1, location=(0.48, 0, 1.02))
k_kanan = bpy.context.active_object
k_kanan.name = "KusenKanan"
k_kanan.scale = (0.06, 0.09, 2.04)
k_kanan.data.materials.append(mat_kusen)

bpy.ops.mesh.primitive_cube_add(size=1, location=(0, 0, 2.03))
k_atas = bpy.context.active_object
k_atas.name = "KusenAtas"
k_atas.scale = (1.02, 0.09, 0.06)
k_atas.data.materials.append(mat_kusen)

# 6. Gagang pintu (depan & belakang)
for y_side, nama in [(-0.045, "GagangDepan"), (0.045, "GagangBelakang")]:
    bpy.ops.mesh.primitive_cube_add(size=1, location=(0.33, y_side, 0.98))
    gagang = bpy.context.active_object
    gagang.name = nama
    gagang.scale = (0.12, 0.03, 0.025)
    gagang.data.materials.append(mat_logam)

# 7. Auto-export ke GLB
out_glb = r"D:\Belajar\Semester 3\KOMGRAF\TUBES2\before 6 am\assets\models\pintu.glb"
os.makedirs(os.path.dirname(out_glb), exist_ok=True)
bpy.ops.export_scene.gltf(filepath=out_glb, export_format='GLB')
