extends Node2D

@export var musicPlayerFmodEmitter : FmodEventEmitter2D
@export var competenceUnlockable : FmodEventEmitter2D
@export var goodTimingFmodEmitter : FmodEventEmitter2D
@export var crowdFmodEmitter : FmodEventEmitter2D
@export var maxCrowdness : int = 10
@export var spectatorsForMaxCrowdness : float = 1000
@export var selectDrummer : FmodEventEmitter2D
@export var selectSynth : FmodEventEmitter2D
@export var selectBassist : FmodEventEmitter2D
@export var selectGuitarist : FmodEventEmitter2D
@export var clickCompetence : FmodEventEmitter2D
@export var hoverCompetence : FmodEventEmitter2D
@export var comboBassist : FmodEventEmitter2D
@export var comboSynth : FmodEventEmitter2D
@export var comboGuitarist : FmodEventEmitter2D
@export var comboDrummer : FmodEventEmitter2D
@export var openingUpgrade : Resource
@export var fameUpgrade : Resource
@export var perfectUpgrade : Resource
@export var musiciansUpgrade : Resource
@export var musicsUpgrade : Resource
@export var openingConcert : FmodEventEmitter2D
@export var fameUnlockable : FmodEventEmitter2D
@export var perfectUnlockable : FmodEventEmitter2D
@export var musiciansUnlockable : FmodEventEmitter2D
@export var musicsUnlockable : FmodEventEmitter2D

var lastCrowdness : int = 0
var alreadyAffordable : Array[Resource] = []

func _ready() -> void :
	GameEvents.SpectatorsChanged.connect(OnSpectatorsChanged)
	GameEvents.InstrumentSelected.connect(OnInstrumentSelected)
	GameEvents.InstrumentUnlocked.connect(OnInstrumentUnlocked)
	GameEvents.UpgradePurchased.connect(OnUpgradePurchased)
	GameEvents.UpgradeHovered.connect(OnUpgradeHovered)
	GameEvents.UpgradeAffordable.connect(OnUpgradeAffordable)
	GameEvents.ComboSplashShown.connect(OnComboSplashShown)
	setMusicVCAvalue(1)
	setVoiceVCAvalue(1)
	setSFXVCAvalue(1)

func _exit_tree() -> void :
	GameEvents.SpectatorsChanged.disconnect(OnSpectatorsChanged)
	GameEvents.InstrumentSelected.disconnect(OnInstrumentSelected)
	GameEvents.InstrumentUnlocked.disconnect(OnInstrumentUnlocked)
	GameEvents.UpgradePurchased.disconnect(OnUpgradePurchased)
	GameEvents.UpgradeHovered.disconnect(OnUpgradeHovered)
	GameEvents.UpgradeAffordable.disconnect(OnUpgradeAffordable)
	GameEvents.ComboSplashShown.disconnect(OnComboSplashShown)

func setMusicVCAvalue(value : float) -> void:
	StudioVCA.set_volume(FmodAudioServer.get_vca_by_path("vca:/MUSIC"), value)

func setVoiceVCAvalue(value : float) -> void:
	StudioVCA.set_volume(FmodAudioServer.get_vca_by_path("vca:/VOICE"), value)

func setSFXVCAvalue(value : float) -> void:
	StudioVCA.set_volume(FmodAudioServer.get_vca_by_path("vca:/SFX"), value)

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

func OnComboSplashShown(instrument: int) -> void :
	match instrument :
		0 : comboGuitarist.start()
		1 : comboDrummer.start()
		2 : comboBassist.start()
		3 : comboSynth.start()

func OnInstrumentUnlocked(instrument: int) -> void :
	ChangeUnlockInstrumentLevel(instrument)

func OnUpgradePurchased(upgrade: Resource, _level: int) -> void :
	if upgrade == openingUpgrade :
		openingConcert.start()
	else :
		ClickCompetence()

func OnUpgradeHovered(_upgrade: Resource) -> void :
	HoverCompetence()

func OnUpgradeAffordable(upgrade: Resource) -> void :
	if alreadyAffordable.has(upgrade) :
		UnlockableCompetence()
		return
	alreadyAffordable.append(upgrade)

	if upgrade == fameUpgrade :
		fameUnlockable.start()
	elif upgrade == perfectUpgrade :
		perfectUnlockable.start()
	elif upgrade == musiciansUpgrade :
		musiciansUnlockable.start()
	elif upgrade == musicsUpgrade :
		musicsUnlockable.start()
	else :
		UnlockableCompetence()

func PlayPerfectSound() -> void :
	musicPlayerFmodEmitter.set_parameter("Synchronicity", 1)
	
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
	comboBassist.set_parameter("Music", music)
	comboGuitarist.set_parameter("Music", music)
	comboDrummer.set_parameter("Music", music)
	comboSynth.set_parameter("Music", music)
	#competenceUnlockable.set_parameter("Music", music)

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

func ClickCompetence() -> void :
	clickCompetence.start()

func HoverCompetence() -> void :
	hoverCompetence.start()

func UnlockableCompetence() -> void :
	competenceUnlockable.start()
