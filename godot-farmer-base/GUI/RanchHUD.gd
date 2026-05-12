extends CanvasLayer

onready var game_state = get_node("/root/GameState")

const UI_FONT_PATH = "res://fonts/AppleGothic.ttf"
const FARM_ASSET_PATH = "res://assets/external/kenney/isometric-miniature-farm/Isometric/"

var ui_font
var ui_title_font
var ui_metric_font
var ui_small_font
var ui_theme

var summary_label
var event_label
var autosave_label
var summary_tiles = {}
var profile_menu_button
var reset_profile_button

var map_canvas
var map_scroll
var map_spots = {}
var selected_section = "main_lab"

var inspector_title_label
var inspector_hint_label
var inspector_content

var profile_overlay
var profile_list_body
var profile_name_input
var profile_close_button
var is_profile_overlay_open = false


func _ready():
	ui_font = _create_ui_font(12)
	ui_title_font = _create_ui_font(14)
	ui_metric_font = _create_ui_font(13)
	ui_small_font = _create_ui_font(11)
	ui_theme = _build_ui_theme()
	_build_layout()
	if game_state and not game_state.is_connected("state_changed", self, "_refresh_all"):
		game_state.connect("state_changed", self, "_refresh_all")
	_refresh_all()


func _process(_delta):
	_refresh_summary()


func _build_layout():
	var root = Control.new()
	root.name = "RootUI"
	root.anchor_right = 1.0
	root.anchor_bottom = 1.0
	root.margin_left = 12.0
	root.margin_top = 12.0
	root.margin_right = -12.0
	root.margin_bottom = -12.0
	root.mouse_filter = Control.MOUSE_FILTER_IGNORE
	root.theme = ui_theme
	add_child(root)

	var summary_panel = _create_panel("공룡 목장 운영실")
	summary_panel["panel"].add_stylebox_override("panel", _make_shell_style(Color(0.97, 0.96, 0.91, 0.97), Color(0.27, 0.30, 0.21, 1.0), 20, 10, 12, 10, 12))
	summary_panel["panel"].anchor_right = 1.0
	summary_panel["panel"].margin_left = 0.0
	summary_panel["panel"].margin_top = 0.0
	summary_panel["panel"].margin_right = 0.0
	summary_panel["panel"].margin_bottom = 118.0
	summary_panel["panel"].mouse_filter = Control.MOUSE_FILTER_STOP
	root.add_child(summary_panel["panel"])
	summary_panel["body"].add_constant_override("separation", 6)

	summary_label = Label.new()
	summary_label.autowrap = true
	summary_label.rect_min_size = Vector2(0, 24)
	_style_label(summary_label)
	summary_panel["body"].add_child(summary_label)

	var tile_row = HBoxContainer.new()
	tile_row.size_flags_horizontal = Control.SIZE_FILL
	tile_row.add_constant_override("separation", 6)
	summary_panel["body"].add_child(tile_row)
	_create_summary_tile(tile_row, "research", "연구 진행", Color(0.72, 0.63, 0.31, 1.0))
	_create_summary_tile(tile_row, "production", "생산 지구", Color(0.36, 0.58, 0.28, 1.0))
	_create_summary_tile(tile_row, "storage", "창고 대기", Color(0.20, 0.52, 0.54, 1.0))
	_create_summary_tile(tile_row, "battle", "전투 준비", Color(0.60, 0.31, 0.22, 1.0))
	var tile_spacer = Control.new()
	tile_spacer.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	tile_row.add_child(tile_spacer)

	event_label = Label.new()
	event_label.autowrap = true
	_style_label(event_label, false, true)
	summary_panel["body"].add_child(event_label)

	var profile_buttons = HBoxContainer.new()
	profile_buttons.add_constant_override("separation", 6)
	summary_panel["body"].add_child(profile_buttons)

	autosave_label = Label.new()
	autosave_label.text = "자동 저장 대기"
	autosave_label.size_flags_horizontal = Control.SIZE_FILL
	_style_label(autosave_label, false, true)
	profile_buttons.add_child(autosave_label)

	var profile_spacer = Control.new()
	profile_spacer.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	profile_buttons.add_child(profile_spacer)

	profile_menu_button = Button.new()
	profile_menu_button.text = "프로필"
	profile_menu_button.connect("pressed", self, "_on_open_profile_menu")
	_style_button(profile_menu_button)
	profile_buttons.add_child(profile_menu_button)

	reset_profile_button = Button.new()
	reset_profile_button.text = "현재 슬롯 초기화"
	reset_profile_button.connect("pressed", self, "_on_reset_active_profile")
	_style_button(reset_profile_button)
	profile_buttons.add_child(reset_profile_button)

	var inspector_panel = _create_panel("관리 패널", true)
	inspector_panel["panel"].add_stylebox_override("panel", _make_shell_style(Color(0.97, 0.95, 0.90, 0.97), Color(0.36, 0.28, 0.14, 1.0), 22, 12))
	inspector_panel["panel"].anchor_left = 1.0
	inspector_panel["panel"].anchor_top = 0.0
	inspector_panel["panel"].anchor_right = 1.0
	inspector_panel["panel"].anchor_bottom = 1.0
	inspector_panel["panel"].margin_left = -292.0
	inspector_panel["panel"].margin_top = 126.0
	inspector_panel["panel"].margin_right = 0.0
	inspector_panel["panel"].margin_bottom = 0.0
	inspector_panel["panel"].mouse_filter = Control.MOUSE_FILTER_STOP
	root.add_child(inspector_panel["panel"])

	inspector_title_label = Label.new()
	inspector_title_label.rect_min_size = Vector2(0, 32)
	_style_label(inspector_title_label, true)
	inspector_panel["body"].add_child(inspector_title_label)

	inspector_hint_label = Label.new()
	inspector_hint_label.autowrap = true
	_style_label(inspector_hint_label, false, true)
	inspector_panel["body"].add_child(inspector_hint_label)

	var inspector_divider = HSeparator.new()
	inspector_panel["body"].add_child(inspector_divider)

	inspector_content = VBoxContainer.new()
	inspector_content.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	inspector_content.size_flags_vertical = Control.SIZE_EXPAND_FILL
	inspector_content.add_constant_override("separation", 10)
	inspector_panel["body"].add_child(inspector_content)

	_build_profile_overlay(root)


func _create_panel(title_text, use_scroll = false, min_height = 0):
	var panel = PanelContainer.new()
	panel.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	panel.size_flags_vertical = Control.SIZE_EXPAND_FILL if use_scroll else 0
	if min_height > 0:
		panel.rect_min_size = Vector2(0, min_height)

	var wrapper = VBoxContainer.new()
	wrapper.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	wrapper.size_flags_vertical = Control.SIZE_EXPAND_FILL
	wrapper.add_constant_override("separation", 6)
	panel.add_child(wrapper)

	var title = Label.new()
	title.text = title_text
	title.rect_min_size = Vector2(0, 20)
	_style_label(title, true)
	wrapper.add_child(title)

	var divider = HSeparator.new()
	wrapper.add_child(divider)

	var body = VBoxContainer.new()
	body.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	body.size_flags_vertical = Control.SIZE_EXPAND_FILL
	body.add_constant_override("separation", 6)

	if use_scroll:
		var scroll = ScrollContainer.new()
		scroll.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		scroll.size_flags_vertical = Control.SIZE_EXPAND_FILL
		wrapper.add_child(scroll)
		scroll.add_child(body)
	else:
		wrapper.add_child(body)

	return {"panel": panel, "body": body}


func _create_ui_font(size):
	var font_data = DynamicFontData.new()
	font_data.font_path = UI_FONT_PATH
	var font = DynamicFont.new()
	font.font_data = font_data
	font.size = size
	font.use_filter = true
	return font


