Frostmark: Pixel Frost & Steel UI + 96 Icons, v1.0
==================================================

A cold, northern pixel UI kit: steel, ice, runestone and vellum windows, with
96 matching 16x16 icons. Everything is 1 art pixel = 1 image pixel. Scale by
whole numbers with nearest-neighbour filtering and turn mipmaps off.

ui/          every UI sprite as its own PNG, grouped by folder
icons/A/     96 icons, 16x16, 1px ink outline (primary set)
icons/B/     the same 96 icons with a heavy 8-way outline
sheets/      ui.png (1px gaps), icons-A.png and icons-B.png (8 per row, no gaps),
             icons-frozen.png (every icon iced over, for slot_frozen; same layout as A)
font/        Hearthmark 5x7 pixel font: BMFont (.fnt + .png) and TrueType (.ttf)
mockups/     inventory, dialogue and crafting screens at 1x (320x180) and 3x
previews/    4x GIFs of the animated cursor, dialogue arrow and button states
godot/       frostmark_theme.tres, a Godot 4 Theme built from these sprites
atlas.json   rects, 9-slice borders, hotspots, animation timings, palette

9-slice: atlas.json "nineSlice" gives left/top/right/bottom borders in pixels.
"stretch" edges are uniform, so stretching or tiling them gives the same result.
Windows have a 12px title bar inside the top border. Vellum uses 6px borders,
the others 8px.

Decorations: "snowcap" sits on a window's top edge and "icicles" hang from its
bottom edge; both tile horizontally (see the mockups).

Bars: bar_frame is a 9-slice; tile bar_fill_hp / mp / xp / warmth (4x4)
horizontally into its 4px fill area. Each bar has a 9x9 icon.

Cursors carry a "hotspot". cursor_wait (snowflake) and dialogue_next are 4-frame
animations with per-frame durations in ms under "animations".

Icon categories (8 each): weapons, armour, potions, food, keys, crystals, runes,
tools, magic, status, materials, trophies.

Font: cap height 7, lineHeight 10. Glyphs are snow white (#eef5fb), so tinting
works; multiply by pure white to keep them as drawn. TTF: use
10, 20, 30 ... px with anti-aliasing and hinting off.

Godot 4: copy this folder into your project and set the Theme of a Control to
godot/frostmark_theme.tres. Set the project's default texture filter to Nearest.

Sister pack: Hearthmark (warm wood and parchment), https://colefoster.itch.io/hearthmark-rpg-ui

Licence: CC0 1.0 Universal (public domain; see LICENSE.txt). Credit is welcome,
never required.

----
This pack's page: https://colefoster.itch.io/frostmark-pixel-ui
New versions go up there, and a rating helps other devs find it.
Follow me on itch to hear when new tools and packs go up:
https://colefoster.itch.io
