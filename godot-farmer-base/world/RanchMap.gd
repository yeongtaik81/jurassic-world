extends Control

signal section_selected(section_id)

onready var game_state = get_node("/root/GameState")

const UI_FONT_PATH = "res://fonts/AppleGothic.ttf"
const ORIGINAL_DINO_ASSET_PATH = "res://assets/original/dinos/"
const MAP_ART_PATH = "res://assets/original/maps/ranch_island_map.svg.png"
const DESIGN_SIZE = Vector2(1240, 1240)
const TOP_PANEL_HEIGHT = 126.0
const INSPECTOR_WIDTH = 292.0
const OUTER_MARGIN = 12.0
const MIN_ZOOM = 0.92
const MAX_ZOOM = 1.55
const DRAG_START_THRESHOLD = 8.0

var title_font
var body_font
var small_font

var shell
var stage
var zone_layer
var decoration_layer
var hint_label
var zoom_controls

var zone_nodes = {}
var current_section = "main_lab"
var animated_items = []
var animation_time = 0.0

var fit_scale_factor = 1.0
var map_scale_factor = 1.0
var zoom_level = 1.18
var base_stage_position = Vector2.ZERO
var map_offset = Vector2.ZERO
var drag_active = false
var drag_start_mouse = Vector2.ZERO
var drag_start_offset = Vector2.ZERO
var drag_button_index = -1
var drag_click_block = false
var _skip_next_focus = true


func _ready():
	mouse_filter = Control.MOUSE_FILTER_IGNORE
	title_font = _create_font(15)
	body_font = _create_font(12)
	small_font = _create_font(11)
	_build_scene()
	if game_state and not game_state.is_connected("state_changed", self, "_refresh_zone_content"):
		game_state.connect("state_changed", self, "_refresh_zone_content")
	set_process(true)
	set_process_input(true)
	call_deferred("_relayout")
	call_deferred("_refresh_zone_content")


func _notification(what):
	if what == NOTIFICATION_RESIZED and shell and stage:
		call_deferred("_relayout")


func _input(event):
	if not shell or not visible:
		return

	var shell_rect = Rect2(shell.rect_global_position, shell.rect_size)
	var pointer_position = get_viewport().get_mouse_position()
	var pointer_inside = shell_rect.has_point(pointer_position)

	if event is InputEventMouseButton:
		if event.button_index == BUTTON_LEFT or event.button_index == BUTTON_RIGHT or event.button_index == BUTTON_MIDDLE:
			if event.pressed and pointer_inside:
				drag_active = true
				drag_start_mouse = pointer_position
				drag_start_offset = map_offset
				drag_button_index = event.button_index
				drag_click_block = false
			elif not event.pressed and drag_active and event.button_index == drag_button_index:
				var keep_block_for_release = drag_click_block and drag_button_index == BUTTON_LEFT
				drag_active = false
				drag_button_index = -1
				if keep_block_for_release:
					call_deferred("_clear_drag_click_block")
				else:
					drag_click_block = false
		elif pointer_inside and event.pressed and event.button_index == BUTTON_WHEEL_UP:
			_zoom_map(zoom_level + 0.08, pointer_position)
		elif pointer_inside and event.pressed and event.button_index == BUTTON_WHEEL_DOWN:
			_zoom_map(zoom_level - 0.08, pointer_position)
	elif event is InputEventMouseMotion and drag_active:
		var delta = pointer_position - drag_start_mouse
		if drag_button_index == BUTTON_LEFT and not drag_click_block and delta.length() < DRAG_START_THRESHOLD:
			return
		drag_click_block = true
		map_offset = _clamp_map_offset(drag_start_offset + delta)
		stage.rect_position = base_stage_position + map_offset