func _build_ui_theme():
	var theme = Theme.new()

	var panel_style = StyleBoxFlat.new()
	panel_style.bg_color = Color(0.96, 0.95, 0.90, 0.97)
	panel_style.border_width_left = 2
	panel_style.border_width_top = 2
	panel_style.border_width_right = 2
	panel_style.border_width_bottom = 2
	panel_style.border_color = Color(0.28, 0.26, 0.18, 0.95)
	panel_style.content_margin_left = 14
	panel_style.content_margin_top = 10
	panel_style.content_margin_right = 14
	panel_style.content_margin_bottom = 12
	panel_style.corner_radius_top_left = 16
	panel_style.corner_radius_top_right = 16
	panel_style.corner_radius_bottom_right = 16
	panel_style.corner_radius_bottom_left = 16
	panel_style.shadow_size = 8
	panel_style.shadow_color = Color(0, 0, 0, 0.12)

	var overlay_panel_style = StyleBoxFlat.new()
	overlay_panel_style.bg_color = Color(0.98, 0.96, 0.92, 0.98)
	overlay_panel_style.border_width_left = 2
	overlay_panel_style.border_width_top = 2
	overlay_panel_style.border_width_right = 2
	overlay_panel_style.border_width_bottom = 2
	overlay_panel_style.border_color = Color(0.30, 0.23, 0.12, 1.0)
	overlay_panel_style.content_margin_left = 18
	overlay_panel_style.content_margin_top = 16
	overlay_panel_style.content_margin_right = 18
	overlay_panel_style.content_margin_bottom = 16
	overlay_panel_style.corner_radius_top_left = 12
	overlay_panel_style.corner_radius_top_right = 12
	overlay_panel_style.corner_radius_bottom_right = 12
	overlay_panel_style.corner_radius_bottom_left = 12
	overlay_panel_style.shadow_size = 16
	overlay_panel_style.shadow_color = Color(0, 0, 0, 0.18)

	var button_style = StyleBoxFlat.new()
	button_style.bg_color = Color(0.33, 0.55, 0.31, 1.0)
	button_style.border_width_left = 2
	button_style.border_width_top = 2
	button_style.border_width_right = 2
	button_style.border_width_bottom = 2
	button_style.border_color = Color(0.17, 0.28, 0.14, 1.0)
	button_style.content_margin_left = 12
	button_style.content_margin_top = 6
	button_style.content_margin_right = 12
	button_style.content_margin_bottom = 7
	button_style.corner_radius_top_left = 12
	button_style.corner_radius_top_right = 12
	button_style.corner_radius_bottom_right = 12
	button_style.corner_radius_bottom_left = 12
	button_style.shadow_size = 4
	button_style.shadow_color = Color(0, 0, 0, 0.10)

	var button_hover_style = button_style.duplicate()
	button_hover_style.bg_color = Color(0.39, 0.62, 0.35, 1.0)

	var button_pressed_style = button_style.duplicate()
	button_pressed_style.bg_color = Color(0.24, 0.43, 0.22, 1.0)

	var button_disabled_style = button_style.duplicate()
	button_disabled_style.bg_color = Color(0.52, 0.52, 0.52, 0.65)
	button_disabled_style.border_color = Color(0.36, 0.36, 0.36, 0.7)

	var line_edit_style = StyleBoxFlat.new()
	line_edit_style.bg_color = Color(1, 1, 1, 0.95)
	line_edit_style.border_width_left = 2
	line_edit_style.border_width_top = 2
	line_edit_style.border_width_right = 2
	line_edit_style.border_width_bottom = 2
	line_edit_style.border_color = Color(0.47, 0.60, 0.31, 1.0)
	line_edit_style.content_margin_left = 10
	line_edit_style.content_margin_top = 8
	line_edit_style.content_margin_right = 10
	line_edit_style.content_margin_bottom = 8
	line_edit_style.corner_radius_top_left = 12
	line_edit_style.corner_radius_top_right = 12
	line_edit_style.corner_radius_bottom_right = 12
	line_edit_style.corner_radius_bottom_left = 12

	var scroll_style = StyleBoxFlat.new()
	scroll_style.bg_color = Color(1, 1, 1, 0.10)
	scroll_style.corner_radius_top_left = 12
	scroll_style.corner_radius_top_right = 12
	scroll_style.corner_radius_bottom_right = 12
	scroll_style.corner_radius_bottom_left = 12

	theme.set_stylebox("panel", "PanelContainer", panel_style)
	theme.set_stylebox("panel", "Panel", overlay_panel_style)
	theme.set_stylebox("normal", "Button", button_style)
	theme.set_stylebox("hover", "Button", button_hover_style)
	theme.set_stylebox("pressed", "Button", button_pressed_style)
	theme.set_stylebox("disabled", "Button", button_disabled_style)
	theme.set_stylebox("focus", "Button", button_hover_style)
	theme.set_stylebox("normal", "LineEdit", line_edit_style)
	theme.set_stylebox("focus", "LineEdit", line_edit_style)
	theme.set_stylebox("read_only", "LineEdit", line_edit_style)
	theme.set_stylebox("bg", "ScrollContainer", scroll_style)

	theme.set_constant("hseparation", "HBoxContainer", 10)
	theme.set_constant("separation", "VBoxContainer", 8)
	return theme


func _style_label(label, is_title = false, is_muted = false):
	label.mouse_filter = Control.MOUSE_FILTER_IGNORE
	label.add_font_override("font", ui_title_font if is_title else ui_font)
	if is_muted:
		label.add_color_override("font_color", Color(0.28, 0.24, 0.18, 0.9))
	else:
		label.add_color_override("font_color", Color(0.15, 0.12, 0.08, 1.0))


func _style_small_label(label, color):
	label.mouse_filter = Control.MOUSE_FILTER_IGNORE
	label.add_font_override("font", ui_small_font)
	label.add_color_override("font_color", color)


func _style_button(button):
	button.focus_mode = Control.FOCUS_NONE
	button.rect_min_size = Vector2(0, 32)
	button.add_font_override("font", ui_font)
	button.add_constant_override("hseparation", 6)
	button.add_color_override("font_color", Color(1, 1, 1, 1.0))
	button.add_color_override("font_color_hover", Color(1, 1, 1, 1.0))
	button.add_color_override("font_color_pressed", Color(1, 1, 1, 1.0))
	button.add_color_override("font_color_disabled", Color(0.92, 0.92, 0.92, 0.75))


func _style_line_edit(line_edit):
	line_edit.add_font_override("font", ui_font)
	line_edit.add_color_override("font_color", Color(0.15, 0.12, 0.08, 1.0))
	line_edit.add_color_override("caret_color", Color(0.18, 0.32, 0.18, 1.0))
	line_edit.add_color_override("selection_color", Color(0.65, 0.82, 0.55, 0.8))


func _create_summary_tile(parent, key, title_text, accent):
	var tile = PanelContainer.new()
	tile.size_flags_horizontal = Control.SIZE_FILL
	tile.rect_min_size = Vector2(180, 52)
	tile.add_stylebox_override("panel", _make_summary_tile_style(accent))
	parent.add_child(tile)

	var margin = MarginContainer.new()
	margin.anchor_right = 1.0
	margin.anchor_bottom = 1.0
	margin.add_constant_override("margin_left", 12)
	margin.add_constant_override("margin_top", 8)
	margin.add_constant_override("margin_right", 12)
	margin.add_constant_override("margin_bottom", 8)
	tile.add_child(margin)

	var box = VBoxContainer.new()
	box.anchor_right = 1.0
	box.anchor_bottom = 1.0
	box.add_constant_override("separation", 4)
	margin.add_child(box)

	var title = Label.new()
	title.text = title_text
	_style_small_label(title, Color(0.25, 0.25, 0.21, 0.88))
	box.add_child(title)

	var value = Label.new()
	value.autowrap = true
	value.rect_min_size = Vector2(0, 24)
	value.add_font_override("font", ui_metric_font)
	value.add_color_override("font_color", Color(0.14, 0.13, 0.10, 1.0))
	box.add_child(value)

	summary_tiles[key] = {
		"value": value
	}


func _make_summary_tile_style(accent):
	var style = StyleBoxFlat.new()
	style.bg_color = Color(0.99, 0.98, 0.95, 0.96)
	style.border_color = accent
	style.border_width_left = 2
	style.border_width_top = 4
	style.border_width_right = 2
	style.border_width_bottom = 2
	style.corner_radius_top_left = 14
	style.corner_radius_top_right = 14
	style.corner_radius_bottom_right = 14
	style.corner_radius_bottom_left = 14
	style.shadow_size = 4
	style.shadow_color = Color(0, 0, 0, 0.08)
	return style


