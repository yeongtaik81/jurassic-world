extends Node

signal state_changed

const RESOURCE_TICK_SECONDS = 10.0
const AUTO_SAVE_INTERVAL_SECONDS = 10.0
const BASE_RESOURCE_PER_TICK = 10
const RESOURCE_PER_LEVEL_BONUS = 4
const MAX_SUPPORT_BUILDINGS = 10
const MAX_DINO_LEVEL = 20
const PROFILE_SLOT_COUNT = 3
const PROFILE_DIRECTORY = "user://profiles"
const MAX_OFFLINE_REWARD_SECONDS = 8 * 60 * 60

var vegetables = 0
var meat = 0
var pending_vegetables = 0
var pending_meat = 0

var main_lab_level = 1
var herbivore_lab_level = 0
var carnivore_lab_level = 0

var farms = [1]
var zoos = [1]

var herbivore_pen = []
var carnivore_pen = []

var battle_stage = 1
var last_event = "메인 연구소가 가동을 시작했습니다."
var active_profile_slot = -1
var ranch_name = ""
var profile_summaries = []
var last_saved_at = 0
var last_offline_reward = {}

var _resource_tick_elapsed = 0.0
var _autosave_elapsed = 0.0
var _next_dino_id = 1

var herbivore_species = [
	{
		"id": "gallimimus",
		"name": "갈리미무스",
		"family": "herbivore",
		"unlock_level": 1,
		"base_attack": 8,
		"base_defense": 11,
		"attack_growth": 2,
		"defense_growth": 3,
		"create_cost_vegetables": 40,
		"create_cost_meat": 6,
		"sell_vegetables": 28,
		"sell_meat": 10
	},
	{
		"id": "struthiomimus",
		"name": "스트루티오미무스",
		"family": "herbivore",
		"unlock_level": 2,
		"base_attack": 10,
		"base_defense": 12,
		"attack_growth": 3,
		"defense_growth": 3,
		"create_cost_vegetables": 50,
		"create_cost_meat": 8,
		"sell_vegetables": 34,
		"sell_meat": 12
	},
	{
		"id": "parasaurolophus",
		"name": "파라사우롤로푸스",
		"family": "herbivore",
		"unlock_level": 3,
		"base_attack": 12,
		"base_defense": 16,
		"attack_growth": 3,
		"defense_growth": 4,
		"create_cost_vegetables": 66,
		"create_cost_meat": 10,
		"sell_vegetables": 42,
		"sell_meat": 14
	},
	{
		"id": "sinoceratops",
		"name": "시노케라톱스",
		"family": "herbivore",
		"unlock_level": 4,
		"base_attack": 15,
		"base_defense": 19,
		"attack_growth": 4,
		"defense_growth": 4,
		"create_cost_vegetables": 78,
		"create_cost_meat": 12,
		"sell_vegetables": 52,
		"sell_meat": 18
	},
	{
		"id": "triceratops",
		"name": "트리케라톱스",
		"family": "herbivore",
		"unlock_level": 5,
		"base_attack": 18,
		"base_defense": 22,
		"attack_growth": 4,
		"defense_growth": 5,
		"create_cost_vegetables": 92,
		"create_cost_meat": 14,
		"sell_vegetables": 62,
		"sell_meat": 22
	},
	{
		"id": "stegosaurus",
		"name": "스테고사우루스",
		"family": "herbivore",
		"unlock_level": 6,
		"base_attack": 20,
		"base_defense": 26,
		"attack_growth": 4,
		"defense_growth": 5,
		"create_cost_vegetables": 108,
		"create_cost_meat": 16,
		"sell_vegetables": 74,
		"sell_meat": 24
	},
	{
		"id": "ankylosaurus",
		"name": "안킬로사우루스",
		"family": "herbivore",
		"unlock_level": 7,
		"base_attack": 23,
		"base_defense": 30,
		"attack_growth": 5,
		"defense_growth": 6,
		"create_cost_vegetables": 126,
		"create_cost_meat": 18,
		"sell_vegetables": 88,
		"sell_meat": 28
	},
	{
		"id": "nasutoceratops",
		"name": "나수토케라톱스",
		"family": "herbivore",
		"unlock_level": 8,
		"base_attack": 26,
		"base_defense": 32,
		"attack_growth": 5,
		"defense_growth": 6,
		"create_cost_vegetables": 142,
		"create_cost_meat": 20,
		"sell_vegetables": 100,
		"sell_meat": 32
	},
	{
		"id": "apatosaurus",
		"name": "아파토사우루스",
		"family": "herbivore",
		"unlock_level": 9,
		"base_attack": 28,
		"base_defense": 36,
		"attack_growth": 5,
		"defense_growth": 7,
		"create_cost_vegetables": 160,
		"create_cost_meat": 24,
		"sell_vegetables": 118,
		"sell_meat": 38
	},
	{
		"id": "brachiosaurus",
		"name": "브라키오사우루스",
		"family": "herbivore",
		"unlock_level": 10,
		"base_attack": 32,
		"base_defense": 40,
		"attack_growth": 6,
		"defense_growth": 7,
		"create_cost_vegetables": 184,
		"create_cost_meat": 28,
		"sell_vegetables": 138,
		"sell_meat": 44
	}
]

