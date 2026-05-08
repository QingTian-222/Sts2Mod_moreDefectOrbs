extends Node2D


var spine_sprite: Node = null


func _ready():
	spine_sprite = get_node_or_null("Visuals")

	


# -------------------------
# ATTACK
# -------------------------
func play_attack(time_scale: float = 2.0):

	var state = spine_sprite.get_animation_state()
	if state == null:
		return
	var entry = state.set_animation("cast", false, 0)
	if entry != null:
		entry.set_time_scale(time_scale)



# -------------------------
# DIE
# -------------------------
func play_die(time_scale: float = 2.0):
	var state = spine_sprite.get_animation_state()
	if state == null:
		return
	var entry = state.set_animation("die", false, 0)
	if entry != null:
		entry.set_time_scale(time_scale)
		
		




# -------------------------
# IDLE
# -------------------------
func set_idle():
	if spine_sprite == null:
		return

	var state = spine_sprite.get_animation_state()
	if state == null:
		return
	state.set_animation("idle_loop", true, 0)
