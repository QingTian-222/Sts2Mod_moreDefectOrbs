extends Node2D


signal attack_finished
signal die_finished

var spine_sprite: Node = null


func _ready():
	spine_sprite = get_node_or_null("Visuals")
	set_idle()
	


# -------------------------
# ATTACK
# -------------------------
func play_attack(time_scale: float = 1.0):

	var state = spine_sprite.get_animation_state()
	if state == null:
		return
	var entry = state.set_animation("attack", false, 0)
	if entry != null:
		entry.set_time_scale(time_scale)
	emit_signal("attack_finished")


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