var carnivore_species = [
	{
		"id": "dilophosaurus",
		"name": "딜로포사우루스",
		"family": "carnivore",
		"unlock_level": 1,
		"base_attack": 14,
		"base_defense": 8,
		"attack_growth": 4,
		"defense_growth": 2,
		"create_cost_vegetables": 10,
		"create_cost_meat": 46,
		"sell_vegetables": 12,
		"sell_meat": 30
	},
	{
		"id": "velociraptor",
		"name": "벨로시랩터",
		"family": "carnivore",
		"unlock_level": 2,
		"base_attack": 16,
		"base_defense": 10,
		"attack_growth": 4,
		"defense_growth": 3,
		"create_cost_vegetables": 12,
		"create_cost_meat": 54,
		"sell_vegetables": 14,
		"sell_meat": 38
	},
	{
		"id": "ceratosaurus",
		"name": "케라토사우루스",
		"family": "carnivore",
		"unlock_level": 3,
		"base_attack": 19,
		"base_defense": 12,
		"attack_growth": 5,
		"defense_growth": 3,
		"create_cost_vegetables": 14,
		"create_cost_meat": 66,
		"sell_vegetables": 18,
		"sell_meat": 46
	},
	{
		"id": "carnotaurus",
		"name": "카르노타우루스",
		"family": "carnivore",
		"unlock_level": 4,
		"base_attack": 22,
		"base_defense": 14,
		"attack_growth": 5,
		"defense_growth": 4,
		"create_cost_vegetables": 16,
		"create_cost_meat": 80,
		"sell_vegetables": 22,
		"sell_meat": 56
	},
	{
		"id": "allosaurus",
		"name": "알로사우루스",
		"family": "carnivore",
		"unlock_level": 5,
		"base_attack": 25,
		"base_defense": 16,
		"attack_growth": 6,
		"defense_growth": 4,
		"create_cost_vegetables": 20,
		"create_cost_meat": 96,
		"sell_vegetables": 28,
		"sell_meat": 68
	},
	{
		"id": "baryonyx",
		"name": "바리오닉스",
		"family": "carnivore",
		"unlock_level": 6,
		"base_attack": 28,
		"base_defense": 18,
		"attack_growth": 6,
		"defense_growth": 4,
		"create_cost_vegetables": 22,
		"create_cost_meat": 112,
		"sell_vegetables": 30,
		"sell_meat": 80
	},
	{
		"id": "tyrannosaurus",
		"name": "티라노사우루스 렉스",
		"family": "carnivore",
		"unlock_level": 7,
		"base_attack": 34,
		"base_defense": 22,
		"attack_growth": 7,
		"defense_growth": 5,
		"create_cost_vegetables": 24,
		"create_cost_meat": 130,
		"sell_vegetables": 38,
		"sell_meat": 96
	},
	{
		"id": "atrociraptor",
		"name": "아트로시랩터",
		"family": "carnivore",
		"unlock_level": 8,
		"base_attack": 37,
		"base_defense": 24,
		"attack_growth": 7,
		"defense_growth": 5,
		"create_cost_vegetables": 28,
		"create_cost_meat": 148,
		"sell_vegetables": 42,
		"sell_meat": 108
	},
	{
		"id": "indoraptor",
		"name": "인도랩터",
		"family": "carnivore",
		"unlock_level": 9,
		"base_attack": 42,
		"base_defense": 26,
		"attack_growth": 8,
		"defense_growth": 5,
		"create_cost_vegetables": 34,
		"create_cost_meat": 170,
		"sell_vegetables": 50,
		"sell_meat": 124
	},
	{
		"id": "indominus",
		"name": "인도미누스 렉스",
		"family": "carnivore",
		"unlock_level": 10,
		"base_attack": 48,
		"base_defense": 30,
		"attack_growth": 9,
		"defense_growth": 6,
		"create_cost_vegetables": 40,
		"create_cost_meat": 196,
		"sell_vegetables": 60,
		"sell_meat": 144
	}
]

