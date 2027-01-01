import bpy
import os

bpy.ops.object.select_all(action='SELECT')
bpy.ops.object.delete()

def buat_warna(nama, r, g, b, roughness=0.4, metallic=0.0):
    mat = bpy.data.materials.new(name=nama)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes["Principled BSDF"]
    bsdf.inputs["Base Color"].default_value = (r, g, b, 1)
    bsdf.inputs["Roughness"].default_value = roughness
    bsdf.inputs["Metallic"].default_value = metallic
    return mat

mat_bezel = buat_warna("BezelHitamDownlight", 0.07, 0.07, 0.08, roughness=0.35, metallic=0.75)
mat_reflektor = buat_warna("ReflektorDalam", 0.28, 0.28, 0.30, roughness=0.25, metallic=0.85)
mat_kaca = buat_warna("KacaLampuSusu", 0.96, 0.92, 0.80, roughness=0.20)

# Bezel luar menonjol 1.5 cm di bawah permukaan plafon/kanopi
bpy.ops.mesh.primitive_cylinder_add(vertices=24, radius=0.14, depth=0.018, location=(0, 0, -0.006))
bezel = bpy.context.active_object
bezel.name = "BezelDownlight"
bezel.data.materials.append(mat_bezel)

# Housing masuk ke dalam plafon
bpy.ops.mesh.primitive_cylinder_add(vertices=24, radius=0.11, depth=0.04, location=(0, 0, 0.020))
housing = bpy.context.active_object
housing.name = "HousingDownlight"
housing.data.materials.append(mat_reflektor)

# Lensa kaca lampu tanam menonjol di bawah bezel agar tidak ketutup plafon
bpy.ops.mesh.primitive_cylinder_add(vertices=24, radius=0.10, depth=0.010, location=(0, 0, -0.012))
lensa = bpy.context.active_object
lensa.name = "LensaDownlight"
lensa.data.materials.append(mat_kaca)

out_glb = r"D:\Belajar\Semester 3\KOMGRAF\TUBES2\before 6 am\assets\models\lampu_tanam.glb"
os.makedirs(os.path.dirname(out_glb), exist_ok=True)
bpy.ops.export_scene.gltf(filepath=out_glb, export_format='GLB')
print("Exported:", out_glb)