func _process(delta):
	animation_time += delta
	if animated_items.empty():
		return

	var alive_items = []
	for item in animated_items:
		if not item.has("node") or not is_instance_valid(item["node"]):
			continue

		var phase = animation_time * item.get("speed", 1.0) + item.get("phase", 0.0)
		var node = item["node"]
		if item["kind"] == "dino":
			node.rect_position = item["base_position"] + Vector2(sin(phase) * item.get("sway_x", 0.0), cos(phase * 1.9) * item.get("bob_y", 0.0))
			node.rect_scale = item["base_scale"] * (1.0 + sin(phase * 2.1) * item.get("scale_amount", 0.0))
			if item.has("shadow") and is_instance_valid(item["shadow"]):
				item["shadow"].rect_position = item["base_shadow_position"] + Vector2(sin(phase) * item.get("sway_x", 0.0) * 0.45, 0)
			if item.has("tag") and is_instance_valid(item["tag"]):
				item["tag"].rect_position = item["base_tag_position"] + Vector2(sin(phase) * item.get("sway_x", 0.0), cos(phase * 1.9) * item.get("bob_y", 0.0))
		elif item["kind"] == "water":
			node.rect_scale = item["base_scale"] * (1.0 + sin(phase) * item.get("scale_amount", 0.0))
			node.rect_position = item["base_position"] + Vector2(0, cos(phase * 1.2) * item.get("bob_y", 0.0))
		alive_items.append(item)

	animated_items = alive_items


func set_selected_section(section_id):
	current_section = section_id
	for key in zone_nodes.keys():
		_apply_zone_selection(key)
	if _skip_next_focus:
		_skip_next_focus = false
	else:
		_focus_on_section(section_id)


func _build_scene():
	shell = Panel.new()
	shell.name = "MapShell"
	shell.anchor_right = 1.0
	shell.anchor_bottom = 1.0
	shell.margin_left = OUTER_MARGIN
	shell.margin_top = TOP_PANEL_HEIGHT + OUTER_MARGIN
	shell.margin_right = -(INSPECTOR_WIDTH + OUTER_MARGIN)
	shell.margin_bottom = -OUTER_MARGIN
	shell.mouse_filter = Control.MOUSE_FILTER_IGNORE
	shell.add_stylebox_override("panel", _make_shell_style())
	add_child(shell)

	stage = Control.new()
	stage.name = "Stage"
	stage.rect_min_size = DESIGN_SIZE
	stage.mouse_filter = Control.MOUSE_FILTER_IGNORE
	shell.add_child(stage)

	zone_layer = Control.new()
	zone_layer.name = "ZoneLayer"
	zone_layer.rect_min_size = DESIGN_SIZE
	zone_layer.mouse_filter = Control.MOUSE_FILTER_IGNORE

	decoration_layer = Control.new()
	decoration_layer.name = "DecorationLayer"
	decoration_layer.rect_min_size = DESIGN_SIZE
	decoration_layer.mouse_filter = Control.MOUSE_FILTER_IGNORE

	_build_background_art()
	stage.add_child(zone_layer)
	stage.add_child(decoration_layer)
	_build_map_sections()
	_build_live_decorations()
	_build_map_hint()


func _build_background_art():
	var fallback = ColorRect.new()
	fallback.rect_size = DESIGN_SIZE
	fallback.color = Color(0.71, 0.90, 1.0, 1.0)
	fallback.mouse_filter = Control.MOUSE_FILTER_IGNORE
	stage.add_child(fallback)

	var background = TextureRect.new()
	background.name = "BackgroundArt"
	background.texture = load(MAP_ART_PATH)
	background.rect_size = DESIGN_SIZE
	background.mouse_filter = Control.MOUSE_FILTER_IGNORE
	background.stretch_mode = TextureRect.STRETCH_SCALE
	stage.add_child(background)


func _build_map_sections():
	_create_zone("main_lab", Rect2(428, 96, 386, 254), "메인 연구소", Color(0.68, 0.54, 0.18, 1.0))
	_create_zone("herbivore_lab", Rect2(152, 162, 258, 194), "초식 연구소", Color(0.40, 0.66, 0.28, 1.0))
	_create_zone("carnivore_lab", Rect2(832, 162, 258, 194), "육식 연구소", Color(0.66, 0.34, 0.23, 1.0))
	_create_zone("battle_gate", Rect2(922, 64, 198, 176), "전투 게이트", Color(0.62, 0.28, 0.18, 1.0))
	_create_zone("herbivore_pen", Rect2(126, 376, 380, 302), "초식 우리", Color(0.28, 0.60, 0.24, 1.0), true)
	_create_zone("carnivore_pen", Rect2(734, 376, 380, 302), "육식 우리", Color(0.58, 0.30, 0.20, 1.0), true)
	_create_zone("farm_district", Rect2(124, 778, 392, 252), "채소 평원", Color(0.24, 0.54, 0.16, 1.0))
	_create_zone("zoo_district", Rect2(726, 778, 392, 252), "고기 동물원", Color(0.52, 0.30, 0.16, 1.0))


