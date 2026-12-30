@tool
extends MultiMeshInstance3D

@export var padi_scene: PackedScene = preload("res://assets/models/rumpun_padi.glb")

func _ready() -> void:
	_populate()

func _notification(what: int) -> void:
	if what == NOTIFICATION_EDITOR_PRE_SAVE:
		multimesh = null
	elif what == NOTIFICATION_EDITOR_POST_SAVE:
		_populate()

func _extract_mesh(node: Node) -> Mesh:
	if node is MeshInstance3D and node.mesh != null:
		return node.mesh
	for child in node.get_children():
		var m := _extract_mesh(child)
		if m != null:
			return m
	return null

func _is_on_pematang(x: float, z: float) -> bool:
	for px in [-28.0, -19.0, -10.0, 11.8, 21.0, 30.0]:
		if absf(x - px) < 0.55:
			return true
	for pz in [-28.0, -19.0, -11.0, 25.0, 34.0]:
		if absf(z - pz) < 0.55:
			return true
	if x < -10.0 or x > 11.8:
		for pz in [-3.0, 4.5]:
			if absf(z - pz) < 0.55:
				return true
	return false

func _populate() -> void:
	cast_shadow = GeometryInstance3D.SHADOW_CASTING_SETTING_OFF
	if padi_scene == null:
		return
	var temp := padi_scene.instantiate()
	var padi_mesh := _extract_mesh(temp)
	temp.queue_free()
	if padi_mesh == null:
		return

	var mm := MultiMesh.new()
	mm.instance_count = 0
	mm.transform_format = MultiMesh.TRANSFORM_3D
	mm.mesh = padi_mesh

	var rng := RandomNumberGenerator.new()
	rng.seed = 20261230

	var transforms: Array[Transform3D] = []
	var step := 1.0
	var x := -18.5
	while x <= 20.5:
		var z := -18.5
		while z <= 24.5:
			# Lewati area halaman berpagar (-10.6..11.8, -11.2..12.2) & jalan desa (11.7..17.0)
			var in_yard := (x > -10.6 and x < 11.8 and z > -11.2 and z < 12.2)
			var on_road := (z > 11.7 and z < 17.1)
			if not in_yard and not on_road and not _is_on_pematang(x, z):
				var jx: float = x + rng.randf_range(-0.24, 0.24)
				var jz: float = z + rng.randf_range(-0.24, 0.24)
				var sc: float = rng.randf_range(0.95, 1.38)
				var ang: float = rng.randf_range(0.0, TAU)
				var basis := Basis(Vector3.UP, ang).scaled(Vector3(sc, sc * rng.randf_range(0.9, 1.15), sc))
				transforms.append(Transform3D(basis, Vector3(jx, -0.15, jz)))
			z += step
		x += step

	mm.instance_count = transforms.size()
	for i in transforms.size():
		mm.set_instance_transform(i, transforms[i])
	multimesh = mm
