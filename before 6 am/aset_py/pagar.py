import bpy, os
# Satu modul pagar 2.4 m; origin di tengah panjang pagar, dasar Z=0.
def mat(n,c):
 m=bpy.data.materials.new(n); m.diffuse_color=(*c,1); m.use_nodes=True; m.node_tree.nodes['Principled BSDF'].inputs['Base Color'].default_value=(*c,1); return m
def box(n,loc,dim,ma):
 bpy.ops.mesh.primitive_cube_add(size=1,location=loc); o=bpy.context.object; o.name=n; o.dimensions=dim; bpy.ops.object.transform_apply(location=False,rotation=False,scale=True); o.data.materials.append(ma); q=o.modifiers.new('Tepi halus','BEVEL'); q.width=.025; q.segments=2; o.modifiers.new('Normal rapi','WEIGHTED_NORMAL'); return o
bpy.ops.object.select_all(action='SELECT'); bpy.ops.object.delete(use_global=False)
w=mat('Kayu pagar lapuk',(.30,.17,.085)); parts=[]
for x in (-1.15,1.15): parts.append(box('Tiang pagar',(x,0,.65),(.16,.16,1.3),w))
for z in (.38,.92): parts.append(box('Palang horizontal',(0,0,z),(2.3,.12,.13),w))
# Narrow vertical pickets fill the span, with slight pointed tips modeled as simple tapered cones.
for i in range(9):
 x=-.92+i*.23
 bpy.ops.mesh.primitive_cube_add(size=1,location=(x,-.025,.64)); o=bpy.context.object; o.name='Bilahan pagar'; o.dimensions=(.09,.09,.83); bpy.ops.object.transform_apply(location=False,rotation=False,scale=True); o.data.materials.append(w); parts.append(o)
 bpy.ops.mesh.primitive_cone_add(vertices=4, radius1=.065, radius2=0, depth=.14, location=(x,-.025,1.125), rotation=(0,0,0)); t=bpy.context.object; t.name='Ujung runcing'; t.data.materials.append(w); parts.append(t)
bpy.ops.object.select_all(action='DESELECT')
for o in parts:o.select_set(True)
bpy.context.view_layer.objects.active=parts[0]; bpy.ops.object.join(); a=bpy.context.object; a.name='PagarKayu'
bpy.context.scene.cursor.location = (0, 0, 0)
bpy.ops.object.origin_set(type='ORIGIN_CURSOR')
out = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'assets', 'models', 'pagar.glb'))
os.makedirs(os.path.dirname(out), exist_ok=True)
bpy.ops.export_scene.gltf(filepath=out, export_format='GLB', use_selection=True)
print('Tersimpan:', out)