func _build_map_canvas():
	_clear_children(map_canvas)
	map_spots.clear()

	var sky = ColorRect.new()
	sky.rect_position = Vector2(0, 0)
	sky.rect_size = Vector2(1040, 760)
	sky.color = Color(0.69, 0.89, 0.99, 1.0)
	map_canvas.add_child(sky)

	var cloud_haze = ColorRect.new()
	cloud_haze.rect_position = Vector2(0, 0)
	cloud_haze.rect_size = Vector2(1040, 180)
	cloud_haze.color = Color(1, 1, 1, 0.16)
	map_canvas.add_child(cloud_haze)

	var horizon = ColorRect.new()
	horizon.rect_position = Vector2(0, 480)
	horizon.rect_size = Vector2(1040, 280)
	horizon.color = Color(0.31, 0.63, 0.82, 1.0)
	map_canvas.add_child(horizon)

	_create_backdrop(Rect2(72, 168, 892, 470), Color(0.17, 0.35, 0.29, 0.26), Color(0.17, 0.35, 0.29, 0.05), 48)
	_create_backdrop(Rect2(96, 52, 848, 132), Color(0.87, 0.77, 0.41, 1.0), Color(0.44, 0.31, 0.12, 1.0), 34)
	_create_backdrop(Rect2(76, 194, 888, 432), Color(0.56, 0.77, 0.43, 1.0), Color(0.23, 0.40, 0.17, 1.0), 46)
	_create_backdrop(Rect2(104, 218, 834, 382), Color(0.72, 0.84, 0.54, 1.0), Color(0.31, 0.50, 0.21, 1.0), 38)
	_create_backdrop(Rect2(112, 236, 310, 240), Color(0.77, 0.90, 0.64, 1.0), Color(0.29, 0.52, 0.18, 1.0), 30)
	_create_backdrop(Rect2(626, 236, 310, 240), Color(0.77, 0.72, 0.64, 1.0), Color(0.41, 0.29, 0.17, 1.0), 30)
	_create_backdrop(Rect2(122, 520, 295, 108), Color(0.76, 0.89, 0.62, 1.0), Color(0.25, 0.43, 0.15, 1.0), 28)
	_create_backdrop(Rect2(623, 520, 295, 108), Color(0.90, 0.78, 0.62, 1.0), Color(0.44, 0.26, 0.13, 1.0), 28)
	_create_backdrop(Rect2(26, 314, 92, 250), Color(0.48, 0.77, 0.92, 0.96), Color(0.16, 0.44, 0.57, 1.0), 28)
	_create_backdrop(Rect2(922, 314, 92, 250), Color(0.48, 0.77, 0.92, 0.96), Color(0.16, 0.44, 0.57, 1.0), 28)

	_create_flower_strip(Rect2(168, 150, 84, 18), Color(0.99, 0.71, 0.78, 1.0), Color(0.96, 0.88, 0.36, 1.0))
	_create_flower_strip(Rect2(782, 150, 84, 18), Color(0.89, 0.71, 0.98, 1.0), Color(0.96, 0.88, 0.36, 1.0))
	_create_flower_strip(Rect2(422, 598, 170, 18), Color(0.96, 0.79, 0.86, 1.0), Color(0.92, 0.94, 0.56, 1.0))
	_create_tree(Vector2(166, 122), 1.0, Color(0.28, 0.58, 0.22, 1.0), Color(0.61, 0.88, 0.34, 1.0))
	_create_tree(Vector2(245, 108), 0.92, Color(0.28, 0.58, 0.22, 1.0), Color(0.66, 0.92, 0.38, 1.0))
	_create_tree(Vector2(804, 114), 1.0, Color(0.27, 0.48, 0.19, 1.0), Color(0.59, 0.84, 0.33, 1.0))
	_create_tree(Vector2(882, 128), 0.88, Color(0.27, 0.48, 0.19, 1.0), Color(0.65, 0.89, 0.38, 1.0))
	_create_tree(Vector2(132, 462), 0.78, Color(0.29, 0.53, 0.19, 1.0), Color(0.62, 0.88, 0.36, 1.0))
	_create_tree(Vector2(906, 460), 0.78, Color(0.36, 0.42, 0.19, 1.0), Color(0.78, 0.85, 0.42, 1.0))
	_create_fence_row(Rect2(132, 456, 266, 10), Color(0.94, 0.96, 0.92, 1.0), Color(0.75, 0.81, 0.70, 1.0))
	_create_fence_row(Rect2(642, 456, 266, 10), Color(0.94, 0.96, 0.92, 1.0), Color(0.75, 0.81, 0.70, 1.0))
	_create_pond(Rect2(54, 568, 94, 42), Color(0.49, 0.82, 0.97, 0.88), Color(0.13, 0.56, 0.74, 1.0))
	_create_pond(Rect2(894, 570, 92, 42), Color(0.49, 0.82, 0.97, 0.88), Color(0.13, 0.56, 0.74, 1.0))

	_create_road(Rect2(504, 178, 30, 118))
	_create_road(Rect2(276, 358, 202, 24))
	_create_road(Rect2(560, 358, 202, 24))
	_create_road(Rect2(248, 560, 230, 24))
	_create_road(Rect2(560, 560, 230, 24))
	_create_road(Rect2(504, 536, 30, 76))
	_decorate_map_with_sprites()

	_create_area_title("연구 고원", Rect2(390, 128, 260, 34), Color(0.46, 0.35, 0.10, 0.90), Color(0.98, 0.97, 0.90, 1.0))
	_create_area_title("초식 보호구역", Rect2(150, 236, 210, 34), Color(0.23, 0.47, 0.18, 0.90), Color(0.95, 0.98, 0.94, 1.0))
	_create_area_title("육식 격리구역", Rect2(674, 236, 210, 34), Color(0.47, 0.23, 0.16, 0.90), Color(0.98, 0.95, 0.93, 1.0))
	_create_area_title("채소 생산지", Rect2(176, 492, 180, 32), Color(0.18, 0.43, 0.12, 0.88), Color(0.95, 0.98, 0.94, 1.0))
	_create_area_title("고기 생산지", Rect2(672, 492, 180, 32), Color(0.45, 0.24, 0.14, 0.88), Color(0.98, 0.95, 0.93, 1.0))

	var caption = PanelContainer.new()
	caption.rect_position = Vector2(394, 18)
	caption.rect_size = Vector2(252, 38)
	caption.add_stylebox_override("panel", _make_chip_style(Color(0.13, 0.29, 0.24, 0.92)))
	map_canvas.add_child(caption)

	var caption_label = Label.new()
	caption_label.text = "섬 시설을 눌러 운영하세요"
	caption_label.align = Label.ALIGN_CENTER
	caption_label.valign = 1
	caption_label.add_font_override("font", ui_small_font)
	caption_label.add_color_override("font_color", Color(0.95, 0.98, 0.95, 1.0))
	caption.add_child(caption_label)

	_create_map_spot(
		"battle_gate",
		"전투 게이트",
		Rect2(790, 52, 170, 96),
		Color(0.88, 0.74, 0.58, 0.95),
		Color(0.45, 0.22, 0.11, 1.0)
	)
	_create_map_spot(
		"herbivore_lab",
		"초식 연구소",
		Rect2(138, 88, 196, 124),
		Color(0.92, 0.85, 0.58, 0.96),
		Color(0.49, 0.39, 0.14, 1.0)
	)
	_create_map_spot(
		"main_lab",
		"메인 연구소",
		Rect2(360, 80, 320, 144),
		Color(0.95, 0.88, 0.58, 0.98),
		Color(0.51, 0.35, 0.08, 1.0)
	)
	_create_map_spot(
		"carnivore_lab",
		"육식 연구소",
		Rect2(706, 88, 196, 124),
		Color(0.93, 0.78, 0.60, 0.96),
		Color(0.49, 0.22, 0.10, 1.0)
	)
	_create_map_spot(
		"herbivore_pen",
		"초식 우리",
		Rect2(122, 276, 284, 168),
		Color(0.84, 0.93, 0.78, 0.96),
		Color(0.21, 0.44, 0.16, 1.0)
	)
	_create_map_spot(
		"carnivore_pen",
		"육식 우리",
		Rect2(634, 276, 284, 168),
		Color(0.91, 0.84, 0.80, 0.96),
		Color(0.47, 0.21, 0.15, 1.0)
	)
	_create_map_spot(
		"farm_district",
		"채소 평원",
		Rect2(136, 528, 274, 96),
		Color(0.72, 0.87, 0.63, 0.98),
		Color(0.20, 0.44, 0.12, 1.0)
	)
	_create_map_spot(
		"zoo_district",
		"고기 동물원",
		Rect2(630, 528, 274, 96),
		Color(0.88, 0.76, 0.62, 0.98),
		Color(0.45, 0.24, 0.14, 1.0)
	)

	_refresh_map_spots()


func _create_backdrop(rect, fill, border, radius):
	var panel = Panel.new()
	panel.rect_position = rect.position
	panel.rect_size = rect.size
	panel.mouse_filter = Control.MOUSE_FILTER_IGNORE
	panel.add_stylebox_override("panel", _make_backdrop_style(fill, border, radius))
	map_canvas.add_child(panel)


func _create_path(rect, color):
	var path = ColorRect.new()
	path.rect_position = rect.position
	path.rect_size = rect.size
	path.color = color
	map_canvas.add_child(path)


func _create_road(rect):
	_create_backdrop(rect, Color(0.60, 0.49, 0.25, 0.92), Color(0.38, 0.29, 0.12, 1.0), 12)
	var center = ColorRect.new()
	center.rect_position = rect.position + Vector2(4, 4)
	center.rect_size = rect.size - Vector2(8, 8)
	center.color = Color(0.76, 0.67, 0.39, 0.92)
	map_canvas.add_child(center)


func _create_texture_sprite(texture_path, position, scale, tint = Color(1, 1, 1, 1)):
	var texture = load(texture_path)
	if texture == null:
		return null

	var sprite = TextureRect.new()
	sprite.texture = texture
	sprite.rect_position = position
	sprite.rect_size = texture.get_size()
	sprite.rect_scale = Vector2(scale, scale)
	sprite.stretch_mode = TextureRect.STRETCH_KEEP
	sprite.mouse_filter = Control.MOUSE_FILTER_IGNORE
	sprite.modulate = tint
	map_canvas.add_child(sprite)
	return sprite


func _decorate_map_with_sprites():
	var warm_tint = Color(1.07, 1.03, 0.98, 1.0)
	var green_tint = Color(0.98, 1.06, 0.98, 1.0)

	_create_texture_sprite(FARM_ASSET_PATH + "roof_N.png", Vector2(364, -36), 0.44, warm_tint)
	_create_texture_sprite(FARM_ASSET_PATH + "woodWallDoorClosed_N.png", Vector2(364, 74), 0.44, warm_tint)
	_create_texture_sprite(FARM_ASSET_PATH + "woodWallWindowGlass_N.png", Vector2(448, 74), 0.44, warm_tint)
	_create_texture_sprite(FARM_ASSET_PATH + "chimneyBase_N.png", Vector2(534, 14), 0.44, warm_tint)
	_create_texture_sprite(FARM_ASSET_PATH + "chimneyTop_N.png", Vector2(534, -50), 0.44, warm_tint)

	_create_texture_sprite(FARM_ASSET_PATH + "roofSingle_N.png", Vector2(158, 26), 0.30, warm_tint)
	_create_texture_sprite(FARM_ASSET_PATH + "woodWallDoorClosed_N.png", Vector2(158, 102), 0.30, green_tint)
	_create_texture_sprite(FARM_ASSET_PATH + "roofSingle_N.png", Vector2(736, 26), 0.30, warm_tint)
	_create_texture_sprite(FARM_ASSET_PATH + "woodWallDoorClosed_N.png", Vector2(736, 102), 0.30, warm_tint)

	for offset in [0, 48, 96]:
		_create_texture_sprite(FARM_ASSET_PATH + "fenceLow_N.png", Vector2(164 + offset, 288), 0.24, Color(1, 1, 1, 0.95))
		_create_texture_sprite(FARM_ASSET_PATH + "fenceLow_N.png", Vector2(676 + offset, 288), 0.24, Color(1, 1, 1, 0.95))
		_create_texture_sprite(FARM_ASSET_PATH + "fenceLow_N.png", Vector2(164 + offset, 432), 0.24, Color(1, 1, 1, 0.95))
		_create_texture_sprite(FARM_ASSET_PATH + "fenceLow_N.png", Vector2(676 + offset, 432), 0.24, Color(1, 1, 1, 0.95))

	_create_texture_sprite(FARM_ASSET_PATH + "fenceLow_E.png", Vector2(120, 320), 0.24, Color(1, 1, 1, 0.95))
	_create_texture_sprite(FARM_ASSET_PATH + "fenceLow_E.png", Vector2(352, 320), 0.24, Color(1, 1, 1, 0.95))
	_create_texture_sprite(FARM_ASSET_PATH + "fenceLow_E.png", Vector2(632, 320), 0.24, Color(1, 1, 1, 0.95))
	_create_texture_sprite(FARM_ASSET_PATH + "fenceLow_E.png", Vector2(864, 320), 0.24, Color(1, 1, 1, 0.95))

	for offset in [0, 34, 68]:
		_create_texture_sprite(FARM_ASSET_PATH + "dirtFarmland_N.png", Vector2(152 + offset, 504), 0.23, warm_tint)
		_create_texture_sprite(FARM_ASSET_PATH + "cornYoung_N.png", Vector2(164 + offset, 484), 0.23, green_tint)
		_create_texture_sprite(FARM_ASSET_PATH + "dirtFarmland_N.png", Vector2(218 + offset, 536), 0.23, warm_tint)
		_create_texture_sprite(FARM_ASSET_PATH + "corn_N.png", Vector2(228 + offset, 512), 0.23, green_tint)

	_create_texture_sprite(FARM_ASSET_PATH + "hayBales_N.png", Vector2(676, 528), 0.24, warm_tint)
	_create_texture_sprite(FARM_ASSET_PATH + "hayBalesStacked_N.png", Vector2(734, 516), 0.24, warm_tint)
	_create_texture_sprite(FARM_ASSET_PATH + "sacksCrate_N.png", Vector2(804, 528), 0.24, warm_tint)
	_create_texture_sprite(FARM_ASSET_PATH + "sack_N.png", Vector2(862, 536), 0.24, warm_tint)

	_create_texture_sprite(FARM_ASSET_PATH + "planks_N.png", Vector2(422, 596), 0.22, warm_tint)
	_create_texture_sprite(FARM_ASSET_PATH + "planks_N.png", Vector2(492, 596), 0.22, warm_tint)


