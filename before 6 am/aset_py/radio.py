import bpy

#kata ai sih ini biar bersih enggaa numpuk sama objek lama
bpy.ops.object.select_all(action='SELECT')
bpy.ops.object.delete()

#ini balok persegi panjang
bpy.ops.mesh.primitive_cube_add(size=1, location=(0, 0, 0.11))
bodi = bpy.context.active_object
bodi.name = "BodiRadio"
bodi.scale = (0.36, 0.16, 0.22)

# 3. Tombol putar kiri kanan 90 derajat 
bpy.ops.mesh.primitive_cylinder_add(
    radius=0.025, depth=0.03,
    location=(-0.10, -0.09, 0.08),
    rotation=(1.5708, 0, 0)
)
bpy.context.active_object.name = "TombolKiri"

bpy.ops.mesh.primitive_cylinder_add(
    radius=0.025, depth=0.03,
    location=(0.10, -0.09, 0.08),
    rotation=(1.5708, 0, 0)
)
bpy.context.active_object.name = "TombolKanan"

# 4. Antena di kanan
bpy.ops.mesh.primitive_cylinder_add(
    radius=0.005, depth=0.30,
    location=(0.14, 0.04, 0.34),
    rotation=(0, 0.25, 0)
)
bpy.context.active_object.name = "Antena"

# 5. FUNGSI BUAT WARNA (MATERIAL)
def buat_warna(nama, r, g, b, metallic=0.0, roughness=0.5):
    mat = bpy.data.materials.new(name=nama)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes["Principled BSDF"]
    bsdf.inputs["Base Color"].default_value = (r, g, b, 1)
    bsdf.inputs["Metallic"].default_value = metallic
    bsdf.inputs["Roughness"].default_value = roughness
    return mat

mat_kayu = buat_warna("KayuTerang", 0.65, 0.42, 0.20, roughness=0.6)
mat_coklat = buat_warna("CoklatGelap", 0.14, 0.08, 0.04, roughness=0.45)
mat_hitam = buat_warna("HitamSpeaker", 0.03, 0.03, 0.03, roughness=0.8)
mat_perak = buat_warna("PerakAntena", 0.78, 0.78, 0.80, metallic=0.9, roughness=0.2)

# Pasang warna ke bagian yang sudah ada
bpy.data.objects["BodiRadio"].data.materials.append(mat_kayu)
bpy.data.objects["TombolKiri"].data.materials.append(mat_coklat)
bpy.data.objects["TombolKanan"].data.materials.append(mat_coklat)
bpy.data.objects["Antena"].data.materials.append(mat_perak)
bpy.data.objects["Antena"].rotation_euler = (0, -0.8, 0) # miring ke kiri atas
bpy.data.objects["Antena"].location = (-0.08, 0.02, 0.28)

# 6. PANEL COKLAT BAWAH & 4 TOMBOL KECIL 
bpy.ops.mesh.primitive_cube_add(size=1, location=(0, -0.078, 0.07))
panel = bpy.context.active_object
panel.name = "PanelBawah"
panel.scale = (0.28, 0.015, 0.065)
panel.data.materials.append(mat_coklat)

for i in range(4):
    x_pos = -0.045 + (i * 0.03)
    bpy.ops.mesh.primitive_cylinder_add(
        radius=0.009, depth=0.02,
        location=(x_pos, -0.09, 0.06),
        rotation=(1.5708, 0, 0)
    )
    t = bpy.context.active_object
    t.name = f"TombolKecil_{i}"
    t.data.materials.append(mat_coklat)

# 7. GARIS KISI SPEAKER 6 GARIS HORIZONTAL
for i in range(6):
    z_pos = 0.125 + (i * 0.014)
    bpy.ops.mesh.primitive_cube_add(size=1, location=(0, -0.081, z_pos))
    garis = bpy.context.active_object
    garis.name = f"Kisi_{i}"
    garis.scale = (0.28, 0.008, 0.006)
    garis.data.materials.append(mat_hitam)

# 8. PEGANGAN ATAS 
bpy.ops.mesh.primitive_torus_add(
    major_radius=0.07, minor_radius=0.016,
    location=(0, 0, 0.22),
    rotation=(1.5708, 0, 0)
)
pegangan = bpy.context.active_object
pegangan.name = "Pegangan"
pegangan.data.materials.append(mat_kayu)