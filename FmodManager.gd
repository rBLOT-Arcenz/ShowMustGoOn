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
@export var nameGuitarist : FmodEventEmitter2D
@export var nameDrummer : FmodEventEmitter2D
@export var nameBassist : FmodEventEmitter2D
@export var nameSynth : FmodEventEmitter2D
@export var killingIt : FmodEventEmitter2D
@export var hoverMusician : FmodEventEmitter2D
@export var menuMusic : FmodEventEmitter2D
@export var menuHover : FmodEventEmitter2D
@export var menuClick : FmodEventEmitter2D
@export var levelUpGuitarist : FmodEventEmitter2D
@export var levelUpDrummer : FmodEventEmitter2D
@export var levelUpBassist : FmodEventEmitter2D
@export var levelUpSynth : FmodEventEmitter2D
@export var journalistVoice : FmodEventEmitter2D
@export_file("*.tscn") var gameScene : String
@export_file("*.tscn") var menuScene : String
@export_file("*.tscn") var endScene : String

var lastCrowdness : int = 0
var alreadyAffordable : Array[Resource] = []
var alreadyLeveledUp : Array[int] = []
var killingItPlayed : bool = false

func _ready() -> void :
	GameEvents.SpectatorsChanged.connect(OnSpectatorsChanged)
	GameEvents.InstrumentHovered.connect(OnInstrumentHovered)
	GameEvents.InstrumentSelected.connect(OnInstrumentSelected)
	GameEvents.InstrumentUnlocked.connect(OnInstrumentUnlocked)
	GameEvents.UpgradePurchased.connect(OnUpgradePurchased)
	GameEvents.UpgradeHovered.connect(OnUpgradeHovered)
	GameEvents.UpgradeAffordable.connect(OnUpgradeAffordable)
	GameEvents.ComboSplashShown.connect(OnComboSplashShown)
	GameEvents.ComboChanged.connect(OnComboChanged)
	GameEvents.MusicianLevelChanged.connect(OnMusicianLevelChanged)
	GameEvents.MenuButtonHovered.connect(OnMenuButtonHovered)
	GameEvents.MenuButtonPressed.connect(OnMenuButtonPressed)
	get_tree().scene_changed.connect(OnSceneChanged)
	OnSceneChanged.call_deferred()
	setMusicVCAvalue(1)
	setVoiceVCAvalue(1)
	setSFXVCAvalue(1)

func _exit_tree() -> void :
	GameEvents.SpectatorsChanged.disconnect(OnSpectatorsChanged)
	GameEvents.InstrumentHovered.disconnect(OnInstrumentHovered)
	GameEvents.InstrumentSelected.disconnect(OnInstrumentSelected)
	GameEvents.InstrumentUnlocked.disconnect(OnInstrumentUnlocked)
	GameEvents.UpgradePurchased.disconnect(OnUpgradePurchased)
	GameEvents.UpgradeHovered.disconnect(OnUpgradeHovered)
	GameEvents.UpgradeAffordable.disconnect(OnUpgradeAffordable)
	GameEvents.ComboSplashShown.disconnect(OnComboSplashShown)
	GameEvents.ComboChanged.disconnect(OnComboChanged)
	GameEvents.MusicianLevelChanged.disconnect(OnMusicianLevelChanged)
	GameEvents.MenuButtonHovered.disconnect(OnMenuButtonHovered)
	GameEvents.MenuButtonPressed.disconnect(OnMenuButtonPressed)
	get_tree().scene_changed.disconnect(OnSceneChanged)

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

func OnInstrumentHovered(_instrument: int) -> void :
	hoverMusician.start()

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
	PlayMusicianName(instrument)

func OnComboChanged(_streak: int, _tier: Resource, nextTier: Resource) -> void :
	if killingItPlayed or nextTier != null :
		return
	killingItPlayed = true
	killingIt.start()

func OnMusicianLevelChanged(instrument: int, _level: int) -> void :
	if alreadyLeveledUp.has(instrument) :
		return
	alreadyLeveledUp.append(instrument)
	PlayFirstLevelUp(instrument)

func OnMenuButtonHovered() -> void :
	menuHover.start()

func OnMenuButtonPressed() -> void :
	menuClick.start()

func OnSceneChanged() -> void :
	if get_tree().current_scene == null :
		return

	match get_tree().current_scene.scene_file_path :
		menuScene :
			ResetConcert()
			menuMusic.start()
		gameScene :
			ResetConcert()
			menuMusic.stop()
		endScene :
			journalistVoice.start()

func ResetConcert() -> void :
	musicPlayerFmodEmitter.stop()
	crowdFmodEmitter.stop()
	journalistVoice.stop()
	ChangeMusic(0)
	ChangeUnlockInstrumentLevel(0)
	ChangeGuitarLevel(1)
	ChangeDrumsLevel(1)
	ChangeBassLevel(1)
	ChangeSynthLevel(1)
	musicPlayerFmodEmitter.set_parameter("Synchronicity", 0)
	ChangeCrowdness(0)
	lastCrowdness = 0
	alreadyAffordable.clear()
	alreadyLeveledUp.clear()
	killingItPlayed = false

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

func PlayFirstLevelUp(instrument: int) -> void :
	match instrument :
		0 : levelUpGuitarist.start()
		1 : levelUpDrummer.start()
		2 : levelUpBassist.start()
		3 : levelUpSynth.start()

func PlayMusicianName(instrument: int) -> void :
	match instrument :
		0 : nameGuitarist.start()
		1 : nameDrummer.start()
		2 : nameBassist.start()
		3 : nameSynth.start()

func ClickCompetence() -> void :
	clickCompetence.start()

func HoverCompetence() -> void :
	hoverCompetence.start()

func UnlockableCompetence() -> void :
	competenceUnlockable.start()
