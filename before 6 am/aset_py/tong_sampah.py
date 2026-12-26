import bpy

# 1. Bersihkan objek lama
bpy.ops.object.select_all(action='SELECT')
bpy.ops.object.delete()

# 2. Fungsi warna
def buat_warna(nama, r, g, b, roughness=0.45):
    mat = bpy.data.materials.new(name=nama)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes["Principled BSDF"]
    bsdf.inputs["Base Color"].default_value = (r, g, b, 1)
    bsdf.inputs["Roughness"].default_value = roughness
    return mat

mat_hijau = buat_warna("HijauTong", 0.08, 0.38, 0.08, roughness=0.4)
mat_hitam = buat_warna("HitamPlastik", 0.03, 0.03, 0.03, roughness=0.6)

# 3. Bodi utama tong sampah besar
bpy.ops.mesh.primitive_cube_add(size=1, location=(0, 0, 0.55))
bodi = bpy.context.active_object
bodi.name = "BodiTong"
bodi.scale = (1.10, 0.75, 0.90)
bodi.data.materials.append(mat_hijau)

# 4. Bibir / bingkai atas
bpy.ops.mesh.primitive_cube_add(size=1, location=(0, 0, 1.01))
bibir = bpy.context.active_object
bibir.name = "BibirTong"
bibir.scale = (1.18, 0.82, 0.06)
bibir.data.materials.append(mat_hijau)

# 5. Tutup atas
bpy.ops.mesh.primitive_cube_add(size=1, location=(0, 0, 1.09))
tutup = bpy.context.active_object
tutup.name = "TutupTong"
tutup.scale = (1.16, 0.80, 0.12)
tutup.data.materials.append(mat_hijau)

# 6. Celah hitam tipis antara bibir dan tutup
bpy.ops.mesh.primitive_cube_add(size=1, location=(0, 0, 1.045))
celah = bpy.context.active_object
celah.name = "CelahTutup"
celah.scale = (1.14, 0.78, 0.02)
celah.data.materials.append(mat_hitam)

# 7. 5 Garis tulang di atas tutup
for i in range(5):
    x_pos = -0.36 + (i * 0.18)
    bpy.ops.mesh.primitive_cube_add(size=1, location=(x_pos, 0, 1.155))
    tulang = bpy.context.active_object
    tulang.name = f"TulangTutup_{i}"
    tulang.scale = (0.04, 0.72, 0.03)
    tulang.data.materials.append(mat_hijau)

# 8. Pegangan / engsel samping kiri & kanan (hitam)
for sisi_x, nama in [(-0.58, "EngselKiri"), (0.58, "EngselKanan")]:
    bpy.ops.mesh.primitive_cylinder_add(
        radius=0.04, depth=0.14,
        location=(sisi_x, 0, 0.85),
        rotation=(0, 1.5708, 0)
    )
    engsel = bpy.context.active_object
    engsel.name = nama
    engsel.data.materials.append(mat_hitam)

# 9. 4 Roda hitam di bagian bawah
posisi_roda = [
    (-0.42, -0.28), (0.42, -0.28),
    (-0.42,  0.28), (0.42,  0.28)
]
for idx, (rx, ry) in enumerate(posisi_roda):
    bpy.ops.mesh.primitive_cylinder_add(
        radius=0.08, depth=0.06,
        location=(rx, ry, 0.08),
        rotation=(0, 1.5708, 0)
    )
    roda = bpy.context.active_object
    roda.name = f"Roda_{idx}"
    roda.data.materials.append(mat_hitam)