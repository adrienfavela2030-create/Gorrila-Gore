extends CharacterBody3D

@export_range(0.5, 2.5, 0.05) var movement_sensitivity := 1.0
@export_range(1.0, 12.0, 0.5) var maximum_speed := 7.0
@export_range(15.0, 90.0, 5.0) var snap_turn_degrees := 45.0
@export var snap_turning := true
@export var climbing_acceleration := 8.0

@onready var xr_origin: XROrigin3D = $XROrigin
@onready var head: XRCamera3D = $XROrigin/Head
@onready var left_controller: XRController3D = $XROrigin/LeftController
@onready var right_controller: XRController3D = $XROrigin/RightController
@onready var left_contact: Area3D = $XROrigin/LeftController/Contact
@onready var right_contact: Area3D = $XROrigin/RightController/Contact

var previous_left_hand := Vector3.ZERO
var previous_right_hand := Vector3.ZERO
var left_hand_ready := false
var right_hand_ready := false
var snap_ready := true
var xr_active := false


func _ready() -> void:
	_register_desktop_inputs()
	_start_xr()
	previous_left_hand = left_controller.global_position
	previous_right_hand = right_controller.global_position
	left_hand_ready = true
	right_hand_ready = true


func _register_desktop_inputs() -> void:
	_add_key_action("move_forward", KEY_W)
	_add_key_action("move_back", KEY_S)
	_add_key_action("move_left", KEY_A)
	_add_key_action("move_right", KEY_D)
	_add_key_action("jump", KEY_SPACE)
	InputMap.add_action("climb")


func _add_key_action(action_name: StringName, key: Key) -> void:
	if not InputMap.has_action(action_name):
		InputMap.add_action(action_name)
	var event := InputEventKey.new()
	event.physical_keycode = key
	InputMap.action_add_event(action_name, event)


func _start_xr() -> void:
	var openxr := XRServer.find_interface("OpenXR")
	if openxr == null:
		push_warning("OpenXR runtime unavailable; running with a desktop camera.")
		return
	if not openxr.is_initialized() and not openxr.initialize():
		push_warning("OpenXR failed to initialize; running with a desktop camera.")
		return
	get_viewport().use_xr = true
	xr_active = true


func _physics_process(delta: float) -> void:
	if xr_active:
		_apply_hand_push(left_controller.global_position, previous_left_hand, left_hand_ready,
			left_contact, delta)
		_apply_hand_push(right_controller.global_position, previous_right_hand, right_hand_ready,
			right_contact, delta)
		previous_left_hand = left_controller.global_position
		previous_right_hand = right_controller.global_position
		left_hand_ready = true
		right_hand_ready = true
		_apply_turn()
	else:
		_apply_desktop_controls(delta)

	velocity.y -= ProjectSettings.get_setting("physics/3d/default_gravity") * delta
	_limit_horizontal_speed()
	move_and_slide()


func _apply_hand_push(hand_position: Vector3, previous_position: Vector3,
		has_previous: bool, contact: Area3D, delta: float) -> void:
	if not has_previous or delta <= 0.0 or contact.get_overlapping_bodies().is_empty():
		return
	var hand_delta := hand_position - previous_position
	velocity -= hand_delta / delta * movement_sensitivity
	if Input.is_action_pressed("climb"):
		velocity.y += climbing_acceleration * delta


func _apply_turn() -> void:
	var turn_axis := right_controller.get_vector2("primary")
	if absf(turn_axis.x) < 0.65:
		snap_ready = true
		return
	if snap_turning:
		if snap_ready:
			rotate_y(deg_to_rad(-signf(turn_axis.x) * snap_turn_degrees))
			snap_ready = false
	else:
		rotate_y(-turn_axis.x * 1.2 * get_physics_process_delta_time())


func _apply_desktop_controls(delta: float) -> void:
	var input := Input.get_vector("move_left", "move_right", "move_forward", "move_back")
	var direction := (transform.basis * Vector3(input.x, 0.0, input.y)).normalized()
	velocity.x = move_toward(velocity.x, direction.x * maximum_speed, 18.0 * delta)
	velocity.z = move_toward(velocity.z, direction.z * maximum_speed, 18.0 * delta)
	if is_on_floor() and Input.is_action_just_pressed("jump"):
		velocity.y = 5.5


func _limit_horizontal_speed() -> void:
	var horizontal := Vector2(velocity.x, velocity.z)
	if horizontal.length() > maximum_speed:
		horizontal = horizontal.normalized() * maximum_speed
		velocity.x = horizontal.x
		velocity.z = horizontal.y
