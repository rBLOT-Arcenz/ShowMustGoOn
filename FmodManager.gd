extends Node2D

@export var musicPlayerFmodEmitter : FmodEventEmitter2D

func PlayPerfectSound() -> void :
	musicPlayerFmodEmitter.set_parameter("Synchronicity", 1)
