import bpy
import math
import os

# Jam Besar (Grandfather Clock) minimalis kotak; origin di tengah alas lantai (0, 0, 0), muka menghadap -Y (Godot +Z).
bpy.ops.object.select_all(action='SELECT')
bpy.ops.object.delete()

def buat_material(nama, r, g, b, roughness=0.55, metallic=0.0, alpha=1.0):
    mat = bpy.data.materials.new(name=nama)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes["Principled BSDF"]
    bsdf.inputs["Base Color"].default_value = (r, g, b, 1.0)
    bsdf.inputs["Roughness"].default_value = roughness
    bsdf.inputs["Metallic"].default_value = metallic
    if alpha < 1.0:
        bsdf.inputs["Alpha"].default_value = alpha
        mat.blend_method = 'BLEND'
    return mat

mat_kayu = buat_material("KayuJamBesar", 0.22, 0.11, 0.05, roughness=0.52)
mat_dalam = buat_material("DalamJamBesar", 0.08, 0.04, 0.02, roughness=0.75)
mat_krem = buat_material("PiringanJam", 0.92, 0.88, 0.78, roughness=0.45)
mat_hitam = buat_material("JarumHitam", 0.05, 0.05, 0.06, roughness=0.35, metallic=0.4)
mat_detik = buat_material("JarumDetikMerah", 0.55, 0.08, 0.06, roughness=0.35, metallic=0.3)
mat_kuningan = buat_material("KuninganBandul", 0.78, 0.62, 0.22, roughness=0.25, metallic=0.9)
mat_kaca = buat_material("KacaJam", 0.75, 0.85, 0.88, roughness=0.08, alpha=0.22)

def add_box(name, loc, scale, mat):
    bpy.ops.mesh.primitive_cube_add(size=1, location=loc)
    obj = bpy.context.active_object
    obj.name = name
    obj.scale = scale
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    obj.data.materials.append(mat)
    return obj

# 1. Bodi kotak minimalis (total tinggi 2.25m, lebar 0.78m, tebal 0.42m)
parts = [
    add_box("AlasBawah", (0, 0, 0.07), (0.86, 0.48, 0.14), mat_kayu),
    add_box("KotakBawah", (0, 0, 0.34), (0.78, 0.42, 0.40), mat_kayu),
    add_box("DindingBelakang", (0, 0.17, 1.38), (0.76, 0.06, 1.70), mat_dalam),
    add_box("SisiKiri", (-0.35, 0, 1.38), (0.08, 0.42, 1.70), mat_kayu),
    add_box("SisiKanan", (0.35, 0, 1.38), (0.08, 0.42, 1.70), mat_kayu),
    add_box("SekatTengah", (0, -0.01, 1.50), (0.64, 0.38, 0.05), mat_kayu),
    add_box("TopiAtas", (0, 0, 2.21), (0.84, 0.46, 0.08), mat_kayu),
    add_box("KacaPendulum", (0, -0.19, 1.02), (0.60, 0.015, 0.90), mat_kaca),
]

# 2. Piringan jam & 12 penanda jam (pusat di Y=-0.20, Z=1.84)
bpy.ops.mesh.primitive_cylinder_add(vertices=48, radius=0.26, depth=0.02, location=(0, -0.20, 1.84), rotation=(math.radians(90), 0, 0))
dial = bpy.context.active_object
dial.name = "PiringanJam"
dial.data.materials.append(mat_krem)
parts.append(dial)

bpy.ops.mesh.primitive_torus_add(major_segments=48, minor_segments=12, major_radius=0.26, minor_radius=0.016, location=(0, -0.205, 1.84), rotation=(math.radians(90), 0, 0))
ring = bpy.context.active_object
ring.name = "BingkaiJam"
ring.data.materials.append(mat_kuningan)
parts.append(ring)

for h in range(12):
    ang = math.radians(h * 30)
    r = 0.21
    tick = add_box(f"Penanda_{h}", (r * math.sin(ang), -0.212, 1.84 + r * math.cos(ang)), (0.014, 0.008, 0.035), mat_hitam)
    tick.rotation_euler = (0, -ang, 0)
    bpy.ops.object.transform_apply(location=False, rotation=True, scale=False)
    parts.append(tick)

# Gabungkan bodi statis menjadi 1 objek BadanJam
bpy.ops.object.select_all(action='DESELECT')
for o in parts:
    o.select_set(True)
bpy.context.view_layer.objects.active = parts[0]
bpy.ops.object.join()
body = bpy.context.active_object
body.name = "BadanJam"

# 3. Objek terpisah untuk animasi di Godot (origin tepat di poros masing-masing!)
def make_hand(name, length, width, y_pos, mat):
    bpy.ops.mesh.primitive_cube_add(size=1, location=(0, y_pos, 1.84 + length * 0.42))
    h = bpy.context.active_object
    h.name = name
    h.scale = (width, 0.008, length)
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    h.data.materials.append(mat)
    bpy.context.scene.cursor.location = (0, y_pos, 1.84)
    bpy.ops.object.origin_set(type='ORIGIN_CURSOR')
    return h

make_hand("JarumJam", 0.14, 0.020, -0.220, mat_hitam)
make_hand("JarumMenit", 0.20, 0.014, -0.228, mat_hitam)
make_hand("JarumDetik", 0.22, 0.007, -0.236, mat_detik)

# 4. Bandul Pendulum (origin di poros atas Y=-0.02, Z=1.46)
bpy.ops.mesh.primitive_cylinder_add(vertices=12, radius=0.010, depth=0.72, location=(0, -0.02, 1.10))
rod = bpy.context.active_object
rod.name = "BatangPendulum"
rod.data.materials.append(mat_kuningan)

bpy.ops.mesh.primitive_cylinder_add(vertices=32, radius=0.11, depth=0.03, location=(0, -0.02, 0.72), rotation=(math.radians(90), 0, 0))
bob = bpy.context.active_object
bob.name = "PiringanPendulum"
bob.data.materials.append(mat_kuningan)

bpy.ops.object.select_all(action='DESELECT')
rod.select_set(True)
bob.select_set(True)
bpy.context.view_layer.objects.active = rod
bpy.ops.object.join()
pend = bpy.context.active_object
pend.name = "Pendulum"
bpy.context.scene.cursor.location = (0, -0.02, 1.46)
bpy.ops.object.origin_set(type='ORIGIN_CURSOR')

# 5. Export GLB (semua node tetap terpisah agar bisa diputar di Godot)
out_glb = r"D:\Belajar\Semester 3\KOMGRAF\TUBES2\before 6 am\assets\models\jam_besar.glb"
os.makedirs(os.path.dirname(out_glb), exist_ok=True)
bpy.ops.object.select_all(action='SELECT')
bpy.ops.export_scene.gltf(filepath=out_glb, export_format='GLB', use_selection=True)
print("Tersimpan:", out_glb)
