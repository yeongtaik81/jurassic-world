extends Node2D

onready var _weather = $Weather
onready var _statuses = $HUD/Statuses
onready var _hud = $HUD
onready var _ranch_map = $RanchMap


func _ready():
	if _ranch_map and not _ranch_map.is_connected("section_selected", self, "_on_ranch_section_selected"):
		_ranch_map.connect("section_selected", self, "_on_ranch_section_selected")
	if _hud:
		_hud.set_selected_section("main_lab")
	if _ranch_map:
		_ranch_map.set_selected_section("main_lab")

func get_temperature():
	return _weather.temperature

func get_sun_strength():
	return _weather.sun_strength

func get_watcher():
	return _statuses


func _on_ranch_section_selected(section_id):
	if _hud:
		_hud.set_selected_section(section_id)
