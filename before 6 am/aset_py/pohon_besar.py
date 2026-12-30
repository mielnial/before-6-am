import math
import os
import random
import bpy
from mathutils import Vector

# Pohon Besar Bercabang (~6.5 m tinggi) dengan akar, cabang menyebar, & tajuk daun lebat; origin di dasar batang (0,0,0).
bpy.ops.object.select_all(action="SELECT")
bpy.ops.object.delete()


def buat_mat(nama, r, g, b, roughness=0.88):
    m = bpy.data.materials.new(nama)
    m.use_nodes = True
    bsdf = m.node_tree.nodes["Principled BSDF"]
    bsdf.inputs["Base Color"].default_value = (r, g, b, 1.0)
    bsdf.inputs["Roughness"].default_value = roughness
    return m


def tambah_cabang(nama, p0, p1, r0, r1, mat, parts, segs=8):
    v0 = Vector(p0)
    v1 = Vector(p1)
    diff = v1 - v0
    length = diff.length
    if length < 1e-4:
        return
    mid = (v0 + v1) * 0.5
    rot_q = diff.normalized().to_track_quat("Z", "Y")
    bpy.ops.mesh.primitive_cone_add(
        vertices=segs,
        radius1=r0,
        radius2=r1,
        depth=length,
        location=mid,
    )
    o = bpy.context.active_object
    o.name = nama
    o.rotation_mode = "QUATERNION"
    o.rotation_quaternion = rot_q
    o.data.materials.append(mat)
    parts.append(o)


mat_batang = buat_mat("BatangCokelatTua", 0.16, 0.085, 0.038, 0.92)
mat_daun_gelap = buat_mat("DaunDalam", 0.04, 0.145, 0.03, 0.88)
mat_daun_sedang = buat_mat("DaunTengah", 0.08, 0.24, 0.048, 0.85)
mat_daun_cerah = buat_mat("DaunPuncak", 0.17, 0.35, 0.065, 0.82)

parts = []

# 1. Batang utama & 5 akar melebar di bawah
tambah_cabang("BatangBawah", (0, 0, 0.0), (0.04, 0.02, 1.35), 0.42, 0.30, mat_batang, parts, segs=10)
tambah_cabang("BatangAtas", (0.04, 0.02, 1.30), (0.0, 0.0, 2.65), 0.31, 0.22, mat_batang, parts, segs=10)

for i in range(5):
    ang = (i / 5.0) * math.tau + 0.25
    rx = math.cos(ang) * 0.75
    ry = math.sin(ang) * 0.75
    tambah_cabang(f"Akar_{i}", (rx * 0.25, ry * 0.25, 0.55), (rx, ry, -0.02), 0.18, 0.06, mat_batang, parts, segs=7)

# 2. 6 cabang utama menyebar + sub-cabang
rng = random.Random(314)
branch_tips = []
for i in range(6):
    ang = (i / 6.0) * math.tau + rng.uniform(-0.15, 0.15)
    z_start = 2.0 + (i % 2) * 0.35
    p_start = (math.cos(ang) * 0.12, math.sin(ang) * 0.12, z_start)
    len_main = rng.uniform(1.65, 2.15)
    p_mid = (
        math.cos(ang) * len_main,
        math.sin(ang) * len_main,
        z_start + rng.uniform(0.95, 1.35),
    )
    tambah_cabang(f"CabangUtama_{i}", p_start, p_mid, 0.16, 0.09, mat_batang, parts, segs=7)
    branch_tips.append(p_mid)

    for side in (-1, 1):
        sub_ang = ang + side * rng.uniform(0.35, 0.65)
        len_sub = rng.uniform(0.95, 1.35)
        p_end = (
            p_mid[0] + math.cos(sub_ang) * len_sub,
            p_mid[1] + math.sin(sub_ang) * len_sub,
            p_mid[2] + rng.uniform(0.40, 0.90),
        )
        tambah_cabang(f"SubCabang_{i}_{side}", p_mid, p_end, 0.085, 0.035, mat_batang, parts, segs=6)
        branch_tips.append(p_end)

tambah_cabang("CabangPuncak", (0.0, 0.0, 2.55), (0.05, -0.05, 4.45), 0.15, 0.05, mat_batang, parts, segs=7)
branch_tips.append((0.05, -0.05, 4.70))
branch_tips.append((0.0, 0.0, 5.20))

# 3. Tajuk lebat: 4 gugus daun kecil bertumpuk di setiap ujung cabang + puncak
leaf_idx = 0
for tip in branch_tips:
    for k in range(5):
        ox = rng.uniform(-0.75, 0.75)
        oy = rng.uniform(-0.75, 0.75)
        oz = rng.uniform(-0.25, 0.55)
        lx, ly, lz = tip[0] + ox, tip[1] + oy, tip[2] + oz
        rad = rng.uniform(0.42, 0.74)
        mat = mat_daun_gelap if lz < 3.55 else (mat_daun_sedang if lz < 4.55 else mat_daun_cerah)
        bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1, radius=rad, location=(lx, ly, lz))
        o = bpy.context.active_object
        o.name = f"Daun_{leaf_idx}"
        o.scale = (rng.uniform(0.95, 1.25), rng.uniform(0.95, 1.25), rng.uniform(0.62, 0.85))
        o.rotation_euler = (rng.uniform(-0.3, 0.3), rng.uniform(-0.3, 0.3), rng.uniform(0, math.tau))
        bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)
        o.data.materials.append(mat)
        parts.append(o)
        leaf_idx += 1

# Gabung menjadi 1 mesh bersih dengan origin (0,0,0)
bpy.ops.object.select_all(action="DESELECT")
for p in parts:
    p.select_set(True)
bpy.context.view_layer.objects.active = parts[0]
bpy.ops.object.join()
bpy.context.object.name = "PohonBesar"
bpy.context.scene.cursor.location = (0, 0, 0)
bpy.ops.object.origin_set(type="ORIGIN_CURSOR")

out_glb = r"D:\Belajar\Semester 3\KOMGRAF\TUBES2\before 6 am\assets\models\pohon_besar.glb"
os.makedirs(os.path.dirname(out_glb), exist_ok=True)
bpy.ops.export_scene.gltf(filepath=out_glb, export_format="GLB", use_selection=True)
print(f"Tersimpan {out_glb} dengan {leaf_idx} gugus daun!")
