extends Node

var spine_sprite: Node = null
# Called when the node enters the scene tree for the first time.
func _ready() -> void:
	spine_sprite = get_node_or_null("Visuals")
	set_idle()


# Called every frame. 'delta' is the elapsed time since the previous frame.
func _process(delta: float) -> void:
	pass

func set_idle():
	var state = spine_sprite.get_animation_state()
	if state == null:
		return
	state.set_animation("idle_loop", true, 0)