func _create_tree(position, scale, trunk_color, leaf_color):
	var canopy_shadow = Panel.new()
	canopy_shadow.rect_position = position + Vector2(-34, -26) * scale + Vector2(6, 10)
	canopy_shadow.rect_size = Vector2(68, 52) * scale
	canopy_shadow.mouse_filter = Control.MOUSE_FILTER_IGNORE
	canopy_shadow.add_stylebox_override("panel", _make_backdrop_style(Color(0, 0, 0, 0.10), Color(0, 0, 0, 0), int(18 * scale)))
	map_canvas.add_child(canopy_shadow)

	var trunk = Panel.new()
	trunk.rect_position = position + Vector2(-8, 14) * scale
	trunk.rect_size = Vector2(16, 36) * scale
	trunk.mouse_filter = Control.MOUSE_FILTER_IGNORE
	trunk.add_stylebox_override("panel", _make_backdrop_style(trunk_color, trunk_color.darkened(0.25), int(8 * scale)))
	map_canvas.add_child(trunk)

	var canopy = Panel.new()
	canopy.rect_position = position + Vector2(-34, -26) * scale
	canopy.rect_size = Vector2(68, 52) * scale
	canopy.mouse_filter = Control.MOUSE_FILTER_IGNORE
	canopy.add_stylebox_override("panel", _make_backdrop_style(leaf_color, leaf_color.darkened(0.25), int(22 * scale)))
	map_canvas.add_child(canopy)

	var canopy_bump_left = Panel.new()
	canopy_bump_left.rect_position = position + Vector2(-52, -10) * scale
	canopy_bump_left.rect_size = Vector2(36, 32) * scale
	canopy_bump_left.mouse_filter = Control.MOUSE_FILTER_IGNORE
	canopy_bump_left.add_stylebox_override("panel", _make_backdrop_style(leaf_color.lightened(0.08), leaf_color.darkened(0.18), int(18 * scale)))
	map_canvas.add_child(canopy_bump_left)

	var canopy_bump_right = Panel.new()
	canopy_bump_right.rect_position = position + Vector2(18, -6) * scale
	canopy_bump_right.rect_size = Vector2(34, 30) * scale
	canopy_bump_right.mouse_filter = Control.MOUSE_FILTER_IGNORE
	canopy_bump_right.add_stylebox_override("panel", _make_backdrop_style(leaf_color.lightened(0.05), leaf_color.darkened(0.18), int(18 * scale)))
	map_canvas.add_child(canopy_bump_right)


func _create_flower_strip(rect, flower_color, accent_color):
	var bed = Panel.new()
	bed.rect_position = rect.position
	bed.rect_size = rect.size
	bed.mouse_filter = Control.MOUSE_FILTER_IGNORE
	bed.add_stylebox_override("panel", _make_backdrop_style(Color(0.39, 0.73, 0.31, 0.94), Color(0.23, 0.53, 0.18, 1.0), 10))
	map_canvas.add_child(bed)

	for index in range(6):
		var flower = Panel.new()
		flower.rect_position = rect.position + Vector2(6 + index * 12, 2)
		flower.rect_size = Vector2(10, 10)
		flower.mouse_filter = Control.MOUSE_FILTER_IGNORE
		flower.add_stylebox_override("panel", _make_backdrop_style(flower_color if index % 2 == 0 else accent_color, Color(1, 1, 1, 0), 8))
		map_canvas.add_child(flower)


func _create_fence_row(rect, fill, border):
	for index in range(9):
		var post = Panel.new()
		post.rect_position = rect.position + Vector2(index * 30, 0)
		post.rect_size = Vector2(8, rect.size.y)
		post.mouse_filter = Control.MOUSE_FILTER_IGNORE
		post.add_stylebox_override("panel", _make_backdrop_style(fill, border, 6))
		map_canvas.add_child(post)

	var rail = Panel.new()
	rail.rect_position = rect.position + Vector2(0, 2)
	rail.rect_size = Vector2(rect.size.x, 4)
	rail.mouse_filter = Control.MOUSE_FILTER_IGNORE
	rail.add_stylebox_override("panel", _make_backdrop_style(fill, border, 6))
	map_canvas.add_child(rail)


func _create_pond(rect, fill, border):
	var pond = Panel.new()
	pond.rect_position = rect.position
	pond.rect_size = rect.size
	pond.mouse_filter = Control.MOUSE_FILTER_IGNORE
	pond.add_stylebox_override("panel", _make_backdrop_style(fill, border, 22))
	map_canvas.add_child(pond)

	var shine = Panel.new()
	shine.rect_position = rect.position + Vector2(10, 8)
	shine.rect_size = rect.size - Vector2(20, 18)
	shine.mouse_filter = Control.MOUSE_FILTER_IGNORE
	shine.add_stylebox_override("panel", _make_backdrop_style(Color(1, 1, 1, 0.18), Color(1, 1, 1, 0), 18))
	map_canvas.add_child(shine)


func _create_area_title(text, rect, bg, fg):
	var panel = PanelContainer.new()
	panel.rect_position = rect.position
	panel.rect_size = rect.size
	panel.mouse_filter = Control.MOUSE_FILTER_IGNORE
	panel.add_stylebox_override("panel", _make_chip_style(bg))
	map_canvas.add_child(panel)

	var label = Label.new()
	label.text = text
	label.align = Label.ALIGN_CENTER
	label.valign = 1
	label.mouse_filter = Control.MOUSE_FILTER_IGNORE
	label.add_font_override("font", ui_small_font)
	label.add_color_override("font_color", fg)
	panel.add_child(label)


func _make_backdrop_style(fill, border, radius):
	var style = StyleBoxFlat.new()
	style.bg_color = fill
	style.border_color = border
	style.border_width_left = 2
	style.border_width_top = 2
	style.border_width_right = 2
	style.border_width_bottom = 2
	style.corner_radius_top_left = radius
	style.corner_radius_top_right = radius
	style.corner_radius_bottom_right = radius
	style.corner_radius_bottom_left = radius
	style.shadow_size = 8
	style.shadow_color = Color(0, 0, 0, 0.08)
	return style


func _make_shell_style(fill, border, radius, shadow_size, margin_h = 16, margin_top = 14, margin_bottom = 16):
	var style = StyleBoxFlat.new()
	style.bg_color = fill
	style.border_color = border
	style.border_width_left = 2
	style.border_width_top = 2
	style.border_width_right = 2
	style.border_width_bottom = 2
	style.content_margin_left = margin_h
	style.content_margin_top = margin_top
	style.content_margin_right = margin_h
	style.content_margin_bottom = margin_bottom
	style.corner_radius_top_left = radius
	style.corner_radius_top_right = radius
	style.corner_radius_bottom_right = radius
	style.corner_radius_bottom_left = radius
	style.shadow_size = shadow_size
	style.shadow_color = Color(0, 0, 0, 0.14)
	return style