func _build_live_decorations():
	_create_ambient_dino(Vector2(236, 554), "herbivore_hatchling.svg", "전시")
	_create_ambient_dino(Vector2(924, 552), "carnivore_hatchling.svg", "경비", Color(1.0, 0.96, 0.96, 1.0))

	var fountain_water = Panel.new()
	fountain_water.rect_position = Vector2(598, 674)
	fountain_water.rect_size = Vector2(44, 26)
	fountain_water.mouse_filter = Control.MOUSE_FILTER_IGNORE
	fountain_water.add_stylebox_override("panel", _make_round_style(Color(0.64, 0.89, 0.98, 0.96), Color(0.20, 0.58, 0.76, 1.0), 16, 0.04))
	decoration_layer.add_child(fountain_water)
	_register_animation({
		"kind": "water",
		"node": fountain_water,
		"base_position": fountain_water.rect_position,
		"base_scale": Vector2(1, 1),
		"speed": 2.0,
		"phase": 0.3,
		"scale_amount": 0.06,
		"bob_y": 1.5
	})


func _build_map_hint():
	hint_label = Label.new()
	hint_label.text = "왼쪽 드래그로 이동 · 휠로 확대"
	hint_label.rect_position = Vector2(18, 18)
	hint_label.rect_min_size = Vector2(260, 24)
	hint_label.mouse_filter = Control.MOUSE_FILTER_IGNORE
	hint_label.add_font_override("font", small_font)
	hint_label.add_color_override("font_color", Color(0.18, 0.24, 0.18, 0.92))
	hint_label.add_color_override("font_shadow_color", Color(1, 1, 1, 0.75))
	hint_label.add_constant_override("shadow_offset_x", 1)
	hint_label.add_constant_override("shadow_offset_y", 1)
	shell.add_child(hint_label)

	zoom_controls = HBoxContainer.new()
	zoom_controls.rect_position = Vector2(shell.rect_size.x - 188, 12)
	zoom_controls.mouse_filter = Control.MOUSE_FILTER_STOP
	zoom_controls.add_constant_override("separation", 6)
	shell.add_child(zoom_controls)

	var reset_button = _make_map_control_button("전체")
	reset_button.rect_min_size = Vector2(68, 28)
	reset_button.connect("pressed", self, "_on_reset_view_pressed")
	zoom_controls.add_child(reset_button)

	var zoom_out_button = _make_map_control_button("-")
	zoom_out_button.rect_min_size = Vector2(32, 28)
	zoom_out_button.connect("pressed", self, "_on_zoom_out_pressed")
	zoom_controls.add_child(zoom_out_button)

	var zoom_in_button = _make_map_control_button("+")
	zoom_in_button.rect_min_size = Vector2(32, 28)
	zoom_in_button.connect("pressed", self, "_on_zoom_in_pressed")
	zoom_controls.add_child(zoom_in_button)


