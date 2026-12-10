class_name MyFmodEventEmitter2D
extends FmodEventEmitter2D

@export var autoplay := true


func _ready() -> void:
	if autoplay:
		start()
