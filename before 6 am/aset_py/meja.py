import bpy
import os

# 1. Bersihkan scene
bpy.ops.object.select_all(action='SELECT')
bpy.ops.object.delete()

# 2. Fungsi material
def buat_warna(nama, r, g, b, roughness=0.55):
    mat = bpy.data.materials.new(name=nama)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes["Principled BSDF"]
    bsdf.inputs["Base Color"].default_value = (r, g, b, 1)
    bsdf.inputs["Roughness"].default_value = roughness
    return mat

mat_kayu = buat_warna("KayuMeja", 0.45, 0.27, 0.13, roughness=0.55)
mat_kaki = buat_warna("KakiMeja", 0.30, 0.17, 0.08, roughness=0.65)

# 3. Papan atas meja (1.40m x 0.80m, tinggi permukaan 0.75m)
bpy.ops.mesh.primitive_cube_add(size=1, location=(0, 0, 0.73))
papan = bpy.context.active_object
papan.name = "PapanMeja"
papan.scale = (1.40, 0.80, 0.05)
papan.data.materials.append(mat_kayu)

# 4. Rangka bawah papan (apron)
bpy.ops.mesh.primitive_cube_add(size=1, location=(0, 0, 0.68))
rangka = bpy.context.active_object
rangka.name = "RangkaMeja"
rangka.scale = (1.24, 0.64, 0.06)
rangka.data.materials.append(mat_kaki)

# 5. Empat kaki meja
posisi_kaki = [
    (-0.60, -0.30), (0.60, -0.30),
    (-0.60,  0.30), (0.60,  0.30)
]
for idx, (kx, ky) in enumerate(posisi_kaki):
    bpy.ops.mesh.primitive_cube_add(size=1, location=(kx, ky, 0.35))
    kaki = bpy.context.active_object
    kaki.name = f"KakiMeja_{idx}"
    kaki.scale = (0.07, 0.07, 0.70)
    kaki.data.materials.append(mat_kaki)

# 6. Auto-export ke GLB
out_glb = r"D:\Belajar\Semester 3\KOMGRAF\TUBES2\before 6 am\assets\models\meja.glb"
os.makedirs(os.path.dirname(out_glb), exist_ok=True)
bpy.ops.export_scene.gltf(filepath=out_glb, export_format='GLB')