func _create_zone(section_id, rect, title, accent, with_markers = false):
	var root = Control.new()
	root.rect_position = rect.position
	root.rect_size = rect.size
	root.mouse_filter = Control.MOUSE_FILTER_IGNORE
	zone_layer.add_child(root)

	var highlight = Panel.new()
	highlight.anchor_right = 1.0
	highlight.anchor_bottom = 1.0
	highlight.visible = false
	highlight.mouse_filter = Control.MOUSE_FILTER_IGNORE
	root.add_child(highlight)

	var label_card = PanelContainer.new()
	label_card.rect_position = Vector2(14, 10)
	label_card.rect_size = Vector2(min(rect.size.x - 28, 132), 24)
	label_card.mouse_filter = Control.MOUSE_FILTER_IGNORE
	label_card.add_stylebox_override("panel", _make_badge_style(accent, false))
	root.add_child(label_card)

	var label = Label.new()
	label.text = title
	label.align = Label.ALIGN_CENTER
	label.valign = 1
	label.mouse_filter = Control.MOUSE_FILTER_IGNORE
	label.add_font_override("font", small_font)
	label.add_color_override("font_color", Color(1, 1, 1, 1.0))
	label_card.add_child(label)

	var chip = PanelContainer.new()
	chip.rect_position = Vector2(rect.size.x - 102, 10)
	chip.rect_size = Vector2(88, 24)
	chip.visible = false
	chip.mouse_filter = Control.MOUSE_FILTER_IGNORE
	chip.add_stylebox_override("panel", _make_chip_style(accent))
	root.add_child(chip)

	var chip_label = Label.new()
	chip_label.align = Label.ALIGN_CENTER
	chip_label.valign = 1
	chip_label.mouse_filter = Control.MOUSE_FILTER_IGNORE
	chip_label.add_font_override("font", small_font)
	chip_label.add_color_override("font_color", Color(1, 1, 1, 1.0))
	chip.add_child(chip_label)

	var info_card = PanelContainer.new()
	info_card.rect_position = Vector2((rect.size.x - 162) * 0.5, rect.size.y - 36)
	info_card.rect_size = Vector2(162, 24)
	info_card.visible = false
	info_card.mouse_filter = Control.MOUSE_FILTER_IGNORE
	info_card.add_stylebox_override("panel", _make_info_style(false))
	root.add_child(info_card)

	var stat = Label.new()
	stat.align = Label.ALIGN_CENTER
	stat.valign = 1
	stat.mouse_filter = Control.MOUSE_FILTER_IGNORE
	stat.add_font_override("font", small_font)
	stat.add_color_override("font_color", Color(0.18, 0.14, 0.10, 0.95))
	info_card.add_child(stat)

	var marker_layer = null
	if with_markers:
		marker_layer = Control.new()
		marker_layer.rect_size = rect.size
		marker_layer.mouse_filter = Control.MOUSE_FILTER_IGNORE
		root.add_child(marker_layer)

	var button = Button.new()
	button.anchor_right = 1.0
	button.anchor_bottom = 1.0
	button.flat = true
	button.focus_mode = Control.FOCUS_NONE
	button.mouse_filter = Control.MOUSE_FILTER_STOP
	button.connect("pressed", self, "_on_zone_pressed", [section_id])
	var transparent = StyleBoxFlat.new()
	transparent.bg_color = Color(0, 0, 0, 0)
	button.add_stylebox_override("normal", transparent)
	button.add_stylebox_override("hover", transparent)
	button.add_stylebox_override("pressed", transparent)
	button.add_stylebox_override("focus", transparent)
	root.add_child(button)

	zone_nodes[section_id] = {
		"root": root,
		"highlight": highlight,
		"label_card": label_card,
		"label": label,
		"info_card": info_card,
		"stat": stat,
		"chip": chip,
		"chip_label": chip_label,
		"button": button,
		"accent": accent,
		"marker_layer": marker_layer
	}
	_apply_zone_selection(section_id)


func _refresh_zone_content():
	if not game_state:
		return

	_set_zone_text("main_lab", "메인 Lv.%d" % game_state.main_lab_level, _get_next_unlock_text(), "")
	_set_zone_text(
		"herbivore_lab",
		"연구 Lv.%d / %d" % [game_state.herbivore_lab_level, game_state.get_herbivore_lab_cap()],
		"해금 %d종" % game_state.get_unlocked_species("herbivore").size() if game_state.main_lab_level >= 5 else "메인 Lv.5 필요",
		"잠김" if game_state.main_lab_level < 5 else ""
	)
	_set_zone_text(
		"carnivore_lab",
		"연구 Lv.%d / %d" % [game_state.carnivore_lab_level, game_state.get_carnivore_lab_cap()],
		"해금 %d종" % game_state.get_unlocked_species("carnivore").size() if game_state.main_lab_level >= 10 else "메인 Lv.10 필요",
		"잠김" if game_state.main_lab_level < 10 else ""
	)
	_set_zone_text(
		"farm_district",
		"농장 %d개" % game_state.farms.size(),
		"%s당 채소 +%d" % [_get_tick_label(), game_state.get_total_vegetable_gain_per_tick()],
		"수확 %d" % game_state.pending_vegetables if game_state.pending_vegetables > 0 else ""
	)
	_set_zone_text(
		"zoo_district",
		"동물원 %d개" % game_state.zoos.size(),
		"%s당 고기 +%d" % [_get_tick_label(), game_state.get_total_meat_gain_per_tick()],
		"수확 %d" % game_state.pending_meat if game_state.pending_meat > 0 else ""
	)
	_set_zone_text("herbivore_pen", "공룡 %d마리" % game_state.herbivore_pen.size(), "전투력 %d" % _get_pen_power(game_state.herbivore_pen), "")
	_set_zone_text("carnivore_pen", "공룡 %d마리" % game_state.carnivore_pen.size(), "전투력 %d" % _get_pen_power(game_state.carnivore_pen), "")
	var enemy = game_state.get_current_enemy_wave()
	_set_zone_text("battle_gate", "스테이지 %d" % game_state.battle_stage, enemy["name"], "요구 %d" % enemy["power"])

	_refresh_pen_markers("herbivore_pen", game_state.herbivore_pen, "herbivore_hatchling.svg", Color(0.40, 0.66, 0.28, 1.0))
	_refresh_pen_markers("carnivore_pen", game_state.carnivore_pen, "carnivore_hatchling.svg", Color(0.66, 0.34, 0.23, 1.0))