var enemy_waves = [
	{"name": "도망친 랩터 떼", "power": 40, "reward_vegetables": 60, "reward_meat": 60},
	{"name": "습지 사냥꾼 무리", "power": 75, "reward_vegetables": 90, "reward_meat": 90},
	{"name": "장갑 공룡 폭주", "power": 120, "reward_vegetables": 120, "reward_meat": 120},
	{"name": "암시장 수송대", "power": 175, "reward_vegetables": 170, "reward_meat": 170},
	{"name": "밀렵꾼 정예 부대", "power": 240, "reward_vegetables": 230, "reward_meat": 230},
	{"name": "유전자 실험체", "power": 320, "reward_vegetables": 300, "reward_meat": 300},
	{"name": "악당 연구소 수비대", "power": 420, "reward_vegetables": 380, "reward_meat": 380},
	{"name": "대형 포식자 군단", "power": 540, "reward_vegetables": 480, "reward_meat": 480}
]


func _ready():
	set_process(true)
	_ensure_profile_directory()
	_reset_runtime_state()
	_load_profile_summaries()
	last_event = "프로필을 선택해 주세요."
	emit_signal("state_changed")


func _process(delta):
	_resource_tick_elapsed += delta
	_autosave_elapsed += delta
	while _resource_tick_elapsed >= RESOURCE_TICK_SECONDS:
		_resource_tick_elapsed -= RESOURCE_TICK_SECONDS
		_grant_passive_resources()
	if has_active_profile() and _autosave_elapsed >= AUTO_SAVE_INTERVAL_SECONDS:
		_autosave_elapsed = 0.0
		_write_active_profile()


func _notification(what):
	if what == MainLoop.NOTIFICATION_WM_QUIT_REQUEST and has_active_profile():
		_write_active_profile()


func get_seconds_until_next_tick():
	return max(0.0, RESOURCE_TICK_SECONDS - _resource_tick_elapsed)


func has_active_profile():
	return active_profile_slot != -1


func get_profile_summary(slot):
	for summary in profile_summaries:
		if summary["slot"] == slot:
			return summary
	return {
		"slot": slot,
		"exists": false,
		"ranch_name": "",
		"main_lab_level": 1,
		"updated_at": 0
	}


func create_profile(slot, requested_name):
	if slot < 1 or slot > PROFILE_SLOT_COUNT:
		return _fail("존재하지 않는 프로필 슬롯입니다.")

	_reset_runtime_state()
	active_profile_slot = slot
	ranch_name = requested_name.strip_edges()
	if ranch_name == "":
		ranch_name = "목장 %d" % slot

	if not _write_active_profile():
		return _fail("새 프로필을 저장하지 못했습니다.")

	_load_profile_summaries()
	_emit_state_changed("%s 프로필을 만들었습니다." % ranch_name)
	return true


func load_profile(slot):
	var path = _get_profile_path(slot)
	if not _profile_exists(slot):
		return _fail("선택한 슬롯에 저장된 프로필이 없습니다.")

	var config = ConfigFile.new()
	var result = config.load(path)
	if result != OK:
		return _fail("프로필을 불러오지 못했습니다.")

	var saved_at = int(config.get_value("meta", "updated_at", 0))

	var state_json = str(config.get_value("data", "state", ""))
	var parsed = parse_json(state_json)
	if typeof(parsed) != TYPE_DICTIONARY:
		return _fail("프로필 데이터 형식이 올바르지 않습니다.")

	_reset_runtime_state()
	_apply_state(parsed)
	active_profile_slot = slot
	if ranch_name == "":
		ranch_name = str(config.get_value("meta", "ranch_name", "목장 %d" % slot))

	var offline_reward = _apply_offline_reward(saved_at)
	_load_profile_summaries()
	_emit_state_changed(_build_profile_loaded_message(offline_reward))
	return true


func reset_profile(slot):
	if slot < 1 or slot > PROFILE_SLOT_COUNT:
		return _fail("존재하지 않는 프로필 슬롯입니다.")
	if not _profile_exists(slot):
		return _fail("초기화할 프로필이 없습니다.")

	var dir = Directory.new()
	var result = dir.remove(_get_profile_path(slot))
	if result != OK:
		return _fail("프로필을 초기화하지 못했습니다.")

	if active_profile_slot == slot:
		_reset_runtime_state()
		last_event = "프로필이 초기화되었습니다. 다시 선택해 주세요."
	else:
		last_event = "%d번 프로필 슬롯을 초기화했습니다." % slot

	_load_profile_summaries()
	emit_signal("state_changed")
	return true


