import bpy, os
from mathutils import Vector

# Lemari 1.8 x 0.65 x 2.0 m; origin at floor center.
def mat(name, color, rough=0.75):
 m=bpy.data.materials.new(name); m.diffuse_color=(*color,1); m.use_nodes=True; m.node_tree.nodes['Principled BSDF'].inputs['Base Color'].default_value=(*color,1); m.node_tree.nodes['Principled BSDF'].inputs['Roughness'].default_value=rough; return m
def box(name, loc, dim, material, bevel=0.025):
 bpy.ops.mesh.primitive_cube_add(size=1, location=loc); o=bpy.context.object; o.name=name; o.dimensions=dim; bpy.ops.object.transform_apply(location=False, rotation=False, scale=True); o.data.materials.append(material)
 if bevel: mod=o.modifiers.new('Tepi halus','BEVEL'); mod.width=bevel; mod.segments=2; o.modifiers.new('Normal rapi','WEIGHTED_NORMAL')
 return o
bpy.ops.object.select_all(action='SELECT'); bpy.ops.object.delete(use_global=False)
wood=mat('Kayu cokelat tua',(0.22,0.105,0.045)); dark=mat('Bagian dalam',(0.09,0.045,0.022)); brass=mat('Gagang kuningan',(0.55,0.32,0.08),0.35)
parts=[]
parts += [
    box('Panel kiri', (-0.875, 0, 1.0), (0.05, 0.62, 2.0), wood),
    box('Panel kanan', (0.875, 0, 1.0), (0.05, 0.62, 2.0), wood),
    box('Panel belakang', (0, 0.29, 1.0), (1.70, 0.04, 2.0), wood),
    box('Panel bawah', (0, -0.02, 0.025), (1.70, 0.58, 0.05), wood),
    box('Panel atas', (0, -0.02, 1.975), (1.70, 0.58, 0.05), wood),
]
for z in (0.48, 0.95, 1.42):
    parts.append(box('Rak dalam', (0, 0.0, z), (1.69, 0.52, 0.045), dark, 0.008))
parts += [box('Pintu kiri',(-0.445,-0.335,1.0),(0.87,0.055,1.91),wood),box('Pintu kanan',(0.445,-0.335,1.0),(0.87,0.055,1.91),wood)]
for x in (-0.08,0.08):
 bpy.ops.mesh.primitive_uv_sphere_add(segments=12, ring_count=8, radius=0.035, location=(x,-0.39,1.0)); o=bpy.context.object; o.name='Knop'; o.data.materials.append(brass); parts.append(o)
# Join to a single convenient static prop mesh.
bpy.ops.object.select_all(action='DESELECT')
for o in parts: o.select_set(True)
bpy.context.view_layer.objects.active=parts[0]; bpy.ops.object.join(); asset=bpy.context.object; asset.name='Lemari'
bpy.context.scene.cursor.location = (0, 0, 0)
bpy.ops.object.origin_set(type='ORIGIN_CURSOR')
out = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'assets', 'models', 'lemari.glb'))
os.makedirs(os.path.dirname(out), exist_ok=True)
bpy.ops.export_scene.gltf(filepath=out, export_format='GLB', use_selection=True)
print('Tersimpan:',out)