func _create_map_spot(section_id, title_text, rect, fill, accent):
	var panel = Panel.new()
	panel.rect_position = rect.position
	panel.rect_size = rect.size
	panel.mouse_filter = Control.MOUSE_FILTER_IGNORE
	map_canvas.add_child(panel)

	var vbox = VBoxContainer.new()
	vbox.anchor_right = 1.0
	vbox.anchor_bottom = 1.0
	vbox.margin_left = 12.0
	vbox.margin_top = 10.0
	vbox.margin_right = -12.0
	vbox.margin_bottom = -10.0
	vbox.add_constant_override("separation", 4)
	vbox.mouse_filter = Control.MOUSE_FILTER_IGNORE
	panel.add_child(vbox)

	var header = PanelContainer.new()
	header.rect_min_size = Vector2(0, 22)
	header.mouse_filter = Control.MOUSE_FILTER_IGNORE
	vbox.add_child(header)

	var header_label = Label.new()
	header_label.text = _get_section_badge(section_id)
	header_label.align = Label.ALIGN_CENTER
	header_label.valign = 1
	header_label.mouse_filter = Control.MOUSE_FILTER_IGNORE
	header_label.add_font_override("font", ui_small_font)
	header_label.add_color_override("font_color", Color(0.97, 0.98, 0.95, 1.0))
	header.add_child(header_label)

	var title = Label.new()
	title.text = title_text
	title.rect_min_size = Vector2(0, 20)
	title.autowrap = true
	title.align = Label.ALIGN_CENTER
	title.mouse_filter = Control.MOUSE_FILTER_IGNORE
	title.add_font_override("font", ui_title_font if rect.size.x >= 230 else ui_font)
	title.add_color_override("font_color", Color(0.15, 0.12, 0.08, 1.0))
	vbox.add_child(title)

	var stat = Label.new()
	stat.autowrap = true
	stat.align = Label.ALIGN_CENTER
	stat.rect_min_size = Vector2(0, 22)
	stat.mouse_filter = Control.MOUSE_FILTER_IGNORE
	stat.add_font_override("font", ui_small_font)
	stat.add_color_override("font_color", Color(0.18, 0.15, 0.10, 0.95))
	vbox.add_child(stat)

	var hint = Label.new()
	hint.autowrap = true
	hint.align = Label.ALIGN_CENTER
	hint.rect_min_size = Vector2(0, 18)
	hint.mouse_filter = Control.MOUSE_FILTER_IGNORE
	hint.add_font_override("font", ui_small_font)
	hint.add_color_override("font_color", Color(0.28, 0.22, 0.16, 0.82))
	vbox.add_child(hint)

	var spacer = Control.new()
	spacer.size_flags_vertical = Control.SIZE_EXPAND_FILL
	spacer.mouse_filter = Control.MOUSE_FILTER_IGNORE
	vbox.add_child(spacer)

	var badge_row = HBoxContainer.new()
	badge_row.rect_min_size = Vector2(0, 24)
	badge_row.alignment = BoxContainer.ALIGN_CENTER
	badge_row.add_constant_override("separation", 4)
	badge_row.mouse_filter = Control.MOUSE_FILTER_IGNORE
	vbox.add_child(badge_row)

	var button = Button.new()
	button.name = "%sSpot" % section_id
	button.rect_position = rect.position
	button.rect_size = rect.size
	button.focus_mode = Control.FOCUS_NONE
	button.mouse_filter = Control.MOUSE_FILTER_STOP
	button.flat = true
	button.connect("pressed", self, "_on_select_section", [section_id])
	map_canvas.add_child(button)

	map_spots[section_id] = {
		"panel": panel,
		"button": button,
		"header": header,
		"header_label": header_label,
		"title": title,
		"stat": stat,
		"hint": hint,
		"badges": badge_row,
		"fill": fill,
		"accent": accent
	}
	_apply_spot_style(section_id)


func _create_chip(text, bg, fg):
	var chip = PanelContainer.new()
	chip.mouse_filter = Control.MOUSE_FILTER_IGNORE
	chip.rect_min_size = Vector2(0, 32)
	chip.add_stylebox_override("panel", _make_chip_style(bg))

	var label = Label.new()
	label.text = text
	label.align = Label.ALIGN_CENTER
	label.valign = 1
	label.mouse_filter = Control.MOUSE_FILTER_IGNORE
	label.add_font_override("font", ui_small_font)
	label.add_color_override("font_color", fg)
	chip.add_child(label)
	return chip


func _make_chip_style(bg):
	var style = StyleBoxFlat.new()
	style.bg_color = bg
	style.border_color = bg.darkened(0.26)
	style.border_width_left = 1
	style.border_width_top = 1
	style.border_width_right = 1
	style.border_width_bottom = 1
	style.content_margin_left = 10
	style.content_margin_top = 5
	style.content_margin_right = 10
	style.content_margin_bottom = 5
	style.corner_radius_top_left = 12
	style.corner_radius_top_right = 12
	style.corner_radius_bottom_right = 12
	style.corner_radius_bottom_left = 12
	style.shadow_size = 2
	style.shadow_color = Color(0, 0, 0, 0.08)
	return style


func _apply_spot_style(section_id):
	var spot = map_spots[section_id]
	var panel = spot["panel"]
	var button = spot["button"]
	var fill = spot["fill"]
	var accent = spot["accent"]
	var selected = selected_section == section_id

	var normal = StyleBoxFlat.new()
	normal.bg_color = Color(fill.r, fill.g, fill.b, 0.12 if selected else 0.06)
	normal.border_color = accent
	normal.border_width_left = 4 if selected else 1
	normal.border_width_top = 4 if selected else 1
	normal.border_width_right = 4 if selected else 1
	normal.border_width_bottom = 4 if selected else 1
	normal.corner_radius_top_left = 24
	normal.corner_radius_top_right = 24
	normal.corner_radius_bottom_right = 24
	normal.corner_radius_bottom_left = 24
	normal.shadow_color = Color(0, 0, 0, 0.10 if selected else 0.04)
	normal.shadow_size = 6 if selected else 2

	var hover = normal.duplicate()
	hover.bg_color = fill.lightened(0.08)

	var pressed = normal.duplicate()
	pressed.bg_color = fill.darkened(0.04)

	panel.add_stylebox_override("panel", normal)

	var transparent = StyleBoxFlat.new()
	transparent.bg_color = Color(0, 0, 0, 0)
	transparent.border_width_left = 0
	transparent.border_width_top = 0
	transparent.border_width_right = 0
	transparent.border_width_bottom = 0
	button.add_stylebox_override("normal", transparent)
	button.add_stylebox_override("hover", transparent)
	button.add_stylebox_override("pressed", transparent)
	button.add_stylebox_override("focus", transparent)

	var header_style = StyleBoxFlat.new()
	header_style.bg_color = accent.lightened(0.05) if selected else accent
	header_style.corner_radius_top_left = 14
	header_style.corner_radius_top_right = 14
	header_style.corner_radius_bottom_right = 14
	header_style.corner_radius_bottom_left = 14
	header_style.content_margin_left = 8
	header_style.content_margin_top = 4
	header_style.content_margin_right = 8
	header_style.content_margin_bottom = 4
	header_style.shadow_size = 2
	header_style.shadow_color = Color(0, 0, 0, 0.08)
	spot["header"].add_stylebox_override("panel", header_style)
	spot["title"].add_color_override("font_color", accent.darkened(0.45) if selected else Color(0.15, 0.12, 0.08, 1.0))


func _refresh_all():
	if not game_state:
		return

	_refresh_summary()
	_refresh_profile_buttons()
	_refresh_map_spots()
	_rebuild_inspector()
	_refresh_profile_overlay()


func _refresh_summary():
	if not game_state or not summary_label:
		return

	if not game_state.has_active_profile():
		summary_label.text = "프로필을 선택하면 목장 운영이 시작됩니다."
		event_label.text = "최근 상황: %s" % game_state.last_event
		_set_summary_tile_value("research", "프로필 대기")
		_set_summary_tile_value("production", "시설 없음")
		_set_summary_tile_value("storage", "자원 없음")
		_set_summary_tile_value("battle", "전투 대기")
		return

	var tick_seconds = int(ceil(game_state.get_seconds_until_next_tick()))
	var total_dinos = game_state.herbivore_pen.size() + game_state.carnivore_pen.size()
	summary_label.text = (
		"프로필 %d번 | %s | 메인 연구소 Lv.%d | 다음 생산까지 %d초\n"
		+ "채소 %d / 고기 %d를 운영 중이며, 수확 대기 자원은 지도에서 직접 회수합니다."
	) % [
		game_state.active_profile_slot,
		game_state.ranch_name,
		game_state.main_lab_level,
		tick_seconds,
		game_state.vegetables,
		game_state.meat
	]
	event_label.text = "최근 상황: %s" % game_state.last_event
	_set_summary_tile_value(
		"research",
		"메인 Lv.%d\n초식 %d / 육식 %d" % [
			game_state.main_lab_level,
			game_state.herbivore_lab_level,
			game_state.carnivore_lab_level
		]
	)
	_set_summary_tile_value(
		"production",
		"농장 %d개\n동물원 %d개" % [
			game_state.farms.size(),
			game_state.zoos.size()
		]
	)
	_set_summary_tile_value(
		"storage",
		"채소 %d / %d\n고기 %d / %d" % [
			game_state.pending_vegetables,
			game_state.get_pending_capacity("vegetables"),
			game_state.pending_meat,
			game_state.get_pending_capacity("meat")
		]
	)
	_set_summary_tile_value(
		"battle",
		"공룡 %d마리\n전투력 %d" % [
			total_dinos,
			game_state.get_total_battle_power()
		]
	)


func _refresh_profile_buttons():
	var has_profile = game_state and game_state.has_active_profile()
	reset_profile_button.disabled = not has_profile
	profile_close_button.disabled = not has_profile
	if has_profile:
		autosave_label.text = "자동 저장 켜짐 | 마지막 저장 %s" % _format_timestamp(game_state.last_saved_at)
	else:
		autosave_label.text = "자동 저장 대기"