func save_active_profile():
	if not has_active_profile():
		return _fail("먼저 프로필을 선택해 주세요.")
	if not _write_active_profile():
		return _fail("프로필 저장에 실패했습니다.")

	_load_profile_summaries()
	_emit_state_changed("%s 프로필을 저장했습니다." % ranch_name)
	return true


func get_support_building_limit():
	return min(main_lab_level, MAX_SUPPORT_BUILDINGS)


func get_building_max_level():
	return main_lab_level


func get_herbivore_lab_cap():
	if main_lab_level < 5:
		return 0
	return 1 + int(floor(float(main_lab_level - 5) / 5.0))


func get_carnivore_lab_cap():
	if main_lab_level < 10:
		return 0
	return 1 + int(floor(float(main_lab_level - 10) / 5.0))


func get_main_lab_upgrade_cost():
	return {"vegetables": 300 * main_lab_level, "meat": 300 * main_lab_level}


func get_farm_build_cost():
	var next_count = farms.size() + 1
	return {"vegetables": 120 * next_count, "meat": 80 * next_count}


func get_zoo_build_cost():
	var next_count = zoos.size() + 1
	return {"vegetables": 80 * next_count, "meat": 120 * next_count}


func get_farm_upgrade_cost(index):
	var next_level = farms[index] + 1
	return {"vegetables": 90 * next_level, "meat": 45 * next_level}


func get_zoo_upgrade_cost(index):
	var next_level = zoos[index] + 1
	return {"vegetables": 45 * next_level, "meat": 90 * next_level}


func get_lab_build_cost(kind):
	if kind == "herbivore":
		return {"vegetables": 240, "meat": 120}
	return {"vegetables": 160, "meat": 260}


func get_lab_upgrade_cost(kind):
	var next_level = 1
	if kind == "herbivore":
		next_level = herbivore_lab_level + 1
		return {"vegetables": 170 * next_level, "meat": 120 * next_level}
	next_level = carnivore_lab_level + 1
	return {"vegetables": 130 * next_level, "meat": 180 * next_level}


func get_resource_gain_for_level(level):
	return BASE_RESOURCE_PER_TICK + max(0, level - 1) * RESOURCE_PER_LEVEL_BONUS


func get_total_vegetable_gain_per_tick():
	var total = 0
	for level in farms:
		total += get_resource_gain_for_level(level)
	return total


func get_total_meat_gain_per_tick():
	var total = 0
	for level in zoos:
		total += get_resource_gain_for_level(level)
	return total


func get_pending_capacity(resource_kind):
	var gain_per_tick = get_total_vegetable_gain_per_tick()
	if resource_kind == "meat":
		gain_per_tick = get_total_meat_gain_per_tick()

	var ticks_per_hour = int(floor(3600.0 / RESOURCE_TICK_SECONDS))
	return gain_per_tick * ticks_per_hour * max(1, main_lab_level)


func build_farm():
	if farms.size() >= get_support_building_limit():
		return _fail("농장은 메인 연구소 레벨만큼만 지을 수 있습니다.")

	var cost = get_farm_build_cost()
	if not _spend_resources(cost):
		return _fail("농장을 지을 자원이 부족합니다.")

	farms.append(1)
	_emit_state_changed("채소 농장을 새로 지었습니다.")
	return true


func build_zoo():
	if zoos.size() >= get_support_building_limit():
		return _fail("동물원은 메인 연구소 레벨만큼만 지을 수 있습니다.")

	var cost = get_zoo_build_cost()
	if not _spend_resources(cost):
		return _fail("동물원을 지을 자원이 부족합니다.")

	zoos.append(1)
	_emit_state_changed("고기 생산용 동물원을 새로 지었습니다.")
	return true


func collect_farm_harvest():
	if pending_vegetables <= 0:
		return _fail("아직 수확할 채소가 없습니다.")

	var collected = pending_vegetables
	pending_vegetables = 0
	vegetables += collected
	_emit_state_changed("채소 %d를 수확해 창고로 옮겼습니다." % collected)
	return true


func collect_zoo_harvest():
	if pending_meat <= 0:
		return _fail("아직 수확할 고기가 없습니다.")

	var collected = pending_meat
	pending_meat = 0
	meat += collected
	_emit_state_changed("고기 %d를 수확해 창고로 옮겼습니다." % collected)
	return true


func upgrade_farm(index):
	if index < 0 or index >= farms.size():
		return _fail("존재하지 않는 농장입니다.")
	if farms[index] >= get_building_max_level():
		return _fail("농장 레벨은 메인 연구소 레벨을 넘길 수 없습니다.")

	var cost = get_farm_upgrade_cost(index)
	if not _spend_resources(cost):
		return _fail("농장을 업그레이드할 자원이 부족합니다.")

	farms[index] += 1
	_emit_state_changed("채소 농장 %d번이 레벨 %d이 되었습니다." % [index + 1, farms[index]])
	return true