func _set_zone_text(section_id, stat_text, detail_text, chip_text):
	if not zone_nodes.has(section_id):
		return
	var zone = zone_nodes[section_id]
	zone["stat"].text = "%s  |  %s" % [stat_text, detail_text]
	zone["chip_label"].text = chip_text
	var selected = section_id == current_section
	zone["info_card"].visible = selected
	zone["chip"].visible = chip_text != ""


func _refresh_pen_markers(section_id, pen, filename, accent):
	if not zone_nodes.has(section_id):
		return
	var zone = zone_nodes[section_id]
	var marker_layer = zone["marker_layer"]
	if marker_layer == null:
		return

	_clear_owner_animations(section_id)
	for child in marker_layer.get_children():
		marker_layer.remove_child(child)
		child.queue_free()

	var positions = [
		Vector2(42, 88),
		Vector2(138, 120),
		Vector2(236, 90),
		Vector2(92, 178),
		Vector2(220, 186)
	]
	for index in range(min(pen.size(), positions.size())):
		var shadow = Panel.new()
		shadow.rect_position = positions[index] + Vector2(10, 40)
		shadow.rect_size = Vector2(54, 14)
		shadow.mouse_filter = Control.MOUSE_FILTER_IGNORE
		shadow.add_stylebox_override("panel", _make_round_style(Color(0, 0, 0, 0.10), Color(0, 0, 0, 0), 12, 0.0))
		marker_layer.add_child(shadow)

		var sprite = TextureRect.new()
		sprite.texture = load(ORIGINAL_DINO_ASSET_PATH + filename)
		sprite.rect_position = positions[index]
		sprite.rect_size = Vector2(128, 96)
		sprite.rect_scale = Vector2(0.44, 0.44)
		sprite.stretch_mode = TextureRect.STRETCH_KEEP
		sprite.mouse_filter = Control.MOUSE_FILTER_IGNORE
		marker_layer.add_child(sprite)

		var tag = PanelContainer.new()
		tag.rect_position = positions[index] + Vector2(0, 48)
		tag.rect_size = Vector2(78, 18)
		tag.mouse_filter = Control.MOUSE_FILTER_IGNORE
		tag.add_stylebox_override("panel", _make_marker_style(accent))
		marker_layer.add_child(tag)

		var label = Label.new()
		label.text = "%s Lv.%d" % [_shorten_dino_name(pen[index]["name"]), pen[index]["level"]]
		label.align = Label.ALIGN_CENTER
		label.valign = 1
		label.mouse_filter = Control.MOUSE_FILTER_IGNORE
		label.add_font_override("font", small_font)
		label.add_color_override("font_color", Color(1, 1, 1, 1.0))
		tag.add_child(label)

		_register_animation({
			"owner": section_id,
			"kind": "dino",
			"node": sprite,
			"shadow": shadow,
			"tag": tag,
			"base_position": positions[index],
			"base_shadow_position": shadow.rect_position,
			"base_tag_position": tag.rect_position,
			"base_scale": sprite.rect_scale,
			"speed": 1.4 + float(index) * 0.18,
			"phase": float(index) * 0.64,
			"sway_x": 4.0 + float(index),
			"bob_y": 2.4 + float(index % 2),
			"scale_amount": 0.03
		})


func _shorten_dino_name(name):
	if name.length() <= 5:
		return name
	return "%s.." % name.substr(0, 4)


func _register_animation(item):
	animated_items.append(item)


func _clear_owner_animations(owner_id):
	var remaining = []
	for item in animated_items:
		if item.get("owner", "") != owner_id:
			remaining.append(item)
	animated_items = remaining


