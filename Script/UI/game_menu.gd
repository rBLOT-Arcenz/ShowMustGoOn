extends Node2D

@export var credits : Control
@export var settings : Control

# Called when the node enters the scene tree for the first time.
func _ready() -> void:
	pass # Replace with function body.


# Called every frame. 'delta' is the elapsed time since the previous frame.
func _process(delta: float) -> void:
	pass


func _on_play_pressed() -> void:
	get_tree().change_scene_to_file("res://Scene/Game.tscn")


func _on_credits_pressed() -> void:
	credits.visible = true


func _on_settings_pressed() -> void:
	settings.visible = true


func _on_quit_pressed() -> void:
	get_tree().quit()