func _refresh_map_spots():
	if map_spots.empty():
		return

	_set_spot_content(
		"main_lab",
		"메인 연구소",
		"Lv.%d" % game_state.main_lab_level,
		"다음: %s" % _get_next_unlock_text(),
		["중앙 관리"]
	)
	_set_spot_content(
		"farm_district",
		"채소 평원",
		"농장 %d개" % [
			game_state.farms.size(),
		],
		"수확 대기 %d" % game_state.pending_vegetables,
		["+%d/%s" % [game_state.get_total_vegetable_gain_per_tick(), _get_tick_unit_label()]]
	)
	_set_spot_content(
		"zoo_district",
		"고기 동물원",
		"동물원 %d개" % [
			game_state.zoos.size(),
		],
		"수확 대기 %d" % game_state.pending_meat,
		["+%d/%s" % [game_state.get_total_meat_gain_per_tick(), _get_tick_unit_label()]]
	)
	_set_spot_content(
		"herbivore_lab",
		"초식 연구소",
		"Lv.%d / %d" % [
			game_state.herbivore_lab_level,
			game_state.get_herbivore_lab_cap()
		],
		"해금 %d종" % game_state.get_unlocked_species("herbivore").size() if game_state.main_lab_level >= 5 else "메인 Lv.5 필요",
		[game_state.get_unlocked_species("herbivore")[0]["name"]] if game_state.get_unlocked_species("herbivore").size() > 0 else []
	)
	_set_spot_content(
		"carnivore_lab",
		"육식 연구소",
		"Lv.%d / %d" % [
			game_state.carnivore_lab_level,
			game_state.get_carnivore_lab_cap()
		],
		"해금 %d종" % game_state.get_unlocked_species("carnivore").size() if game_state.main_lab_level >= 10 else "메인 Lv.10 필요",
		[game_state.get_unlocked_species("carnivore")[0]["name"]] if game_state.get_unlocked_species("carnivore").size() > 0 else []
	)
	_set_spot_content(
		"herbivore_pen",
		"초식 우리",
		"공룡 %d마리" % game_state.herbivore_pen.size(),
		"전투력 %d" % _get_pen_power(game_state.herbivore_pen),
		["관리하기"]
	)
	_set_spot_content(
		"carnivore_pen",
		"육식 우리",
		"공룡 %d마리" % game_state.carnivore_pen.size(),
		"전투력 %d" % _get_pen_power(game_state.carnivore_pen),
		["관리하기"]
	)
	var enemy = game_state.get_current_enemy_wave()
	_set_spot_content(
		"battle_gate",
		"전투 게이트",
		"스테이지 %d" % game_state.battle_stage,
		"요구 전투력 %d" % enemy["power"],
		["도전"]
	)

	for section_id in map_spots.keys():
		_apply_spot_style(section_id)


func _set_spot_content(section_id, title_text, stat_text, hint_text, badges):
	var spot = map_spots[section_id]
	spot["title"].text = title_text
	spot["stat"].text = stat_text
	spot["hint"].text = hint_text
	_fill_badges(spot["badges"], badges, spot["accent"])


func _fill_badges(row, texts, accent):
	_clear_children(row)
	var visible_count = 0
	for text in texts:
		if text == "":
			continue
		row.add_child(_create_chip(text, accent.lightened(0.50), Color(0.18, 0.12, 0.08, 1.0)))
		visible_count += 1
		if visible_count >= 1:
			break
	row.visible = visible_count > 0


func _build_level_badges(levels, prefix):
	if levels.empty():
		return ["빈 슬롯"]

	var badges = []
	for index in range(min(levels.size(), 4)):
		badges.append("%s %d호 Lv.%d" % [prefix, index + 1, levels[index]])
	if levels.size() > 4:
		badges.append("외 %d개" % (levels.size() - 4))
	return badges


func _set_summary_tile_value(key, text):
	if summary_tiles.has(key):
		summary_tiles[key]["value"].text = text


func _get_section_badge(section_id):
	if section_id == "main_lab":
		return "중앙 연구"
	if section_id == "farm_district":
		return "채집 지구"
	if section_id == "zoo_district":
		return "사육 지구"
	if section_id == "herbivore_lab":
		return "초식 연구"
	if section_id == "carnivore_lab":
		return "육식 연구"
	if section_id == "herbivore_pen":
		return "초식 우리"
	if section_id == "carnivore_pen":
		return "육식 우리"
	return "전투 출격"


func _build_species_badges(family):
	var unlocked = game_state.get_unlocked_species(family)
	if unlocked.empty():
		return ["잠김"]

	var badges = []
	for index in range(min(unlocked.size(), 3)):
		badges.append(unlocked[index]["name"])
	if unlocked.size() > 3:
		badges.append("외 %d종" % (unlocked.size() - 3))
	return badges


func _build_dino_badges(pen):
	if pen.empty():
		return ["비어 있음"]

	var badges = []
	for index in range(min(pen.size(), 3)):
		badges.append("%s Lv.%d" % [pen[index]["name"], pen[index]["level"]])
	if pen.size() > 3:
		badges.append("외 %d마리" % (pen.size() - 3))
	return badges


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
	return "연구소 상한 +1 준비"


func _rebuild_inspector():
	if not inspector_content:
		return

	_clear_children(inspector_content)
	inspector_title_label.text = _get_section_title(selected_section)
	inspector_hint_label.text = _get_section_hint(selected_section)

	if selected_section == "main_lab":
		_build_main_lab_inspector()
	elif selected_section == "farm_district":
		_build_support_inspector("farm")
	elif selected_section == "zoo_district":
		_build_support_inspector("zoo")
	elif selected_section == "herbivore_lab":
		_build_lab_inspector("herbivore")
	elif selected_section == "carnivore_lab":
		_build_lab_inspector("carnivore")
	elif selected_section == "herbivore_pen":
		_build_pen_inspector("herbivore")
	elif selected_section == "carnivore_pen":
		_build_pen_inspector("carnivore")
	else:
		_build_battle_inspector()


func _get_section_title(section_id):
	if section_id == "main_lab":
		return "메인 연구소"
	if section_id == "farm_district":
		return "채소 평원 관리"
	if section_id == "zoo_district":
		return "고기 동물원 관리"
	if section_id == "herbivore_lab":
		return "초식공룡 연구소"
	if section_id == "carnivore_lab":
		return "육식공룡 연구소"
	if section_id == "herbivore_pen":
		return "초식 우리"
	if section_id == "carnivore_pen":
		return "육식 우리"
	return "전투 게이트"


func _get_section_hint(section_id):
	if section_id == "main_lab":
		return "모든 건물 상한과 연구소 해금은 메인 연구소 레벨을 기준으로 열립니다."
	if section_id == "farm_district":
		return "채소를 생산하는 구역입니다. 농장 수는 메인 연구소 레벨만큼 늘어나고 최대 10개까지 지을 수 있습니다."
	if section_id == "zoo_district":
		return "고기를 생산하는 구역입니다. 동물원 수는 메인 연구소 레벨만큼 늘어나고 최대 10개까지 지을 수 있습니다."
	if section_id == "herbivore_lab":
		return "초식공룡 연구소 레벨마다 새로운 초식공룡이 한 종씩 열립니다."
	if section_id == "carnivore_lab":
		return "육식공룡 연구소 레벨마다 새로운 육식공룡이 한 종씩 열립니다."
	if section_id == "herbivore_pen":
		return "여기서 초식공룡을 레벨업하거나 판매해 채소와 고기를 회수합니다."
	if section_id == "carnivore_pen":
		return "여기서 육식공룡을 레벨업하거나 판매해 자원을 회수합니다."
	return "전체 공룡 전투력을 모아 악당 공룡 웨이브에 도전합니다."


func _build_main_lab_inspector():
	var overview = _create_card(
		inspector_content,
		"메인 연구소 Lv.%d" % game_state.main_lab_level,
		"건물 상한 %d개 | 건물 최대 레벨 %d\n초식 연구소 상한 %d | 육식 연구소 상한 %d" % [
			game_state.get_support_building_limit(),
			game_state.get_building_max_level(),
			game_state.get_herbivore_lab_cap(),
			game_state.get_carnivore_lab_cap()
		],
		Color(0.51, 0.35, 0.08, 1.0)
	)
	_add_action_row(
		overview,
		"업그레이드 비용 %s" % _format_cost(game_state.get_main_lab_upgrade_cost()),
		"업그레이드",
		"_on_upgrade_main_lab",
		[],
		not game_state.has_resources(game_state.get_main_lab_upgrade_cost())
	)

	_create_card(
		inspector_content,
		"다음 해금 목표",
		_get_next_unlock_text(),
		Color(0.54, 0.43, 0.16, 1.0)
	)
	_create_card(
		inspector_content,
		"목장 운영 팁",
		"채소와 고기를 먼저 모은 뒤 메인 연구소를 한 단계 올리면 농장과 동물원을 더 지을 수 있습니다.",
		Color(0.30, 0.47, 0.23, 1.0)
	)


