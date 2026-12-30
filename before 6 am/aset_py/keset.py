import os
import bpy

# Keset Welcome (1.40 x 0.55 x 0.025 m); origin di dasar tengah (0,0,0).
bpy.ops.object.select_all(action="SELECT")
bpy.ops.object.delete()


def buat_mat(nama, r, g, b, roughness=0.9):
    m = bpy.data.materials.new(nama)
    m.use_nodes = True
    bsdf = m.node_tree.nodes["Principled BSDF"]
    bsdf.inputs["Base Color"].default_value = (r, g, b, 1.0)
    bsdf.inputs["Roughness"].default_value = roughness
    return m


mat_sabut = buat_mat("SabutKeset", 0.44, 0.28, 0.14, 0.96)
mat_karet = buat_mat("BingkaiKaret", 0.07, 0.07, 0.08, 0.85)
mat_tulisan = buat_mat("TulisanWelcome", 0.05, 0.05, 0.05, 0.90)

parts = []

# 1. Alas karet hitam luar (1.40 x 0.55 x 0.02 m)
bpy.ops.mesh.primitive_cube_add(size=1, location=(0, 0, 0.01))
alas = bpy.context.active_object
alas.name = "AlasKaret"
alas.scale = (1.40, 0.55, 0.02)
bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
alas.data.materials.append(mat_karet)
parts.append(alas)

# 2. Bagian tengah sabut kelapa hangat (1.30 x 0.45 x 0.024 m)
bpy.ops.mesh.primitive_cube_add(size=1, location=(0, 0, 0.013))
sabut = bpy.context.active_object
sabut.name = "SabutTengah"
sabut.scale = (1.30, 0.45, 0.024)
bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
sabut.data.materials.append(mat_sabut)
parts.append(sabut)

# 3. Tulisan 3D "WELCOME" di atas keset
bpy.ops.object.text_add(location=(0, 0, 0.024))
txt = bpy.context.active_object
txt.name = "TeksWelcome"
txt.data.body = "WELCOME"
txt.data.align_x = "CENTER"
txt.data.align_y = "CENTER"
txt.data.size = 0.20
txt.data.extrude = 0.004
bpy.ops.object.convert(target="MESH")
txt = bpy.context.active_object
txt.data.materials.append(mat_tulisan)
parts.append(txt)

# Gabung menjadi 1 mesh dengan origin di (0,0,0)
bpy.ops.object.select_all(action="DESELECT")
for p in parts:
    p.select_set(True)
bpy.context.view_layer.objects.active = parts[0]
bpy.ops.object.join()
bpy.context.object.name = "KesetWelcome"
bpy.context.scene.cursor.location = (0, 0, 0)
bpy.ops.object.origin_set(type="ORIGIN_CURSOR")

out_glb = r"D:\Belajar\Semester 3\KOMGRAF\TUBES2\before 6 am\assets\models\keset.glb"
os.makedirs(os.path.dirname(out_glb), exist_ok=True)
bpy.ops.export_scene.gltf(filepath=out_glb, export_format="GLB", use_selection=True)
print("Tersimpan:", out_glb)
