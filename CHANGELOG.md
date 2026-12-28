# Changelog

## Installer update, 2026-12-28

- The installer now finds the game by itself from any store: Steam, the itch app, Epic, GOG, the Xbox app and others, and copies unpacked in Downloads, Desktop, Documents or a folder called Games. If the installer you have doesn't offer to update itself, download it once more; from then on it always asks. The mod itself hasn't changed.

## 1.2.2

### Changed

- The last key layout you choose now always counts, whether you choose it in the game or in the installer. Before, picking the same layout in the installer a second time did nothing if you had changed it in the game since.
- The installer asks for the key layout each time you install or update, with **Keep the layout you use now** already selected when the mod has been used before.

### Fixed

- Chapter 15, A Childless Crow: when the story moved you to another part of the canyon, the guide could search from the old place for 20 seconds and then lead you wrong. It now stops, or starts again from where you are.
- The list no longer names places in another part of the scene that you can't reach yet.
- Ben and Mord have a description at two points by the campfire where they had none.
- Options: "Tutorials Enabled" now says that Space changes it, as Left and Right don't.
- Starting a chapter again, from chapter select or with Continue, now describes the place and says what's around you again. Before, that was left out if it was the same chapter you were just in, and in the demo the litter you had to pick up was missing from the list.
- Auto-walk now waits while the mod settings or the pause menu are open, and goes on when you close them. Before, opening either one ended it without a word.
- In the menus, r (or the right stick click) repeated the last words spoken, such as "Settings closed", instead of the menu item you're on.
- At the beach at night, looking out to sea only said "Something". It now says "The sea" and describes the view. Mord has a description at one more point by the campfire.
- The game's Controls screen, under Options: switching it between keyboard and controller only said "keyboard" each time. It now reads the controls you switched to, and each line below says its keys or buttons.
- Controllers: the mod now reads the controller in the same way as the game does. Before, the game also acted on some of the mod's buttons:
  - View (Create or Share) opened the game's pause menu together with the mod's settings.
  - A and B in the settings list also pressed things in the game.
  - LT plus B could also turn you around.
  - Auto-walk could be slow and jerky with a controller connected.
- Pressing a button on a controller the game can't use, such as a DualSense without Steam Input, was met with silence. The mod now says what to do. The README wrongly said that such a controller works by itself.
- Auto-walk turned the wrong way with the game's Invert X option on, and gave up.
- Backspace no longer takes you back to a part of the scene that the story has already moved you out of.
- If your screen reader is closed or changed while you play, the mod looks for it again instead of staying silent.
- With "Describe things that happen without words" off, a few characters were counted as described although they weren't.
- Plugging in headphones while you play could silence the mod's sounds.
- What Cloanne says about a bird was read all at once, so only her last line was heard. Now each press reads the next line, r repeats it, and after the last line you hear where the next bird is.
- Where you look around with Left and Right, reaching the last thing on one side was met with silence. The mod now says "Nothing further that way".
- If the mod's settings can't be read when the game starts, they're no longer overwritten with the defaults later on.
- Turning is quick, so by the time you heard "In reach" you had often turned past the thing. When the guide brings something into reach, turning and walking now stop there by themselves. Let go of the key, or keep holding it for a moment, to go on.
- When you've just turned or walked past something, the interact key now says where it is, such as "Alan is just out of reach, 11 o'clock. Press slash to face it.", and slash (RT on a controller) turns you to it.
- Three characters reach out to one side of where they face, by 20 to 36 degrees: Mord on the first visit to the campsite, Ben and Mord at the bathroom, and whoever carries the stick in the last chapter. The guide and slash turned you straight towards the thing, so "In reach" could fail to come, even with the last thing you have to do. They now turn you so that it's really in reach, and so does auto-walk.
- Chapter 5: the guide searched for several seconds for the tent in the back of the car, and then said there was no clear way to it. It now leads you there at once.
- "You are Brad and Cloanne now", and other words that say who you are, could be cut off by the guide's next direction. The guide now waits for them.
- The guide said "Turn to behind you to face Tent". It now says "Turn around".
- The end of Meryl and Alan's story was silent for about ten seconds. It's now described, and so is the first view of the campfire at night.

## 1.2.1

### Fixed

