import bpy, os
# Kursi 0.48 x 0.50 x 0.95 m; origin at floor center.
def mat(n,c):
 m=bpy.data.materials.new(n); m.diffuse_color=(*c,1); m.use_nodes=True; m.node_tree.nodes['Principled BSDF'].inputs['Base Color'].default_value=(*c,1); return m
def box(n,loc,dim,ma):
 bpy.ops.mesh.primitive_cube_add(size=1,location=loc); 
 o=bpy.context.object; 
 o.name=n; o.dimensions=dim; 
 bpy.ops.object.transform_apply(location=False,rotation=False,scale=True); o.data.materials.append(ma); q=o.modifiers.new('Tepi halus','BEVEL'); q.width=.018; q.segments=2; o.modifiers.new('Normal rapi','WEIGHTED_NORMAL'); return o
bpy.ops.object.select_all(action='SELECT'); bpy.ops.object.delete(use_global=False)
w=mat('Kayu kursi',(.28,.14,.065)); parts=[]
parts.append(box('Dudukan',(0,0,.48),(.48,.46,.10),w))
for x in (-.19,.19):
 for y in (-.17,.17): parts.append(box('Kaki',(x,y,.23),(.065,.065,.46),w))
parts.append(box('Sandaran',(0,.19,.75),(.48,.07,.48),w))
# Two rails strengthen the back and connect legs.
parts.append(box('Palang sandaran',(0,.19,.57),(.40,.07,.06),w))
bpy.ops.object.select_all(action='DESELECT')
for o in parts:o.select_set(True)
bpy.context.view_layer.objects.active=parts[0]; bpy.ops.object.join(); a=bpy.context.object; a.name='Kursi'
bpy.context.scene.cursor.location = (0, 0, 0)
bpy.ops.object.origin_set(type='ORIGIN_CURSOR')
out = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'assets', 'models', 'kursi.glb'))
os.makedirs(os.path.dirname(out), exist_ok=True)
bpy.ops.export_scene.gltf(filepath=out, export_format='GLB', use_selection=True)
print('Tersimpan:', out)