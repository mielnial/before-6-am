@tool
extends MultiMeshInstance3D

@export var padi_scene: PackedScene = preload("res://assets/models/rumpun_padi.glb")

func _ready() -> void:
	_populate()

func _extract_mesh(node: Node) -> Mesh:
	if node is MeshInstance3D and node.mesh != null:
		return node.mesh
	for child in node.get_children():
		var m := _extract_mesh(child)
		if m != null:
			return m
	return null

func _populate() -> void:
	if padi_scene == null:
		return
	var temp := padi_scene.instantiate()
	var padi_mesh := _extract_mesh(temp)
	temp.queue_free()
	if padi_mesh == null:
		return

	var mm := MultiMesh.new()
	mm.transform_format = MultiMesh.TRANSFORM_3D
	mm.mesh = padi_mesh

	var rng := RandomNumberGenerator.new()
	rng.seed = 20261230

	# Petak sawah di kiri, kanan, belakang, dan seberang jalan desa (menghindari pematang)
	var zones := [
		Rect2(-27.2, -10.2, 7.4, 6.4),
		Rect2(-27.2, -2.2, 7.4, 6.0),
		Rect2(-27.2, 5.2, 7.4, 5.8),
		Rect2(-18.2, -10.2, 7.4, 6.4),
		Rect2(-18.2, -2.2, 7.4, 6.0),
		Rect2(-18.2, 5.2, 7.4, 5.8),
		Rect2(12.8, -10.2, 7.4, 6.4),
		Rect2(12.8, -2.2, 7.4, 6.0),
		Rect2(12.8, 5.2, 7.4, 5.8),
		Rect2(21.8, -10.2, 7.4, 6.4),
		Rect2(21.8, -2.2, 7.4, 6.0),
		Rect2(21.8, 5.2, 7.4, 5.8),
		Rect2(-9.2, -18.2, 19.8, 6.4),
		Rect2(-9.2, -27.2, 19.8, 7.4),
		Rect2(-18.2, 17.4, 15.0, 6.8),
		Rect2(2.0, 17.4, 18.0, 6.8),
	]

	var transforms: Array[Transform3D] = []
	var step := 0.55
	for rect in zones:
		var x: float = rect.position.x + 0.4
		while x < rect.end.x - 0.3:
			var z: float = rect.position.y + 0.4
			while z < rect.end.y - 0.3:
				var jx := x + rng.randf_range(-0.22, 0.22)
				var jz := z + rng.randf_range(-0.22, 0.22)
				var sc := rng.uniform(0.95, 1.38) if rng.has_method("uniform") else rng.randf_range(0.95, 1.38)
				var ang := rng.randf_range(0.0, TAU)
				var basis := Basis(Vector3.UP, ang).scaled(Vector3(sc, sc * rng.randf_range(0.9, 1.15), sc))
				transforms.append(Transform3D(basis, Vector3(jx, -0.15, jz)))
				z += step
			x += step

	mm.instance_count = transforms.size()
	for i in transforms.size():
		mm.set_instance_transform(i, transforms[i])
	multimesh = mm