func upgrade_zoo(index):
	if index < 0 or index >= zoos.size():
		return _fail("존재하지 않는 동물원입니다.")
	if zoos[index] >= get_building_max_level():
		return _fail("동물원 레벨은 메인 연구소 레벨을 넘길 수 없습니다.")

	var cost = get_zoo_upgrade_cost(index)
	if not _spend_resources(cost):
		return _fail("동물원을 업그레이드할 자원이 부족합니다.")

	zoos[index] += 1
	_emit_state_changed("동물원 %d번이 레벨 %d이 되었습니다." % [index + 1, zoos[index]])
	return true


func upgrade_main_lab():
	var cost = get_main_lab_upgrade_cost()
	if not _spend_resources(cost):
		return _fail("메인 연구소를 올릴 채소와 고기가 부족합니다.")

	main_lab_level += 1
	_emit_state_changed("메인 연구소가 레벨 %d이 되었습니다." % main_lab_level)
	return true


func upgrade_lab(kind):
	if kind == "herbivore":
		return _upgrade_lab_internal(
			kind,
			herbivore_lab_level,
			get_herbivore_lab_cap(),
			main_lab_level >= 5,
			"초식공룡 연구소"
		)

	return _upgrade_lab_internal(
		kind,
		carnivore_lab_level,
		get_carnivore_lab_cap(),
		main_lab_level >= 10,
		"육식공룡 연구소"
	)


func get_species_by_family(family):
	if family == "herbivore":
		return herbivore_species
	return carnivore_species


func get_unlocked_species(family):
	var unlocked = []
	var lab_level = herbivore_lab_level
	if family == "carnivore":
		lab_level = carnivore_lab_level

	for species in get_species_by_family(family):
		if species["unlock_level"] <= lab_level:
			unlocked.append(species)

	return unlocked


func get_locked_species(family):
	var locked = []
	var lab_level = herbivore_lab_level
	if family == "carnivore":
		lab_level = carnivore_lab_level

	for species in get_species_by_family(family):
		if species["unlock_level"] > lab_level:
			locked.append(species)

	return locked


func create_dino(species_id):
	var species = get_species(species_id)
	if species.empty():
		return _fail("알 수 없는 공룡입니다.")

	var lab_level = herbivore_lab_level
	if species["family"] == "carnivore":
		lab_level = carnivore_lab_level

	if lab_level < species["unlock_level"]:
		return _fail("%s 연구가 아직 끝나지 않았습니다." % species["name"])

	var cost = get_dino_create_cost(species_id)
	if not _spend_resources(cost):
		return _fail("%s 생산에 필요한 자원이 부족합니다." % species["name"])

	var dino = {
		"id": _next_dino_id,
		"species_id": species["id"],
		"name": species["name"],
		"family": species["family"],
		"level": 1,
		"attack": species["base_attack"],
		"defense": species["base_defense"]
	}
	_next_dino_id += 1

	if species["family"] == "herbivore":
		herbivore_pen.append(dino)
	else:
		carnivore_pen.append(dino)

	_emit_state_changed("%s 한 마리가 우리에 합류했습니다." % species["name"])
	return true


func get_dino_create_cost(species_id):
	var species = get_species(species_id)
	if species.empty():
		return {"vegetables": 0, "meat": 0}
	return {
		"vegetables": species["create_cost_vegetables"],
		"meat": species["create_cost_meat"]
	}


func level_up_dino(family, dino_id):
	var entry = _find_dino(family, dino_id)
	if entry.empty():
		return _fail("공룡을 찾을 수 없습니다.")

	var pen = herbivore_pen
	if family == "carnivore":
		pen = carnivore_pen

	var dino = pen[entry["index"]]
	if dino["level"] >= MAX_DINO_LEVEL:
		return _fail("%s은(는) 이미 최고 레벨입니다." % dino["name"])

	var cost = get_dino_level_up_cost(family, dino_id)
	if not _spend_resources(cost):
		return _fail("%s 레벨업 자원이 부족합니다." % dino["name"])

	var species = get_species(dino["species_id"])
	dino["level"] += 1
	dino["attack"] += species["attack_growth"]
	dino["defense"] += species["defense_growth"]
	pen[entry["index"]] = dino

	if family == "herbivore":
		herbivore_pen = pen
	else:
		carnivore_pen = pen

	_emit_state_changed("%s이(가) 레벨 %d이 되었습니다." % [dino["name"], dino["level"]])
	return true