func _build_support_inspector(kind):
	var is_farm = kind == "farm"
	var title = "채소 농장" if is_farm else "고기 동물원"
	var buildings = game_state.farms if is_farm else game_state.zoos
	var total_gain = game_state.get_total_vegetable_gain_per_tick() if is_farm else game_state.get_total_meat_gain_per_tick()
	var pending_amount = game_state.pending_vegetables if is_farm else game_state.pending_meat
	var pending_cap = game_state.get_pending_capacity("vegetables" if is_farm else "meat")
	var build_cost = game_state.get_farm_build_cost() if is_farm else game_state.get_zoo_build_cost()
	var build_method = "_on_build_farm" if is_farm else "_on_build_zoo"
	var collect_method = "_on_collect_farm" if is_farm else "_on_collect_zoo"
	var limit = game_state.get_support_building_limit()

	var overview = _create_card(
		inspector_content,
		"%s 구역" % title,
		"보유 %d / %d | 총 %s당 생산 %d | 수확 대기 %d / %d" % [buildings.size(), limit, _get_tick_unit_label(), total_gain, pending_amount, pending_cap],
		Color(0.20, 0.44, 0.12, 1.0) if is_farm else Color(0.45, 0.24, 0.14, 1.0)
	)
	_add_action_row(
		overview,
		"%s %d를 바로 회수합니다." % ["채소" if is_farm else "고기", pending_amount],
		"수확",
		collect_method,
		[],
		pending_amount <= 0
	)
	_add_action_row(
		overview,
		"새 %s 비용 %s" % [title, _format_cost(build_cost)],
		"새로 짓기",
		build_method,
		[],
		buildings.size() >= limit or not game_state.has_resources(build_cost)
	)

	for index in range(buildings.size()):
		var level = buildings[index]
		var cost = game_state.get_farm_upgrade_cost(index) if is_farm else game_state.get_zoo_upgrade_cost(index)
		var can_upgrade = level < game_state.get_building_max_level()
		var card = _create_card(
			inspector_content,
			"%s %d호" % [title, index + 1],
			"현재 레벨 %d | %s당 생산 %d" % [level, _get_tick_unit_label(), game_state.get_resource_gain_for_level(level)],
			Color(0.27, 0.48, 0.16, 1.0) if is_farm else Color(0.43, 0.27, 0.14, 1.0)
		)
		_add_action_row(
			card,
			"강화 비용 %s" % _format_cost(cost),
			"강화",
			"_on_upgrade_farm" if is_farm else "_on_upgrade_zoo",
			[index],
			not can_upgrade or not game_state.has_resources(cost)
		)


func _build_lab_inspector(kind):
	var is_herbivore = kind == "herbivore"
	var lab_level = game_state.herbivore_lab_level if is_herbivore else game_state.carnivore_lab_level
	var cap = game_state.get_herbivore_lab_cap() if is_herbivore else game_state.get_carnivore_lab_cap()
	var locked = game_state.main_lab_level < (5 if is_herbivore else 10)
	var build_cost = game_state.get_lab_build_cost(kind)
	var action_cost = build_cost if lab_level == 0 else game_state.get_lab_upgrade_cost(kind)
	var title = "초식공룡 연구소" if is_herbivore else "육식공룡 연구소"
	var accent = Color(0.49, 0.39, 0.14, 1.0) if is_herbivore else Color(0.49, 0.22, 0.10, 1.0)

	var overview = _create_card(
		inspector_content,
		"%s Lv.%d / %d" % [title, lab_level, cap],
		"메인 연구소 레벨 조건 %d | 해금된 종 %d" % [
			5 if is_herbivore else 10,
			game_state.get_unlocked_species(kind).size()
		],
		accent
	)
	_add_action_row(
		overview,
		"비용 %s" % _format_cost(action_cost) if not locked else "아직 잠겨 있습니다.",
		"건설" if lab_level == 0 else "강화",
		"_on_upgrade_lab",
		[kind],
		locked or lab_level >= cap or not game_state.has_resources(action_cost)
	)

	if locked:
		_create_card(
			inspector_content,
			"잠금 상태",
			"메인 연구소 레벨이 %d가 되면 이 연구소를 지을 수 있습니다." % (5 if is_herbivore else 10),
			accent
		)
		return

	if lab_level == 0:
		_create_card(
			inspector_content,
			"연구 준비",
			"연구소를 먼저 지은 뒤 공룡 알을 생산할 수 있습니다.",
			accent
		)
		return

	for species in game_state.get_species_by_family(kind):
		var cost = game_state.get_dino_create_cost(species["id"])
		var unlocked = species["unlock_level"] <= lab_level
		var card = _create_card(
			inspector_content,
			species["name"],
			"연구소 필요 Lv.%d | 기본 공격 %d | 기본 방어 %d" % [
				species["unlock_level"],
				species["base_attack"],
				species["base_defense"]
			],
			accent
		)
		_add_action_row(
			card,
			"생산 비용 %s" % _format_cost(cost),
			"생산" if unlocked else "잠김",
			"_on_create_dino",
			[species["id"]],
			not unlocked or not game_state.has_resources(cost)
		)


func _build_pen_inspector(kind):
	var is_herbivore = kind == "herbivore"
	var pen = game_state.herbivore_pen if is_herbivore else game_state.carnivore_pen
	var title = "초식 우리" if is_herbivore else "육식 우리"
	var accent = Color(0.21, 0.44, 0.16, 1.0) if is_herbivore else Color(0.47, 0.21, 0.15, 1.0)

	_create_card(
		inspector_content,
		"%s 현황" % title,
		"배치 %d마리 | 전투력 %d" % [pen.size(), _get_pen_power(pen)],
		accent
	)

	if pen.empty():
		_create_card(
			inspector_content,
			"빈 우리",
			"연구소에서 공룡을 생산하면 이곳에 자동으로 들어옵니다.",
			accent
		)
		return

	for dino in pen:
		var cost = game_state.get_dino_level_up_cost(kind, dino["id"])
		var reward = game_state.get_dino_sell_reward(dino)
		var card = _create_card(
			inspector_content,
			"%s Lv.%d" % [dino["name"], dino["level"]],
			"공격 %d | 방어 %d | 판매 보상 %s" % [
				dino["attack"],
				dino["defense"],
				_format_cost(reward)
			],
			accent
		)
		_add_action_row(
			card,
			"레벨업 비용 %s" % _format_cost(cost),
			"레벨업",
			"_on_level_up_dino",
			[kind, dino["id"]],
			dino["level"] >= game_state.MAX_DINO_LEVEL or not game_state.has_resources(cost)
		)
		_add_action_row(
			card,
			"바로 판매해서 자원 회수",
			"판매",
			"_on_sell_dino",
			[kind, dino["id"]],
			false
		)


func _build_battle_inspector():
	var enemy = game_state.get_current_enemy_wave()
	var reward_text = _format_cost({
		"vegetables": enemy["reward_vegetables"],
		"meat": enemy["reward_meat"]
	})

	var overview = _create_card(
		inspector_content,
		"현재 적: %s" % enemy["name"],
		"요구 전투력 %d | 승리 보상 %s" % [enemy["power"], reward_text],
		Color(0.45, 0.22, 0.11, 1.0)
	)
	_add_action_row(
		overview,
		"우리 공룡 전체 전투력 %d" % game_state.get_total_battle_power(),
		"도전",
		"_on_challenge_battle",
		[],
		game_state.herbivore_pen.size() + game_state.carnivore_pen.size() == 0
	)

	var roster = _create_card(
		inspector_content,
		"선봉대",
		_get_top_dino_summary(),
		Color(0.43, 0.28, 0.14, 1.0)
	)
	_add_info(roster, "배틀은 우리에 있는 공룡 전부의 공격과 방어를 합산해 판정합니다.")


func _get_top_dino_summary():
	var combined = []
	for dino in game_state.herbivore_pen:
		combined.append(dino)
	for dino in game_state.carnivore_pen:
		combined.append(dino)

	if combined.empty():
		return "아직 전투에 투입할 공룡이 없습니다."

	combined.sort_custom(self, "_sort_dinos_by_power")
	var lines = []
	for index in range(min(combined.size(), 3)):
		var dino = combined[index]
		lines.append("%s Lv.%d | 전투력 %d" % [dino["name"], dino["level"], int(dino["attack"]) + int(dino["defense"])])
	return "\n".join(lines)


func _sort_dinos_by_power(a, b):
	var a_power = int(a["attack"]) + int(a["defense"])
	var b_power = int(b["attack"]) + int(b["defense"])
	return a_power > b_power


func _create_card(parent, title_text, body_text, accent):
	var panel = PanelContainer.new()
	panel.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	panel.add_stylebox_override("panel", _make_card_style(accent))
	parent.add_child(panel)

	var shell = VBoxContainer.new()
	shell.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	shell.add_constant_override("separation", 0)
	panel.add_child(shell)

	var ribbon = ColorRect.new()
	ribbon.rect_min_size = Vector2(0, 6)
	ribbon.color = accent.lightened(0.08)
	shell.add_child(ribbon)

	var margin = MarginContainer.new()
	margin.add_constant_override("margin_left", 14)
	margin.add_constant_override("margin_top", 12)
	margin.add_constant_override("margin_right", 14)
	margin.add_constant_override("margin_bottom", 14)
	shell.add_child(margin)

	var box = VBoxContainer.new()
	box.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	box.add_constant_override("separation", 6)
	margin.add_child(box)

	if title_text != "":
		var title_row = HBoxContainer.new()
		title_row.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		title_row.add_constant_override("separation", 8)
		box.add_child(title_row)

		var dot = Panel.new()
		dot.rect_min_size = Vector2(14, 14)
		dot.add_stylebox_override("panel", _make_chip_style(accent))
		title_row.add_child(dot)

		var title = Label.new()
		title.text = title_text
		title.autowrap = true
		title.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		_style_label(title, true)
		title_row.add_child(title)

	if body_text != "":
		var body = Label.new()
		body.text = body_text
		body.autowrap = true
		_style_label(body)
		box.add_child(body)

	return box


func _make_card_style(accent):
	var style = StyleBoxFlat.new()
	style.bg_color = Color(0.99, 0.98, 0.95, 0.98)
	style.border_color = accent
	style.border_width_left = 2
	style.border_width_top = 2
	style.border_width_right = 2
	style.border_width_bottom = 2
	style.content_margin_left = 0
	style.content_margin_top = 0
	style.content_margin_right = 0
	style.content_margin_bottom = 0
	style.corner_radius_top_left = 16
	style.corner_radius_top_right = 16
	style.corner_radius_bottom_right = 16
	style.corner_radius_bottom_left = 16
	style.shadow_size = 8
	style.shadow_color = Color(0, 0, 0, 0.08)
	return style