func _create_ambient_dino(position, filename, tag_text, modulate = Color(1, 1, 1, 1.0)):
	var shadow = Panel.new()
	shadow.rect_position = position + Vector2(12, 38)
	shadow.rect_size = Vector2(54, 14)
	shadow.mouse_filter = Control.MOUSE_FILTER_IGNORE
	shadow.add_stylebox_override("panel", _make_round_style(Color(0, 0, 0, 0.10), Color(0, 0, 0, 0), 12, 0.0))
	decoration_layer.add_child(shadow)

	var sprite = TextureRect.new()
	sprite.texture = load(ORIGINAL_DINO_ASSET_PATH + filename)
	sprite.rect_position = position
	sprite.rect_size = Vector2(128, 96)
	sprite.rect_scale = Vector2(0.46, 0.46)
	sprite.stretch_mode = TextureRect.STRETCH_KEEP
	sprite.mouse_filter = Control.MOUSE_FILTER_IGNORE
	sprite.modulate = modulate
	decoration_layer.add_child(sprite)

	var tag = PanelContainer.new()
	tag.rect_position = position + Vector2(2, 54)
	tag.rect_size = Vector2(58, 18)
	tag.mouse_filter = Control.MOUSE_FILTER_IGNORE
	tag.add_stylebox_override("panel", _make_marker_style(Color(0.34, 0.59, 0.28, 1.0)))
	decoration_layer.add_child(tag)

	var label = Label.new()
	label.text = tag_text
	label.align = Label.ALIGN_CENTER
	label.valign = 1
	label.mouse_filter = Control.MOUSE_FILTER_IGNORE
	label.add_font_override("font", small_font)
	label.add_color_override("font_color", Color(1, 1, 1, 1.0))
	tag.add_child(label)

	_register_animation({
		"owner": "ambient_%s" % filename,
		"kind": "dino",
		"node": sprite,
		"shadow": shadow,
		"tag": tag,
		"base_position": position,
		"base_shadow_position": shadow.rect_position,
		"base_tag_position": tag.rect_position,
		"base_scale": sprite.rect_scale,
		"speed": 1.25,
		"phase": position.x * 0.01,
		"sway_x": 4.8,
		"bob_y": 2.8,
		"scale_amount": 0.03
	})


func _get_pen_power(pen):
	var total = 0
	for dino in pen:
		total += int(dino["attack"]) + int(dino["defense"])
	return total


func _get_next_unlock_text():
	if game_state.main_lab_level < 5:
		return "초식 연구소 Lv.5 해금"
	if game_state.main_lab_level < 10:
		return "육식 연구소 Lv.10 해금"
	return "다음 연구 상한 준비"


func _get_tick_label():
	return "%d초" % int(game_state.RESOURCE_TICK_SECONDS)


func _on_zone_pressed(section_id):
	if drag_click_block:
		drag_click_block = false
		return
	current_section = section_id
	for key in zone_nodes.keys():
		_apply_zone_selection(key)
	_focus_on_section(section_id)
	emit_signal("section_selected", section_id)


func _clear_drag_click_block():
	drag_click_block = false


func _apply_zone_selection(section_id):
	if not zone_nodes.has(section_id):
		return

	var zone = zone_nodes[section_id]
	var selected = section_id == current_section

	zone["highlight"].add_stylebox_override("panel", _make_highlight_style(zone["accent"], selected))
	zone["highlight"].visible = selected
	zone["label_card"].add_stylebox_override("panel", _make_badge_style(zone["accent"], selected))
	zone["label_card"].modulate = Color(1, 1, 1, 1.0 if selected else 0.90)
	zone["info_card"].add_stylebox_override("panel", _make_info_style(selected))
	zone["info_card"].visible = selected


func _relayout():
	if not shell or not stage:
		return

	var available = shell.rect_size - Vector2(20, 20)
	if available.x <= 0 or available.y <= 0:
		return

	fit_scale_factor = min(available.x / DESIGN_SIZE.x, available.y / DESIGN_SIZE.y)
	fit_scale_factor = clamp(fit_scale_factor, 0.36, 1.0)
	map_scale_factor = fit_scale_factor * zoom_level
	stage.rect_scale = Vector2(map_scale_factor, map_scale_factor)
	base_stage_position = Vector2(
		floor((shell.rect_size.x - DESIGN_SIZE.x * map_scale_factor) * 0.5),
		floor((shell.rect_size.y - DESIGN_SIZE.y * map_scale_factor) * 0.5)
	)
	map_offset = _clamp_map_offset(map_offset)
	stage.rect_position = base_stage_position + map_offset
	if zoom_controls:
		zoom_controls.rect_position = Vector2(shell.rect_size.x - 152, 12)