func get_dino_level_up_cost(family, dino_id):
	var entry = _find_dino(family, dino_id)
	if entry.empty():
		return {"vegetables": 0, "meat": 0}

	var pen = herbivore_pen
	if family == "carnivore":
		pen = carnivore_pen

	var dino = pen[entry["index"]]
	var base = 18 * dino["level"]
	if family == "herbivore":
		return {"vegetables": base + 12, "meat": int(base / 2) + 6}
	return {"vegetables": int(base / 2) + 6, "meat": base + 12}


func sell_dino(family, dino_id):
	var entry = _find_dino(family, dino_id)
	if entry.empty():
		return _fail("판매할 공룡을 찾을 수 없습니다.")

	var pen = herbivore_pen
	if family == "carnivore":
		pen = carnivore_pen

	var dino = pen[entry["index"]]
	var reward = get_dino_sell_reward(dino)
	vegetables += reward["vegetables"]
	meat += reward["meat"]
	pen.remove(entry["index"])

	if family == "herbivore":
		herbivore_pen = pen
	else:
		carnivore_pen = pen

	_emit_state_changed("%s을(를) 판매해 채소 %d, 고기 %d를 얻었습니다." % [dino["name"], reward["vegetables"], reward["meat"]])
	return true


func get_dino_sell_reward(dino):
	var species = get_species(dino["species_id"])
	var multiplier = 1.0 + (dino["level"] - 1) * 0.35
	return {
		"vegetables": int(round(species["sell_vegetables"] * multiplier)),
		"meat": int(round(species["sell_meat"] * multiplier))
	}


func get_total_battle_power():
	var power = 0
	for dino in herbivore_pen:
		power += dino["attack"] + dino["defense"]
	for dino in carnivore_pen:
		power += dino["attack"] + dino["defense"]
	return power


func get_current_enemy_wave():
	if battle_stage <= enemy_waves.size():
		return enemy_waves[battle_stage - 1]

	var scaled_stage = battle_stage - enemy_waves.size()
	return {
		"name": "악당 공룡 연합 %d단계" % battle_stage,
		"power": 540 + scaled_stage * 110,
		"reward_vegetables": 480 + scaled_stage * 70,
		"reward_meat": 480 + scaled_stage * 70
	}


func challenge_enemy_wave():
	var total_dinos = herbivore_pen.size() + carnivore_pen.size()
	if total_dinos == 0:
		return _fail("전투에 보낼 공룡이 없습니다.")

	var enemy = get_current_enemy_wave()
	var power = get_total_battle_power()
	if power < enemy["power"]:
		return _fail("전투에서 밀렸습니다. 더 강한 공룡을 준비해 보세요.")

	vegetables += enemy["reward_vegetables"]
	meat += enemy["reward_meat"]
	battle_stage += 1
	_emit_state_changed("%s을(를) 물리치고 전리품을 획득했습니다." % enemy["name"])
	return true


func get_species(species_id):
	for species in herbivore_species:
		if species["id"] == species_id:
			return species
	for species in carnivore_species:
		if species["id"] == species_id:
			return species
	return {}


func _find_dino(family, dino_id):
	var pen = herbivore_pen
	if family == "carnivore":
		pen = carnivore_pen

	for index in range(pen.size()):
		if pen[index]["id"] == dino_id:
			return {"index": index}

	return {}


func _upgrade_lab_internal(kind, current_level, cap, unlocked, label):
	if not unlocked:
		return _fail("%s는 아직 지을 수 없습니다." % label)
	if current_level >= cap:
		return _fail("%s는 메인 연구소가 더 올라야 확장할 수 있습니다." % label)

	var cost = get_lab_build_cost(kind)
	if current_level > 0:
		cost = get_lab_upgrade_cost(kind)

	if not _spend_resources(cost):
		return _fail("%s 확장에 필요한 자원이 부족합니다." % label)

	if kind == "herbivore":
		herbivore_lab_level += 1
		_emit_state_changed("%s가 레벨 %d이 되었습니다." % [label, herbivore_lab_level])
	else:
		carnivore_lab_level += 1
		_emit_state_changed("%s가 레벨 %d이 되었습니다." % [label, carnivore_lab_level])

	return true


func _grant_passive_resources():
	var vegetables_gain = get_total_vegetable_gain_per_tick()
	var meat_gain = get_total_meat_gain_per_tick()
	var added = _add_pending_resources(vegetables_gain, meat_gain)
	var message = "생산 완료: 채소 %d, 고기 %d가 수확 대기에 쌓였습니다." % [added["vegetables"], added["meat"]]
	if added["lost_vegetables"] > 0 or added["lost_meat"] > 0:
		message += " 메인 연구소 레벨 기준 저장 한도 때문에 일부는 더 쌓이지 않았습니다."
	_emit_state_changed(message)


