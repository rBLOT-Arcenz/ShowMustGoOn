extends Node2D

@export var musicPlayerFmodEmitter : FmodEventEmitter2D

func PlayPerfectSound() -> void :
	musicPlayerFmodEmitter.set_parameter("Synchronicity", 1)

func ChangeUnlockInstrumentLevel(level : int) -> void :
	musicPlayerFmodEmitter.set_parameter("Enable Players", level)
	
func ChangeCurrentSelectedInstrument(instrument:int) -> void :
	musicPlayerFmodEmitter.set_parameter("Select_Player", instrument)

func ChangeGuitarLevel(level: int) -> void:
	musicPlayerFmodEmitter.set_parameter("Guitar_Level", level)
func ChangeDrumsLevel(level: int) -> void:
	musicPlayerFmodEmitter.set_parameter("Drums Level", level)
func ChangeBassLevel(level: int) -> void:
	musicPlayerFmodEmitter.set_parameter("Bass_Level", level)
func ChangeSynthLevel(level: int) -> void:
	musicPlayerFmodEmitter.set_parameter("Synth_Level", level)
	
func PlayMusic() -> void :
	musicPlayerFmodEmitter.start()
