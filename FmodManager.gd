extends Node2D

@export var musicPlayerFmodEmitter : FmodEventEmitter2D
@export var perfectTimingFmodEmitter : FmodEventEmitter2D
@export var goodTimingFmodEmitter : FmodEventEmitter2D
@export var crowdFmodEmitter : FmodEventEmitter2D

func PlayPerfectSound() -> void :
	musicPlayerFmodEmitter.set_parameter("Synchronicity", 1)
	perfectTimingFmodEmitter.start()
	
func PlayGoodSound() -> void :
	goodTimingFmodEmitter.start()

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
	
func ChangePlayer(selectplayer: int) -> void :
	musicPlayerFmodEmitter.set_parameter("Select_Player", selectplayer)

func ChangeMusic(music: int) -> void :
	musicPlayerFmodEmitter.set_parameter("Music", music)

func ChangeCrowdness(crowdness: int) -> void :
	crowdFmodEmitter.set_parameter("Crowdness", crowdness)
	
