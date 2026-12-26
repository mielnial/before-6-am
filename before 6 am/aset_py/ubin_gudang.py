import bpy
import os

# 1. Bersihkan scene
bpy.ops.object.select_all(action='SELECT')
bpy.ops.object.delete()

# 2. Fungsi material
def buat_warna(nama, r, g, b, roughness=0.6):
    mat = bpy.data.materials.new(name=nama)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes["Principled BSDF"]
    bsdf.inputs["Base Color"].default_value = (r, g, b, 1)
    bsdf.inputs["Roughness"].default_value = roughness
    return mat

mat_ubin = buat_warna("UbinGudang", 0.55, 0.53, 0.49, roughness=0.5)
mat_nat = buat_warna("NatGelap", 0.16, 0.15, 0.14, roughness=0.85)

# 3. Alas nat (celah dasar ukuran 1.0m x 1.0m)
bpy.ops.mesh.primitive_cube_add(size=1, location=(0, 0, 0.01))
alas = bpy.context.active_object
alas.name = "AlasNat"
alas.scale = (1.00, 1.00, 0.02)
alas.data.materials.append(mat_nat)

# 4. 4 Keping ubin modular (2x2) di atas alas
posisi = [(-0.245, -0.245), (0.245, -0.245), (-0.245, 0.245), (0.245, 0.245)]
for idx, (ux, uy) in enumerate(posisi):
    bpy.ops.mesh.primitive_cube_add(size=1, location=(ux, uy, 0.032))
    ubin = bpy.context.active_object
    ubin.name = f"Ubin_{idx}"
    ubin.scale = (0.47, 0.47, 0.025)
    ubin.data.materials.append(mat_ubin)

# 5. Auto-export ke GLB
out_glb = r"D:\Belajar\Semester 3\KOMGRAF\TUBES2\before 6 am\assets\models\ubin_gudang.glb"
os.makedirs(os.path.dirname(out_glb), exist_ok=True)
bpy.ops.export_scene.gltf(filepath=out_glb, export_format='GLB')
