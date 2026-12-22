extends Node3D

const PLAYER_SCENE: PackedScene = preload("res://scenes/Player.tscn")

var player: CharacterBody3D
var status_label: Label


func _ready() -> void:
	_build_lobby()
	_add_player()
	_build_hud()


func _build_lobby() -> void:
	var world_environment := WorldEnvironment.new()
	var environment := Environment.new()
	environment.background_mode = Environment.BG_SKY
	environment.sky = Sky.new()
	var sky_material := ProceduralSkyMaterial.new()
	sky_material.sky_top_color = Color(0.025, 0.12, 0.2)
	sky_material.sky_horizon_color = Color(0.35, 0.58, 0.66)
	sky_material.ground_bottom_color = Color(0.045, 0.08, 0.11)
	sky_material.ground_horizon_color = Color(0.25, 0.38, 0.4)
	environment.sky.sky_material = sky_material
	world_environment.environment = environment
	add_child(world_environment)

	var sun := DirectionalLight3D.new()
	sun.rotation_degrees = Vector3(-48, -28, 0)
	sun.light_energy = 1.1
	sun.shadow_enabled = false
	add_child(sun)

	_add_box("Lobby Floor", Vector3(0, -0.25, 0), Vector3(34, 0.5, 34),
		Color(0.12, 0.29, 0.3))
	_add_box("Welcome Plinth", Vector3(0, 0.2, -5), Vector3(4, 0.4, 1.2),
		Color(0.13, 0.58, 0.57))

	var title := Label3D.new()
	title.text = "GORRILA GORE"
	title.font_size = 76
	title.outline_size = 8
	title.pixel_size = 0.006
	title.position = Vector3(0, 4.0, -5.5)
	title.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	title.modulate = Color(0.85, 1, 0.96)
	add_child(title)

	var map_names := ["FOREST", "CAVES", "CITY", "BACKROOMS", "TRAINING", "MONSTER AREA"]
	var map_colors := [
		Color(0.19, 0.55, 0.32), Color(0.38, 0.31, 0.56),
		Color(0.36, 0.49, 0.65), Color(0.74, 0.66, 0.39),
		Color(0.26, 0.57, 0.64), Color(0.72, 0.25, 0.27)
	]
	for index in range(map_names.size()):
		var column := index % 3
		var row := int(index / 3)
		var x := (column - 1) * 5.2
		var z := -9.0 - row * 6.0
		_add_box("Portal Plinth " + map_names[index], Vector3(x, 0.55, z),
			Vector3(2.6, 1.1, 1.8), map_colors[index])
		_add_label(map_names[index], Vector3(x, 1.8, z - 0.2), 34)

	for index in range(10):
		var angle := TAU * float(index) / 10.0
		var x := cos(angle) * 13.5
		var z := sin(angle) * 13.5
		_add_box("Lobby Column", Vector3(x, 2.3, z), Vector3(0.8, 4.6, 0.8),
			Color(0.13, 0.38, 0.4))


func _add_player() -> void:
	player = PLAYER_SCENE.instantiate()
	player.position = Vector3(0, 0, 0)
	add_child(player)


func _build_hud() -> void:
	var layer := CanvasLayer.new()
	add_child(layer)

	var panel := PanelContainer.new()
	panel.position = Vector2(24, 24)
	panel.custom_minimum_size = Vector2(440, 108)
	layer.add_child(panel)

	var margin := MarginContainer.new()
	margin.add_theme_constant_override("margin_left", 18)
	margin.add_theme_constant_override("margin_top", 12)
	margin.add_theme_constant_override("margin_right", 18)
	margin.add_theme_constant_override("margin_bottom", 12)
	panel.add_child(margin)

	var column := VBoxContainer.new()
	margin.add_child(column)
	var heading := Label.new()
	heading.text = "SAFE LOBBY  /  VOLTS 0  /  LV 1"
	heading.add_theme_font_size_override("font_size", 24)
	column.add_child(heading)
	status_label = Label.new()
	status_label.text = "Online rooms unavailable — multiplayer service not configured."
	status_label.autowrap_mode = TextServer.AUTOWRAP_WORD_SMART
	column.add_child(status_label)


func _add_label(text: String, at: Vector3, size: int) -> void:
	var label := Label3D.new()
	label.text = text
	label.font_size = size
	label.pixel_size = 0.008
	label.outline_size = 6
	label.position = at
	label.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	add_child(label)


func _add_box(label: String, at: Vector3, dimensions: Vector3, tint: Color) -> void:
	var body := StaticBody3D.new()
	body.name = label
	body.position = at
	body.collision_layer = 1
	body.collision_mask = 0

	var mesh_instance := MeshInstance3D.new()
	var mesh := BoxMesh.new()
	mesh.size = dimensions
	mesh_instance.mesh = mesh
	var material := StandardMaterial3D.new()
	material.albedo_color = tint
	material.roughness = 0.82
	mesh_instance.material_override = material
	body.add_child(mesh_instance)

	var collision := CollisionShape3D.new()
	var shape := BoxShape3D.new()
	shape.size = dimensions
	collision.shape = shape
	body.add_child(collision)
	add_child(body)
