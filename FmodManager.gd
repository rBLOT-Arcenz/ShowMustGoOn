extends Node2D

@export var musicPlayerFmodEmitter : FmodEventEmitter2D
@export var perfectTimingFmodEmitter : FmodEventEmitter2D
@export var goodTimingFmodEmitter : FmodEventEmitter2D
@export var crowdFmodEmitter : FmodEventEmitter2D
@export var maxCrowdness : int = 10
@export var spectatorsForMaxCrowdness : float = 1000
@export var selectDrummer : FmodEventEmitter2D
@export var selectSynth : FmodEventEmitter2D
@export var selectBassist : FmodEventEmitter2D
@export var selectGuitarist : FmodEventEmitter2D

var lastCrowdness : int = 0

func _ready() -> void :
	GameEvents.SpectatorsChanged.connect(OnSpectatorsChanged)
	GameEvents.InstrumentSelected.connect(OnInstrumentSelected)
	GameEvents.InstrumentUnlocked.connect(OnInstrumentUnlocked)

func _exit_tree() -> void :
	GameEvents.SpectatorsChanged.disconnect(OnSpectatorsChanged)
	GameEvents.InstrumentSelected.disconnect(OnInstrumentSelected)
	GameEvents.InstrumentUnlocked.disconnect(OnInstrumentUnlocked)

func OnSpectatorsChanged(spectators: float) -> void :
	var crowdness : int = clampi(roundi(spectators / spectatorsForMaxCrowdness * maxCrowdness), 0, maxCrowdness)
	if crowdness == lastCrowdness :
		return
	lastCrowdness = crowdness
	ChangeCrowdness(crowdness)

func OnInstrumentSelected(instrument: int) -> void :
	match instrument :
		0 : SelectGuitarist()
		1 : SelectDrummer()
		2 : SelectBassist()
		3 : SelectSynth()

func OnInstrumentUnlocked(instrument: int) -> void :
	ChangeUnlockInstrumentLevel(instrument)

func PlayPerfectSound() -> void :
	musicPlayerFmodEmitter.set_parameter("Synchronicity", 1)
	#perfectTimingFmodEmitter.start()
	
func PlayGoodSound() -> void :
	pass
	#goodTimingFmodEmitter.start()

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
	crowdFmodEmitter.start()
	
func ChangePlayer(selectplayer: int) -> void :
	musicPlayerFmodEmitter.set_parameter("Select_Player", selectplayer)

func ChangeMusic(music: int) -> void :
	musicPlayerFmodEmitter.set_parameter("Music", music)
	perfectTimingFmodEmitter.set_parameter("Music", music)

func ChangeCrowdness(crowdness: int) -> void :
	crowdFmodEmitter.set_parameter("Crowdness", crowdness)
	
func SelectDrummer() -> void :
	selectDrummer.start()
	
func SelectGuitarist() -> void :
	selectGuitarist.start()
	
func SelectSynth() -> void :
	selectSynth.start()
	
func SelectBassist() -> void :
	selectBassist.start()
	
