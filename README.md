# Wide Ocean Big Jacket Access

Wide Ocean Big Jacket Access is a mod that makes Wide Ocean Big Jacket, the camping story by Turnfollow, playable without sight. It reads all dialogue, menus and signs, and describes the places, the people, the chapter pictures and the moments that happen without words. It tells you what's around you, and guides you there with sound and speech while you do the walking, or walks you there by itself. If your screen reader has a braille display connected, everything the mod reads goes to braille too.

It works with the full game and with the free demo. It speaks through NVDA, JAWS and other Windows screen readers, and falls back to Windows' built-in voices if no screen reader is running.

- Join the Discord to chat, get help or report problems: <https://discord.gg/KNDXhztGGK>
- Support shaysters on Patreon: <https://patreon.com/ShayMods626>

## Requirements

- Wide Ocean Big Jacket or its demo for 64-bit Windows, from Steam (<https://store.steampowered.com/app/1198040/>) or itch.io (<https://turnfollow.itch.io/wide-ocean-big-jacket>).
- A screen reader such as NVDA or JAWS (optional; without one, the mod uses Windows' built-in speech).

## Installing

1. Close the game if it's running.
2. Download **WideOceanBigJacketAccessInstaller.exe** from the [latest release](https://github.com/shaysters/wide-ocean-access/releases/latest).
3. Run it. It finds the game and the demo by itself, from Steam, the itch app, Epic, GOG, the Xbox app or another store, and also if you unpacked them in your Downloads, Desktop or Documents folder or in a folder called Games. If it can't, use the Browse button next to the game folder, and choose the folder that contains `Wide Ocean Big Jacket.exe` (or `Wide Ocean Big Jacket Demo.exe`).
4. Choose **Install**. The installer asks which key layout you want: **Standard**, or **Laptop** for keyboards without Page Up, Page Down, Home and End (see [Laptop key layout](#laptop-key-layout)). It also installs BepInEx, the mod loader the mod needs. To play both the game and the demo, install the mod in each.
5. Start the game as usual. The mod says "Wide Ocean Big Jacket Access loaded", with its version.

If the installer won't start and mentions `VCRUNTIME140.dll`, install the [Microsoft Visual C++ Redistributable (x64)](https://aka.ms/vs/17/release/vc_redist.x64.exe) and try again.

### Copies from other stores

The mod doesn't depend on Steam, so Windows copies from other stores, such as itch.io, should work the same. So far only the Steam copies have been tested. If the installer doesn't find your copy, use the Browse button and choose the folder with the game's `.exe` file. If you use the itch app, that folder is inside `%APPDATA%\itch\apps`. Please say on the Discord how it went.

### Updating and uninstalling

Keep the installer. Run it again to update to the newest version, or to uninstall. It asks for the key layout again, with **Keep the layout you use now** already selected. Close the game first. When a newer version is out, the mod says so on the title screen (you can turn that off in the settings).

### Installing by hand

1. Install BepInEx 5.4.23.5 for **64-bit** Windows: download `BepInEx_win_x64_5.4.23.5.zip` from the [BepInEx releases](https://github.com/BepInEx/BepInEx/releases/tag/v5.4.23.5) and extract it into the game folder.
2. Download **WideOceanBigJacketAccess.zip** from the same release as the installer and extract it into the game folder. It puts the mod in `BepInEx\plugins`.

The game folder is the one with the `.exe` file. On Steam, it's one folder deeper than usual:

```
C:\Program Files (x86)\Steam\steamapps\common\Wide Ocean Big Jacket\wide_ocean_big_jacket_20200730_win
C:\Program Files (x86)\Steam\steamapps\common\Wide Ocean Big Jacket Demo\wide_ocean_big_jacket_demo_win
```

To uninstall a manual install, delete the `BepInEx\plugins\WideOceanBigJacketAccess` folder and the files `WideOceanBigJacketAccess-README.md` and `WideOceanBigJacketAccess-CHANGELOG.md` from the game folder. To remove BepInEx as well, also delete the `BepInEx` folder, `winhttp.dll`, `doorstop_config.ini`, `.doorstop_version` and `changelog.txt`. The mod doesn't change any of the game's own files.

## Playing

The story is told in short chapters. In most of them you walk around a small place and talk to people; in a few you sit still and look from one person to the next. You often change character between chapters, and sometimes within one. The mod says who you are.

- **A new place:** when you can move, you hear a description of the place and what's around you: "Around you: Brad, ahead, 4 metres; Picnic table, 2 o'clock, 7 metres". Directions are like a clock: 12 is ahead, 3 is right, 6 is behind you. When the story adds something new, you hear that too.
- **What's around you:** go through the people, things and goals near you, nearest first, without moving. The categories are everything to do, people, things, goals and scenery. Scenery, such as the trailer or the picnic table, has its own list only, since there's nothing to use there; it's for knowing what's around.
  - Page Down: next.
  - Page Up: previous.
  - Ctrl+Page Down: next category.
  - Ctrl+Page Up: previous category.
  - x: describe what you picked.
- **The guide:** press g to be led to what you picked, or to the nearest thing that matters. You do the walking. Beeps come from the direction of the next point on the way. A bright double tone means you face it, so walk; a plain beep on your left or right means turn that way; a low beep means it's behind you. Two rising notes mean you've reached a point where the way bends, and the mod says the new direction. Three rising notes mean you've arrived. If you leave the way, the guide finds a new one from where you are. When something comes into reach where the guide leads, turning and walking stop there by themselves; let go of the key, or keep holding it for a moment, to go on.
- **Just out of reach:** if you turn or walk past something, or stand right at it but face another way, press Space and the mod says where it is. Press / to face it.
- **Auto-walk:** Shift+g walks you to what you picked, or to the nearest thing that matters, along the same way the guide would take. You hear "Walking to" and then what's in reach when you get there. Any walking or turning key, Escape, or Shift+g again stops it, and so does anyone starting to talk. Opening the mod settings or the pause menu only holds it up until you close them.
- **A quicker way to turn:** slash turns you to face the next point, or what you picked.
- **Walking into something:** you hear a thud, what's in the way and which side is clear. If you ever get stuck, Backspace puts you back at the last spot where you walked freely.
- **Interacting:** when something is in reach, its name is read. Press Space.
- **Dialogue:** each line is read as it appears, with the speaker's name when the speaker changes. The first time you meet someone, they're described after their first line.
  - Space: go on.
  - , (comma): earlier line.
  - . (period): later line.
- **Sitting scenes:**
  - Left: look at the next person or thing to the left. What they're doing is described.
  - Right: look at the next person or thing to the right.
  - Space: talk.
- **Birdwatching:** in the canyon, a tone leads you to the nearest bird you haven't spotted yet. It comes from the side the bird is on, its pitch is higher when the bird is higher up and lower when it's lower down, and it beeps faster as you get closer. When the bird is right in the middle, the tone changes. Then you hear a chime and the bird's name.
  - Space: raise the binoculars, when nothing is in reach.
  - Arrow keys: follow the tone.
  - Space, after the chime: hear Cloanne's notes about the bird.
  - Page Down: next bird.
  - Page Up: previous bird.
  - z or r: hear its direction in words.
  - Escape, or Space with nothing in view: put the binoculars down.
- **Chapters:** the chapter list reads each title, and x describes the chapter's picture.

If you don't know what to do, press i. It says what the chapter wants from you, and lists what you can interact with right now.

## Keys

| Key | What it does |
|---|---|
| Up, or w | Walk forward (the game's own keys). |
| Down, or s | Walk back (the game's own keys). |
| Left, or a | Turn left. In sitting scenes, look at the next thing that way (the game's own keys). |
| Right, or d | Turn right. In sitting scenes, look at the next thing that way (the game's own keys). |
| Down, twice quickly | Turn around (the game's own key). |
| Space or e | Interact, select, next line (the game's own keys). |
| Escape | Pause menu, or back (the game's own key). |
| Page Down | What's around you: next. With the binoculars: next bird. |
| Page Up | What's around you: previous. With the binoculars: previous bird. |
| Ctrl+Page Down | Next category. |
| Ctrl+Page Up | Previous category. |
| ] (right bracket) | Next category, the same as Ctrl+Page Down. |
| [ (left bracket) | Previous category, the same as Ctrl+Page Up. |
| g | Guide to what you picked, on or off. |
| Shift+g | Auto-walk to what you picked; any walking key stops it. |
| / (slash) | Face what you picked, or the next point of the guide. |
| z | Where am I: who you are, the place, which way you face, and what's in reach. |
| i | What to do here. |
| x | Describe what you picked, whoever is speaking, or a chapter's picture. |
| Shift+x | Describe the place. |
| Backspace | Go back to the last clear spot. |
| r | Repeat. |
| , (comma) | Earlier dialogue. |
| . (period) | Later dialogue. |
| m | Open or close the mod's settings. |
| h | Hear the list of keys. |

### Laptop key layout

For keyboards without Page Up, Page Down, Home and End, choose the laptop layout in the installer, or in the mod's settings (**Key layout**). Then:

| Key | What it does |
|---|---|
| ' (apostrophe) | What's around you: next. With the binoculars: next bird. |
| ; (semicolon) | What's around you: previous. With the binoculars: previous bird. |
| ] (right bracket) | Next category. |
| [ (left bracket) | Previous category. |
| Ctrl+Down | In the settings list and the sound glossary: jump to the end. |
| Ctrl+Up | In the settings list and the sound glossary: jump to the start. |

Every other key stays the same. The keys of both layouts work in either one; the layout decides which keys the mod's tips, hints and help name.

## Controller

Everything works with a controller too: Xbox controllers, and PlayStation controllers through Steam Input or DS4Windows. Use whichever you like; the mod notices which you used last, and its tips, hints and help name the keys or the buttons to match. Hold LT (L2) for the second use of a button.

| Xbox | PlayStation | What it does |
|---|---|---|
| Left stick or d-pad | Left stick or d-pad | Walk and turn, or look at the next thing in sitting scenes (the game's own). |
| A | Cross | Interact, select, next line (the game's own). |
| B | Circle | Back (the game's own). |
| Menu | Options | Pause menu (the game's own). |
| RB | R1 | What's around you: next. In a conversation: later lines. With the binoculars: next bird. |
| LB | L1 | What's around you: previous. In a conversation: earlier lines. With the binoculars: previous bird. |
| LT plus RB | L2 plus R1 | Next category. |
| LT plus LB | L2 plus L1 | Previous category. |
| Y | Triangle | Guide to what you picked, on or off. |
| LT plus Y | L2 plus Triangle | Auto-walk; moving the stick stops it. |
| X | Square | Describe what you picked, or whoever is speaking. |
| LT plus X | L2 plus Square | Describe the place. |
| RT | R2 | Face what you picked. |
| Right stick click | R3 | Repeat. |
| LT plus right stick click | L2 plus R3 | Where am I. |
| Left stick click | L3 | What to do here. |
| LT plus B | L2 plus Circle | Go back to the last clear spot. |
| View | Create or Share | The mod's settings. In the list, the stick or d-pad moves, A (Cross) changes, B (Circle) closes. |
| LT plus View | L2 plus Create or Share | Hear the list of buttons. |

The game can only use controllers it knows. A DualSense (PlayStation 5) isn't one of them: start the game from Steam with Steam Input turned on for the controller, or use DS4Windows. If you press a button on a controller the game can't use, the mod tells you. An older DualShock 4 may also work by itself.

The mod tells Xbox and PlayStation controllers apart by their names. A PlayStation controller going through Steam Input looks like an Xbox one; if the mod names the wrong buttons, choose them in the settings (**Controller button names**).

## Settings

Press **m** to open the settings.

- Up: previous setting.
- Down: next setting.
- Enter, Space, Left or Right: change a setting.
- Escape or **m**: close the list.

The game is paused while the list is open. Changes are saved immediately.

- **Describe each new place** (on).
- **Describe characters when you first meet them** (on).
- **Describe things that happen without words** (on).
- **Say when something new is in reach or gone** (on).
- **Say who speaks before every line** (off): with this off, you hear the name only when the speaker changes.
- **Sound and speech when you walk into something** (on).
- **Say the direction after turning** (on).
- **How directions are given** (clock): clock positions ("2 o'clock", with 12 o'clock straight ahead), compass points ("north-east"), or words from where you face ("ahead on your right"). This changes the list, "where am I", "New:" and the guide.
- **Guide beacon volume** (loud): quiet, medium or loud.
- **Key layout** (standard): standard, with Page Down and Page Up, or laptop, with apostrophe and semicolon. You can choose it here or in the installer; the last choice counts.
- **Controller button names** (automatic): automatic, Xbox or PlayStation.
- **Announce available updates** (on): the mod asks GitHub for the latest version once each time the game starts; nothing else is sent.

### Sound glossary

Near the end of the settings list, **Sound glossary** lets you hear each of the mod's sounds and what it means.

- Enter, or A on a controller: open it.
- Up: previous sound. Each one plays as it's read.
- Down: next sound.
- Enter or Space: play it again.
- Escape or Left, or B on a controller: go back to the settings.

- **Guide beacon, to one side:** a bright double beep from your left or right. The next point on the guide's way is ahead of you, on that side.
- **Guide beacon, straight on:** a short, high tick. You're facing the next point.
- **Guide beacon, behind you:** a low, dull beep. Turn around.
- **Point reached:** two quick notes going up.
- **Arrived:** three notes going up. What you picked is in reach, or with the binoculars, a bird is in view.
- **Something new nearby:** two soft notes, low then high, before its name.
- **Bump:** a low thud when you walk into something.
- **Binoculars, finding a bird:** the beacon beep from the bird's side, higher or lower with the bird, and the high tick when you're on it.

## Troubleshooting

The mod's settings are in `BepInEx\config\WideOceanBigJacketAccess-settings.txt` in the game folder, and its log is `BepInEx\LogOutput.log`. Everything the mod says is in the log on lines starting with `SAY`. If something goes wrong, include the log when you report it.

To report a problem or suggest something, open an issue on the [GitHub page](https://github.com/shaysters/wide-ocean-access/issues) or ask on the Discord.

## Credits

This project was developed by [shaysters](https://github.com/shaysters). A lot of the code, and the descriptions, were written with Claude Code, Anthropic's AI coding assistant.

- The scanner's design follows [Darkvision](https://github.com/bradjrenshaw/darkvision-wotr) by [Bradley Renshaw](https://github.com/bradjrenshaw).
- The installer is built with [Loadstone](https://github.com/bradjrenshaw/loadstone) by [Bradley Renshaw](https://github.com/bradjrenshaw).
- Speech and braille through [Prism](https://github.com/ethindp/prism) by Ethin Probst, MPL-2.0.
- Mods are loaded by [BepInEx](https://github.com/BepInEx/BepInEx).

Wide Ocean Big Jacket is made by Turnfollow. This mod isn't affiliated with or endorsed by Turnfollow.

The mod is under the [MIT license](https://github.com/shaysters/wide-ocean-access/blob/main/LICENSE): you may use, change and share it, as long as the copyright notice and the license stay with it. Parts made by other people, such as Prism, keep their own licenses.

## For developers

Build instructions and how the mod works are in [DEVELOPING.md](DEVELOPING.md).