- With the binoculars, choosing the next or previous bird could skip a bird, or not lead back to the one before, while birds were flying around. The birds now keep their order until you put the binoculars down.
- In the sound glossary, Ctrl+Up at the first sound and Ctrl+Down at the last one said nothing. They now read the sound again, as in the settings list. The same goes for Home and End.
- If the mod's settings couldn't be read when the game started, the installer's key layout answer could replace all of them with the defaults.

## 1.2.0

### Added

- A laptop key layout, for keyboards without Page Up, Page Down, Home and End. Apostrophe and semicolon go through what's around you (and choose a bird with the binoculars), and ] and [ change the category. The tips, hints and help then name these keys.
- The installer asks which key layout you want. Updating from an older version asks once. You can change it any time in the mod's settings (**Key layout**).
- Ctrl+Up and Ctrl+Down jump to the start and the end of the settings list and the sound glossary, like Home and End.

### Fixed

- The installer could refuse to install the mod, saying the game "isn't supported on Windows here". The game's description for the installer now names the folder where the game keeps its saves. The installer only needs to know it; it never changes your saves.

## 1.1.2

### Added

- A sound glossary at the end of the mod's settings list: hear each of the mod's sounds and what it means.
- A setting for how directions are given: clock positions ("2 o'clock"), compass points ("north-east"), or words from where you face ("ahead on your right").

### Fixed

- The guide and auto-walk now take you all the way to the toilet block's west door, when Mord needs the bathroom. They took a small lip in the floor of the passage there for a wall, so they stopped short and only the east door could be reached. Routes elsewhere can now cross such small lips too.

## 1.1.1

### Fixed

- A controller button could now and then be missed, or also acted on by the game, depending on the order things ran in.
- With the game's option to swap the buttons on, X (Square) no longer also works as the game's back button, and the hints name the swapped buttons.
- A PlayStation controller used without Steam Input: the mod's settings list moves with the stick and d-pad, and the hints name Circle for interact and Cross for back, as the game uses them.
- The controller quick-turn hint was wrong: hold the stick back and press the back button to turn around.
- A PlayStation controller connected without Steam no longer counts as in use while it rests, so the hints stay on the keyboard until you press something.
- Pressing the interact button on a controller with nothing in reach now says so, as Space does.
- The pause-menu button is named for your controller in the game's controls screen (Options on PlayStation).

## 1.1.0

### Added

- Controller support, for Xbox and PlayStation controllers: every feature of the mod has a button, with LT (L2) held for a second use. The game's own buttons keep working as before.
- The mod notices whether you used the keyboard or a controller last, and its tips, hints, menus and help name the keys or the buttons to match, with Xbox or PlayStation names.
- A setting for the controller button names, for a PlayStation controller that Steam presents as an Xbox one.

### Fixed

- Auto-walk and the settings list work while the game is reading a controller.
- The developers' screenshot button (the left stick click) no longer does anything, as the mod uses it.

## 1.0.0

The first version. The whole game and the whole demo can be played without sight.

### Added

- Speech and braille through Prism, for the full game and the demo, with every line also written to the log.
- Menus, the chapter list (with described chapter pictures), options, tips and prompts are read. Titles and credits are read as they appear.
- Dialogue is read line by line, with the speaker's name when the speaker changes, and a history to go back through. Lines of only dots are read as "ellipsis".
- A scanner that lists the people, things and goals around you by distance and direction, following Darkvision's design. Scenery has a list of its own, for knowing what's around.
- A guide that finds a walkable way and leads you along it with sound and speech while you do the walking. It says when it has led you to scenery, which has nothing to use.
- Auto-walk: Shift+g walks you to what you picked by itself, along the guide's way. Any walking key stops it.
- Thuds and spoken obstacles, which side is clear, and a key to get back to the last clear spot.
- Descriptions of every place, every person as they're dressed in each scene, every thing you can use, every piece of litter, the poses in the sitting scenes, the chapter pictures, and what happens without words. Somebody already described isn't described again when they first speak. When you go on as somebody else, the mod always says who.
- Birdwatching by ear, with a tone that leads you to each bird.
- Giving the stick away at the end names who each choice is for.
- Space or e with nothing in reach says so.
- What to do here, where am I, repeat, key help, and a settings list inside the game.
- An update check on the title screen.