func _zoom_map(next_zoom, pointer_position):
	var clamped_zoom = clamp(next_zoom, MIN_ZOOM, MAX_ZOOM)
	if abs(clamped_zoom - zoom_level) < 0.001:
		return

	var old_scale = map_scale_factor
	var shell_local_pointer = pointer_position - shell.rect_global_position
	var world_before = (shell_local_pointer - (base_stage_position + map_offset)) / max(old_scale, 0.001)

	zoom_level = clamped_zoom
	_relayout()

	map_offset = _clamp_map_offset(shell_local_pointer - base_stage_position - world_before * map_scale_factor)
	stage.rect_position = base_stage_position + map_offset


func _clamp_map_offset(offset):
	if not shell:
		return offset

	var scaled_size = DESIGN_SIZE * map_scale_factor
	var stage_pos = base_stage_position + offset

	if scaled_size.x <= shell.rect_size.x:
		stage_pos.x = base_stage_position.x
	else:
		stage_pos.x = clamp(stage_pos.x, shell.rect_size.x - scaled_size.x - 6, 6)

	if scaled_size.y <= shell.rect_size.y:
		stage_pos.y = base_stage_position.y
	else:
		stage_pos.y = clamp(stage_pos.y, shell.rect_size.y - scaled_size.y - 6, 6)

	return stage_pos - base_stage_position


func _focus_on_section(section_id):
	if not zone_nodes.has(section_id) or not shell:
		return

	var scaled_size = DESIGN_SIZE * map_scale_factor
	if scaled_size.x <= shell.rect_size.x and scaled_size.y <= shell.rect_size.y:
		map_offset = Vector2.ZERO
		stage.rect_position = base_stage_position
		return

	var zone = zone_nodes[section_id]
	var center = zone["root"].rect_position + zone["root"].rect_size * 0.5
	var desired_stage_position = shell.rect_size * 0.5 - center * map_scale_factor
	map_offset = _clamp_map_offset(desired_stage_position - base_stage_position)
	stage.rect_position = base_stage_position + map_offset


func _on_zoom_in_pressed():
	var pointer = shell.rect_global_position + shell.rect_size * 0.5
	_zoom_map(zoom_level + 0.10, pointer)


func _on_zoom_out_pressed():
	var pointer = shell.rect_global_position + shell.rect_size * 0.5
	_zoom_map(zoom_level - 0.10, pointer)


func _on_reset_view_pressed():
	zoom_level = 1.0
	map_offset = Vector2.ZERO
	_relayout()


func _create_font(size):
	var font_data = DynamicFontData.new()
	font_data.font_path = UI_FONT_PATH
	var font = DynamicFont.new()
	font.font_data = font_data
	font.size = size
	font.use_filter = true
	return font


func _make_shell_style():
	var style = StyleBoxFlat.new()
	style.bg_color = Color(0.98, 0.98, 0.96, 0.12)
	style.border_color = Color(0.25, 0.32, 0.19, 0.36)
	style.border_width_left = 2
	style.border_width_top = 2
	style.border_width_right = 2
	style.border_width_bottom = 2
	style.corner_radius_top_left = 28
	style.corner_radius_top_right = 28
	style.corner_radius_bottom_right = 28
	style.corner_radius_bottom_left = 28
	style.shadow_size = 18
	style.shadow_color = Color(0, 0, 0, 0.12)
	return style


func _make_highlight_style(accent, selected):
	var style = StyleBoxFlat.new()
	style.bg_color = Color(accent.r, accent.g, accent.b, 0.10 if selected else 0.0)
	style.border_color = accent.lightened(0.10)
	style.border_width_left = 4 if selected else 2
	style.border_width_top = 4 if selected else 2
	style.border_width_right = 4 if selected else 2
	style.border_width_bottom = 4 if selected else 2
	style.corner_radius_top_left = 28
	style.corner_radius_top_right = 28
	style.corner_radius_bottom_right = 28
	style.corner_radius_bottom_left = 28
	style.shadow_size = 10
	style.shadow_color = Color(0, 0, 0, 0.10)
	return style


