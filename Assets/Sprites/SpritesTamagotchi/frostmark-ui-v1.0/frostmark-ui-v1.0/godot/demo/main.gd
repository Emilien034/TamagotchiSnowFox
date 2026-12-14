extends Control
## Frostmark theme demo. Open this scene from anywhere inside your project:
## it finds frostmark_theme.tres next to its own folder and builds a few
## themed controls. Run with `-- --shot <file.png>` to save a 1x screenshot.

func _ready() -> void:
	var here: String = get_script().resource_path.get_base_dir()
	theme = load(here.path_join("../frostmark_theme.tres"))
	var bg := ColorRect.new()
	bg.color = Color("#171d31")
	bg.size = Vector2(320, 180)
	add_child(bg)
	var win := PanelContainer.new()
	win.position = Vector2(8, 8)
	win.size = Vector2(148, 110)
	add_child(win)
	var col := VBoxContainer.new()
	col.add_theme_constant_override("separation", 3)
	win.add_child(col)
	var title := Label.new()
	title.text = "Frostmark theme"
	col.add_child(title)
	for v in [["", 0.7], ["ProgressBarMana", 0.4], ["ProgressBarXp", 0.55], ["ProgressBarWarmth", 0.25]]:
		var bar := ProgressBar.new()
		bar.theme_type_variation = v[0]
		bar.show_percentage = false
		bar.custom_minimum_size = Vector2(120, 8)
		bar.value = v[1] * 100.0
		col.add_child(bar)
	var row := HBoxContainer.new()
	col.add_child(row)
	for v in [["", "OK"], ["ButtonIce", "MAP"], ["ButtonBrass", "GO"]]:
		var b := Button.new()
		b.theme_type_variation = v[0]
		b.text = v[1]
		b.custom_minimum_size = Vector2(36, 14)
		row.add_child(b)
	var chk := CheckBox.new()
	chk.text = "Auto sort"
	chk.button_pressed = true
	col.add_child(chk)
	var side := PanelContainer.new()
	side.theme_type_variation = "PanelVellum"
	side.position = Vector2(164, 8)
	side.size = Vector2(148, 40)
	add_child(side)
	var note := Label.new()
	note.text = "Tooltip on vellum"
	note.add_theme_color_override("font_color", Color("#0b0e1c"))
	side.add_child(note)
	var ice := PanelContainer.new()
	ice.theme_type_variation = "PanelIce"
	ice.position = Vector2(164, 54)
	ice.size = Vector2(148, 64)
	add_child(ice)
	var opts := VBoxContainer.new()
	opts.add_theme_constant_override("separation", 2)
	ice.add_child(opts)
	var vol := Label.new()
	vol.text = "Music volume"
	opts.add_child(vol)
	var sl := HSlider.new()
	sl.value = 60
	sl.custom_minimum_size = Vector2(120, 12)
	opts.add_child(sl)
	var snow := CheckButton.new()
	snow.text = "Snowfall"
	snow.button_pressed = true
	opts.add_child(snow)
	var tabs := TabContainer.new()
	tabs.position = Vector2(8, 124)
	tabs.size = Vector2(304, 50)
	add_child(tabs)
	for t in ["Gear", "Loot"]:
		var l := Label.new()
		l.name = t
		l.text = "Tab: " + t
		tabs.add_child(l)
	var args := OS.get_cmdline_user_args()
	var i := args.find("--shot")
	if i >= 0 and i + 1 < args.size():
		await get_tree().process_frame
		await get_tree().process_frame
		await RenderingServer.frame_post_draw
		get_viewport().get_texture().get_image().save_png(args[i + 1])
		get_tree().quit()
