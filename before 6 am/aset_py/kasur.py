import bpy, os
# Kasur 1.6 x 2.1 x 0.75 m; origin at floor center.
def mat(n,c):
 m=bpy.data.materials.new(n); m.diffuse_color=(*c,1); m.use_nodes=True; m.node_tree.nodes['Principled BSDF'].inputs['Base Color'].default_value=(*c,1); m.node_tree.nodes['Principled BSDF'].inputs['Roughness'].default_value=.85; return m
def box(n,loc,dim,ma,b=.025):
 bpy.ops.mesh.primitive_cube_add(size=1,location=loc); o=bpy.context.object; o.name=n; o.dimensions=dim; bpy.ops.object.transform_apply(location=False,rotation=False,scale=True); o.data.materials.append(ma)
 if b: q=o.modifiers.new('Tepi halus','BEVEL'); q.width=b; q.segments=2; o.modifiers.new('Normal rapi','WEIGHTED_NORMAL')
 return o
bpy.ops.object.select_all(action='SELECT'); bpy.ops.object.delete(use_global=False)
wood=mat('Kayu ranjang',(0.24,.12,.055)); mattress=mat('Kain kasur',(0.62,.57,.48)); sheet=mat('Seprai',(0.38,.42,.43)); pillow=mat('Bantal',(0.78,.75,.68)); parts=[]
parts.append(box('Rangka ranjang',(0,0,.28),(1.6,2.1,.32),wood))
for x in (-.68,.68):
 for y in (-.92,.92): parts.append(box('Kaki ranjang',(x,y,.13),(.12,.12,.26),wood,.015))
parts.append(box('Kasur',(0,0,.53),(1.52,2.0,.25),mattress,.09))
parts.append(box('Seprai',(0, -0.10, 0.67),(1.48, 1.52, 0.035),sheet, 0.015))
parts.append(box('Bantal',(0, 0.73, 0.70),(0.72, 0.38, 0.12),pillow, 0.06))
parts.append(box('Papan kepala',(0,1.04,.67),(1.68,.10,1.05),wood))
bpy.ops.object.select_all(action='DESELECT')
for o in parts:o.select_set(True)
bpy.context.view_layer.objects.active=parts[0]; bpy.ops.object.join(); a=bpy.context.object; a.name='Kasur'
bpy.context.scene.cursor.location = (0, 0, 0)
bpy.ops.object.origin_set(type='ORIGIN_CURSOR')
out = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'assets', 'models', 'kasur.glb'))
os.makedirs(os.path.dirname(out), exist_ok=True)
bpy.ops.export_scene.gltf(filepath=out, export_format='GLB', use_selection=True)
print('Tersimpan:',out)
