import bpy, os
# Lampu gantung; titik paling atas (Z=0) dapat dipasang ke plafon.
def mat(n,c,emission=False):
 m=bpy.data.materials.new(n); m.diffuse_color=(*c,1); m.use_nodes=True; bs=m.node_tree.nodes['Principled BSDF']; bs.inputs['Base Color'].default_value=(*c,1); bs.inputs['Roughness'].default_value=.55
 if emission: bs.inputs['Emission Color'].default_value=(*c,1); bs.inputs['Emission Strength'].default_value=1.5
 return m
def cyl(n,loc,r,depth,ma,vertices=24):
 bpy.ops.mesh.primitive_cylinder_add(vertices=vertices,radius=r,depth=depth,location=loc); o=bpy.context.object; o.name=n; o.data.materials.append(ma); q=o.modifiers.new('Tepi halus','BEVEL'); q.width=.012; q.segments=2; o.modifiers.new('Normal rapi','WEIGHTED_NORMAL'); return o
def cone(n,loc,r1,r2,depth,ma):
 bpy.ops.mesh.primitive_cone_add(vertices=32,radius1=r1,radius2=r2,depth=depth,location=loc); o=bpy.context.object; o.name=n; o.data.materials.append(ma); q=o.modifiers.new('Normal rapi','WEIGHTED_NORMAL'); return o
bpy.ops.object.select_all(action='SELECT'); bpy.ops.object.delete(use_global=False)
metal=mat('Logam gelap',(.12,.10,.075)); shade=mat('Kap lampu krem',(.48,.34,.18)); bulb=mat('Bohlam hangat',(1.0,.68,.28),True); parts=[]
# Canopy and vertical cable run from ceiling down to shade.
parts.append(cyl('Dudukan plafon',(0, 0, -0.04), 0.13, 0.08,metal))
parts.append(cyl('Kabel',(0, 0, -0.36), 0.025, 0.60, metal, 12))
parts.append(cyl('Dudukan bohlam',(0,0,-.72),.09,.16,metal))
parts.append(cone('Kap lampu',(0,0,-.90),.34,.12,.30,shade))
parts.append(cyl('Bohlam',(0, 0, -0.92), 0.10, 0.26,bulb))
# Join mesh pieces for simple static prop import.
bpy.ops.object.select_all(action='DESELECT')
for o in parts:o.select_set(True)
bpy.context.view_layer.objects.active=parts[0]; bpy.ops.object.join(); a=bpy.context.object; a.name='LampuGantung'
bpy.context.scene.cursor.location = (0, 0, 0)
bpy.ops.object.origin_set(type='ORIGIN_CURSOR')
out = os.path.normpath(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'assets', 'models', 'lampu_gantung.glb'))
os.makedirs(os.path.dirname(out), exist_ok=True)
bpy.ops.export_scene.gltf(filepath=out, export_format='GLB', use_selection=True)
print('Tersimpan:', out)
