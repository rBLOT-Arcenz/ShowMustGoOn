extends Panel

var fmodManager : Node2D

# Called when the node enters the scene tree for the first time.
func _ready() -> void:
	fmodManager = get_node("/root/FmodManager")


# Called every frame. 'delta' is the elapsed time since the previous frame.
func _process(delta: float) -> void:
	pass


func _on_button_pressed() -> void:
	visible = false


func _on_music_slider_value_changed(value: float) -> void:
	fmodManager.setMusicVCAvalue(value)


func _on_sfx_slider_value_changed(value: float) -> void:
	fmodManager.setSFXVCAvalue(value)
	AudioServer.set_bus_volume_linear(1, value)


func _on_voice_slider_value_changed(value: float) -> void:
	fmodManager.setVoiceVCAvalue(value)