func _make_badge_style(accent, selected):
	var style = StyleBoxFlat.new()
	style.bg_color = accent.lightened(0.10) if selected else accent
	style.border_color = accent.darkened(0.22)
	style.border_width_left = 2
	style.border_width_top = 2
	style.border_width_right = 2
	style.border_width_bottom = 2
	style.corner_radius_top_left = 12
	style.corner_radius_top_right = 12
	style.corner_radius_bottom_right = 12
	style.corner_radius_bottom_left = 12
	style.shadow_size = 4
	style.shadow_color = Color(0, 0, 0, 0.12)
	return style


func _make_info_style(selected):
	var style = StyleBoxFlat.new()
	style.bg_color = Color(1, 1, 1, 0.94 if selected else 0.84)
	style.border_color = Color(0.34, 0.31, 0.22, 0.30 if selected else 0.16)
	style.border_width_left = 1
	style.border_width_top = 1
	style.border_width_right = 1
	style.border_width_bottom = 1
	style.corner_radius_top_left = 12
	style.corner_radius_top_right = 12
	style.corner_radius_bottom_right = 12
	style.corner_radius_bottom_left = 12
	style.shadow_size = 4
	style.shadow_color = Color(0, 0, 0, 0.06)
	return style


func _make_chip_style(accent):
	var style = StyleBoxFlat.new()
	style.bg_color = accent
	style.border_color = accent.darkened(0.20)
	style.border_width_left = 1
	style.border_width_top = 1
	style.border_width_right = 1
	style.border_width_bottom = 1
	style.corner_radius_top_left = 12
	style.corner_radius_top_right = 12
	style.corner_radius_bottom_right = 12
	style.corner_radius_bottom_left = 12
	style.shadow_size = 3
	style.shadow_color = Color(0, 0, 0, 0.08)
	return style


func _make_marker_style(accent):
	var style = StyleBoxFlat.new()
	style.bg_color = accent
	style.border_color = accent.darkened(0.22)
	style.border_width_left = 1
	style.border_width_top = 1
	style.border_width_right = 1
	style.border_width_bottom = 1
	style.corner_radius_top_left = 12
	style.corner_radius_top_right = 12
	style.corner_radius_bottom_right = 12
	style.corner_radius_bottom_left = 12
	style.shadow_size = 3
	style.shadow_color = Color(0, 0, 0, 0.10)
	return style


func _make_round_style(fill, border, radius, shadow_alpha = 0.08):
	var style = StyleBoxFlat.new()
	style.bg_color = fill
	style.border_color = border
	style.border_width_left = 2 if border.a > 0 else 0
	style.border_width_top = 2 if border.a > 0 else 0
	style.border_width_right = 2 if border.a > 0 else 0
	style.border_width_bottom = 2 if border.a > 0 else 0
	style.corner_radius_top_left = radius
	style.corner_radius_top_right = radius
	style.corner_radius_bottom_right = radius
	style.corner_radius_bottom_left = radius
	style.shadow_size = 8
	style.shadow_color = Color(0, 0, 0, shadow_alpha)
	return style


func _make_map_control_button(text):
	var button = Button.new()
	button.text = text
	button.focus_mode = Control.FOCUS_NONE
	button.add_font_override("font", small_font)
	button.add_color_override("font_color", Color(0.15, 0.17, 0.14, 1.0))
	var normal = StyleBoxFlat.new()
	normal.bg_color = Color(1, 1, 1, 0.84)
	normal.border_color = Color(0.28, 0.36, 0.22, 0.55)
	normal.border_width_left = 1
	normal.border_width_top = 1
	normal.border_width_right = 1
	normal.border_width_bottom = 1
	normal.corner_radius_top_left = 12
	normal.corner_radius_top_right = 12
	normal.corner_radius_bottom_right = 12
	normal.corner_radius_bottom_left = 12
	normal.shadow_size = 4
	normal.shadow_color = Color(0, 0, 0, 0.10)
	var hover = normal.duplicate()
	hover.bg_color = Color(1, 1, 1, 0.94)
	var pressed = normal.duplicate()
	pressed.bg_color = Color(0.92, 0.96, 0.86, 1.0)
	button.add_stylebox_override("normal", normal)
	button.add_stylebox_override("hover", hover)
	button.add_stylebox_override("pressed", pressed)
	button.add_stylebox_override("focus", hover)
	return button