func _add_action_row(parent, text, button_text, method_name, binds, disabled):
	var row = HBoxContainer.new()
	row.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	row.add_constant_override("separation", 8)
	parent.add_child(row)

	var label = Label.new()
	label.text = text
	label.autowrap = true
	label.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	label.rect_min_size = Vector2(0, 34)
	_style_label(label)
	row.add_child(label)

	var button = Button.new()
	button.text = button_text
	button.disabled = disabled
	button.rect_min_size = Vector2(110, 40)
	button.connect("pressed", self, method_name, binds)
	_style_button(button)
	row.add_child(button)


func _add_info(parent, text):
	var label = Label.new()
	label.text = text
	label.autowrap = true
	_style_label(label, false, true)
	parent.add_child(label)


func _build_profile_overlay(root):
	profile_overlay = Control.new()
	profile_overlay.name = "ProfileOverlay"
	profile_overlay.anchor_right = 1.0
	profile_overlay.anchor_bottom = 1.0
	profile_overlay.mouse_filter = Control.MOUSE_FILTER_STOP
	root.add_child(profile_overlay)

	var overlay_bg = ColorRect.new()
	overlay_bg.anchor_right = 1.0
	overlay_bg.anchor_bottom = 1.0
	overlay_bg.color = Color(0, 0, 0, 0.74)
	profile_overlay.add_child(overlay_bg)

	var panel = PanelContainer.new()
	panel.anchor_left = 0.5
	panel.anchor_top = 0.5
	panel.anchor_right = 0.5
	panel.anchor_bottom = 0.5
	panel.margin_left = -280.0
	panel.margin_top = -220.0
	panel.margin_right = 280.0
	panel.margin_bottom = 220.0
	profile_overlay.add_child(panel)

	var wrapper = VBoxContainer.new()
	wrapper.anchor_right = 1.0
	wrapper.anchor_bottom = 1.0
	wrapper.add_constant_override("separation", 8)
	panel.add_child(wrapper)

	var title = Label.new()
	title.text = "프로필 선택"
	_style_label(title, true)
	wrapper.add_child(title)

	var info = Label.new()
	info.text = "가족용으로 로그인 없이 3개 슬롯을 씁니다. 비어 있는 슬롯은 새 목장으로 시작할 수 있고, 모든 진행은 자동 저장됩니다."
	info.autowrap = true
	_style_label(info, false, true)
	wrapper.add_child(info)

	profile_name_input = LineEdit.new()
	profile_name_input.text = "새 목장"
	profile_name_input.rect_min_size = Vector2(0, 42)
	_style_line_edit(profile_name_input)
	wrapper.add_child(profile_name_input)

	var divider = HSeparator.new()
	wrapper.add_child(divider)

	var scroll = ScrollContainer.new()
	scroll.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	scroll.size_flags_vertical = Control.SIZE_EXPAND_FILL
	wrapper.add_child(scroll)

	profile_list_body = VBoxContainer.new()
	profile_list_body.size_flags_horizontal = Control.SIZE_EXPAND_FILL
	profile_list_body.size_flags_vertical = Control.SIZE_EXPAND_FILL
	profile_list_body.add_constant_override("separation", 8)
	scroll.add_child(profile_list_body)

	profile_close_button = Button.new()
	profile_close_button.text = "닫기"
	profile_close_button.rect_min_size = Vector2(0, 42)
	profile_close_button.connect("pressed", self, "_on_close_profile_menu")
	_style_button(profile_close_button)
	wrapper.add_child(profile_close_button)


func _refresh_profile_overlay():
	if not profile_overlay or not game_state:
		return

	_clear_children(profile_list_body)

	for slot in range(1, game_state.PROFILE_SLOT_COUNT + 1):
		var summary = game_state.get_profile_summary(slot)
		var row = HBoxContainer.new()
		row.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		row.add_constant_override("separation", 8)
		profile_list_body.add_child(row)

		var slot_card = PanelContainer.new()
		slot_card.size_flags_horizontal = Control.SIZE_EXPAND_FILL
		slot_card.add_stylebox_override("panel", _make_card_style(Color(0.36, 0.52, 0.24, 1.0)))
		row.add_child(slot_card)

		var card_box = VBoxContainer.new()
		card_box.add_constant_override("separation", 4)
		slot_card.add_child(card_box)

		var label = Label.new()
		label.autowrap = true
		_style_label(label, true)
		card_box.add_child(label)

		var sublabel = Label.new()
		sublabel.autowrap = true
		_style_label(sublabel, false, true)
		card_box.add_child(sublabel)

		if summary["exists"]:
			label.text = "%d번 슬롯 | %s" % [slot, summary["ranch_name"]]
			sublabel.text = "메인 연구소 Lv.%d | 마지막 저장 %s" % [
				summary["main_lab_level"],
				_format_timestamp(summary["updated_at"])
			]
		else:
			label.text = "%d번 슬롯 | 비어 있음" % slot
			sublabel.text = "목장 이름을 입력하고 새로 시작하세요."

		var action_button = Button.new()
		action_button.text = "불러오기" if summary["exists"] else "새로 시작"
		action_button.disabled = summary["exists"] and game_state.active_profile_slot == slot
		action_button.rect_min_size = Vector2(110, 42)
		action_button.connect(
			"pressed",
			self,
			"_on_load_profile_slot" if summary["exists"] else "_on_create_profile_slot",
			[slot]
		)
		_style_button(action_button)
		row.add_child(action_button)

		var reset_button = Button.new()
		reset_button.text = "초기화"
		reset_button.disabled = not summary["exists"]
		reset_button.rect_min_size = Vector2(92, 42)
		reset_button.connect("pressed", self, "_on_reset_profile_slot", [slot])
		_style_button(reset_button)
		row.add_child(reset_button)

	profile_overlay.visible = is_profile_overlay_open or not game_state.has_active_profile()


func _format_cost(cost):
	return "채소 %d / 고기 %d" % [cost["vegetables"], cost["meat"]]


func _format_timestamp(timestamp):
	if timestamp <= 0:
		return "기록 없음"
	var date = OS.get_datetime_from_unix_time(timestamp)
	return "%04d-%02d-%02d %02d:%02d" % [
		date["year"],
		date["month"],
		date["day"],
		date["hour"],
		date["minute"]
	]


func _get_tick_unit_label():
	if not game_state:
		return "10초"
	return "%d초" % int(game_state.RESOURCE_TICK_SECONDS)


func _clear_children(node):
	for child in node.get_children():
		node.remove_child(child)
		child.queue_free()


func _queue_focus_map(section_id):
	yield(get_tree(), "idle_frame")
	yield(get_tree(), "idle_frame")
	_focus_map_on_section(section_id)


func _focus_map_on_section(section_id):
	if not map_scroll or not map_spots.has(section_id):
		return

	var button = map_spots[section_id]["button"]
	var view_size = map_scroll.rect_size
	if view_size.x <= 0 or view_size.y <= 0:
		return

	var target_x = int(button.rect_position.x + button.rect_size.x * 0.5 - view_size.x * 0.5)
	var target_y = int(button.rect_position.y + button.rect_size.y * 0.5 - view_size.y * 0.35)
	var max_x = int(max(0, map_canvas.rect_min_size.x - view_size.x))
	var max_y = int(max(0, map_canvas.rect_min_size.y - view_size.y))

	map_scroll.scroll_horizontal = clamp(target_x, 0, max_x)
	map_scroll.scroll_vertical = clamp(target_y, 0, max_y)


func set_selected_section(section_id):
	selected_section = section_id
	_refresh_map_spots()
	_rebuild_inspector()


func _on_select_section(section_id):
	set_selected_section(section_id)
	if map_scroll and map_spots.has(section_id):
		call_deferred("_queue_focus_map", section_id)


func _on_upgrade_main_lab():
	game_state.upgrade_main_lab()


func _on_open_profile_menu():
	is_profile_overlay_open = true
	_refresh_profile_overlay()


func _on_close_profile_menu():
	if not game_state.has_active_profile():
		return
	is_profile_overlay_open = false
	_refresh_profile_overlay()


func _on_create_profile_slot(slot):
	game_state.create_profile(slot, profile_name_input.text)
	if game_state.active_profile_slot == slot:
		is_profile_overlay_open = false
	_refresh_profile_overlay()


func _on_load_profile_slot(slot):
	game_state.load_profile(slot)
	if game_state.active_profile_slot == slot:
		is_profile_overlay_open = false
	_refresh_profile_overlay()


func _on_reset_profile_slot(slot):
	game_state.reset_profile(slot)
	is_profile_overlay_open = is_profile_overlay_open or not game_state.has_active_profile()
	_refresh_profile_overlay()


func _on_reset_active_profile():
	if not game_state.has_active_profile():
		return
	game_state.reset_profile(game_state.active_profile_slot)
	is_profile_overlay_open = true
	_refresh_profile_overlay()


func _on_build_farm():
	game_state.build_farm()


func _on_build_zoo():
	game_state.build_zoo()


func _on_collect_farm():
	game_state.collect_farm_harvest()


func _on_collect_zoo():
	game_state.collect_zoo_harvest()


func _on_upgrade_farm(index):
	game_state.upgrade_farm(index)


func _on_upgrade_zoo(index):
	game_state.upgrade_zoo(index)


func _on_upgrade_lab(kind):
	game_state.upgrade_lab(kind)


func _on_create_dino(species_id):
	game_state.create_dino(species_id)


func _on_level_up_dino(family, dino_id):
	game_state.level_up_dino(family, dino_id)


func _on_sell_dino(family, dino_id):
	game_state.sell_dino(family, dino_id)


func _on_challenge_battle():
	game_state.challenge_enemy_wave()