func _default_offline_reward():
	return {
		"seconds": 0,
		"ticks": 0,
		"vegetables": 0,
		"meat": 0,
		"lost_vegetables": 0,
		"lost_meat": 0,
		"capped": false,
		"storage_limited": false
	}


func _apply_offline_reward(saved_at):
	last_offline_reward = _default_offline_reward()
	if saved_at <= 0:
		return last_offline_reward

	var now = OS.get_unix_time()
	var elapsed = max(0, now - saved_at)
	var capped = false
	if elapsed > MAX_OFFLINE_REWARD_SECONDS:
		elapsed = MAX_OFFLINE_REWARD_SECONDS
		capped = true

	var total_elapsed = _resource_tick_elapsed + float(elapsed)
	var ticks = int(floor(total_elapsed / RESOURCE_TICK_SECONDS))
	_resource_tick_elapsed = fmod(total_elapsed, RESOURCE_TICK_SECONDS)

	if ticks <= 0:
		last_offline_reward = {
			"seconds": elapsed,
			"ticks": 0,
			"vegetables": 0,
			"meat": 0,
			"lost_vegetables": 0,
			"lost_meat": 0,
			"capped": capped,
			"storage_limited": false
		}
		return last_offline_reward

	var vegetables_gain = get_total_vegetable_gain_per_tick() * ticks
	var meat_gain = get_total_meat_gain_per_tick() * ticks
	var added = _add_pending_resources(vegetables_gain, meat_gain)

	last_offline_reward = {
		"seconds": elapsed,
		"ticks": ticks,
		"vegetables": added["vegetables"],
		"meat": added["meat"],
		"lost_vegetables": added["lost_vegetables"],
		"lost_meat": added["lost_meat"],
		"capped": capped,
		"storage_limited": added["lost_vegetables"] > 0 or added["lost_meat"] > 0
	}
	return last_offline_reward


func _build_profile_loaded_message(offline_reward):
	var message = "%s 프로필을 불러왔습니다." % ranch_name
	if offline_reward["ticks"] > 0 and (offline_reward["vegetables"] > 0 or offline_reward["meat"] > 0):
		message += " 오프라인 보상으로 채소 %d, 고기 %d가 수확 대기에 쌓였습니다." % [
			offline_reward["vegetables"],
			offline_reward["meat"]
		]
	elif offline_reward["ticks"] > 0 and offline_reward["storage_limited"]:
		message += " 오프라인 생산분이 있었지만 수확 대기 창고가 가득 차 더 쌓이지 않았습니다."
	elif offline_reward["seconds"] > 0:
		message += " 오프라인 보상은 아직 쌓이지 않았습니다."

	if offline_reward["capped"]:
		message += " 최대 8시간까지만 반영했습니다."
	if offline_reward["storage_limited"] and (offline_reward["vegetables"] > 0 or offline_reward["meat"] > 0):
		message += " 메인 연구소 레벨 기준 저장 한도 때문에 일부는 보관되지 않았습니다."

	return message


func _add_pending_resources(vegetables_gain, meat_gain):
	var vegetables_cap = get_pending_capacity("vegetables")
	var meat_cap = get_pending_capacity("meat")
	var vegetables_space = max(0, vegetables_cap - pending_vegetables)
	var meat_space = max(0, meat_cap - pending_meat)
	var accepted_vegetables = min(max(0, vegetables_gain), vegetables_space)
	var accepted_meat = min(max(0, meat_gain), meat_space)

	pending_vegetables += accepted_vegetables
	pending_meat += accepted_meat

	return {
		"vegetables": accepted_vegetables,
		"meat": accepted_meat,
		"lost_vegetables": max(0, vegetables_gain - accepted_vegetables),
		"lost_meat": max(0, meat_gain - accepted_meat)
	}


func _reset_runtime_state():
	vegetables = 0
	meat = 0
	pending_vegetables = 0
	pending_meat = 0
	main_lab_level = 1
	herbivore_lab_level = 0
	carnivore_lab_level = 0
	farms = [1]
	zoos = [1]
	herbivore_pen = []
	carnivore_pen = []
	battle_stage = 1
	last_event = "메인 연구소가 가동을 시작했습니다."
	_resource_tick_elapsed = 0.0
	_autosave_elapsed = 0.0
	_next_dino_id = 1
	active_profile_slot = -1
	ranch_name = ""
	last_saved_at = 0
	last_offline_reward = _default_offline_reward()


func _ensure_profile_directory():
	var dir = Directory.new()
	dir.make_dir_recursive(PROFILE_DIRECTORY)


func _get_profile_path(slot):
	return "%s/slot_%d.cfg" % [PROFILE_DIRECTORY, slot]


func _profile_exists(slot):
	var file = File.new()
	return file.file_exists(_get_profile_path(slot))


func _serialize_state():
	return {
		"ranch_name": ranch_name,
		"vegetables": vegetables,
		"meat": meat,
		"pending_vegetables": pending_vegetables,
		"pending_meat": pending_meat,
		"main_lab_level": main_lab_level,
		"herbivore_lab_level": herbivore_lab_level,
		"carnivore_lab_level": carnivore_lab_level,
		"farms": farms.duplicate(),
		"zoos": zoos.duplicate(),
		"herbivore_pen": herbivore_pen.duplicate(true),
		"carnivore_pen": carnivore_pen.duplicate(true),
		"battle_stage": battle_stage,
		"last_event": last_event,
		"resource_tick_elapsed": _resource_tick_elapsed,
		"next_dino_id": _next_dino_id,
		"last_saved_at": last_saved_at
	}


func _apply_state(data):
	ranch_name = str(data.get("ranch_name", ""))
	vegetables = int(data.get("vegetables", 0))
	meat = int(data.get("meat", 0))
	pending_vegetables = int(data.get("pending_vegetables", 0))
	pending_meat = int(data.get("pending_meat", 0))
	main_lab_level = max(1, int(data.get("main_lab_level", 1)))
	herbivore_lab_level = max(0, int(data.get("herbivore_lab_level", 0)))
	carnivore_lab_level = max(0, int(data.get("carnivore_lab_level", 0)))
	farms = data.get("farms", [1])
	zoos = data.get("zoos", [1])
	herbivore_pen = data.get("herbivore_pen", [])
	carnivore_pen = data.get("carnivore_pen", [])
	battle_stage = max(1, int(data.get("battle_stage", 1)))
	last_event = str(data.get("last_event", "목장을 다시 불러왔습니다."))
	_resource_tick_elapsed = float(data.get("resource_tick_elapsed", 0.0))
	_next_dino_id = max(1, int(data.get("next_dino_id", 1)))
	last_saved_at = int(data.get("last_saved_at", 0))

	if typeof(farms) != TYPE_ARRAY or farms.empty():
		farms = [1]
	if typeof(zoos) != TYPE_ARRAY or zoos.empty():
		zoos = [1]
	if typeof(herbivore_pen) != TYPE_ARRAY:
		herbivore_pen = []
	if typeof(carnivore_pen) != TYPE_ARRAY:
		carnivore_pen = []


func _write_active_profile():
	if not has_active_profile():
		return false

	var config = ConfigFile.new()
	var timestamp = OS.get_unix_time()
	last_saved_at = timestamp
	config.set_value("meta", "slot", active_profile_slot)
	config.set_value("meta", "ranch_name", ranch_name)
	config.set_value("meta", "main_lab_level", main_lab_level)
	config.set_value("meta", "updated_at", timestamp)
	config.set_value("data", "state", to_json(_serialize_state()))
	return config.save(_get_profile_path(active_profile_slot)) == OK


func _load_profile_summaries():
	profile_summaries = []
	for slot in range(1, PROFILE_SLOT_COUNT + 1):
		var summary = {
			"slot": slot,
			"exists": false,
			"ranch_name": "",
			"main_lab_level": 1,
			"updated_at": 0
		}

		if _profile_exists(slot):
			var config = ConfigFile.new()
			if config.load(_get_profile_path(slot)) == OK:
				summary["exists"] = true
				summary["ranch_name"] = str(config.get_value("meta", "ranch_name", "목장 %d" % slot))
				summary["main_lab_level"] = int(config.get_value("meta", "main_lab_level", 1))
				summary["updated_at"] = int(config.get_value("meta", "updated_at", 0))

		profile_summaries.append(summary)


func has_resources(cost):
	return vegetables >= cost["vegetables"] and meat >= cost["meat"]


func _spend_resources(cost):
	if vegetables < cost["vegetables"] or meat < cost["meat"]:
		return false

	vegetables -= cost["vegetables"]
	meat -= cost["meat"]
	return true


func _fail(message):
	last_event = message
	emit_signal("state_changed")
	return false


func _emit_state_changed(message):
	last_event = message
	if has_active_profile():
		_write_active_profile()
	_load_profile_summaries()
	emit_signal("state_changed")
