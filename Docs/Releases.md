# Releases

Unzip anywhere and run `OpenFF3 Enhanced.exe` to play. The Crystal editor is a separate download (the "Crystal editing tools" release), only for those who wish to edit the game or make mods. It needs the Steam or GOG copies of the games on the machine (Final Fantasy III the 3D remake); none of this data is in the zip or in this
repository. Windows 10/11, x64; the .NET runtime is inside, nothing to install. The game keeps its saves and settings in a `userdata` folder beside `OpenFF3 Enhanced.exe`.

## 1.1.8 - OpenFF3 Enhanced (2026-12-16)

**Fixed**
- **Spell and ability close-ups in battle:** the camera that sometimes cuts in on a hero casting a spell or using an ability was zoomed in and pushed to the left in turn-based mode. In turn-based mode, the party member steps forward and then performs their turn, before stepping back. In the vanilla game, they would step forward, receive their command, and then step backwards again before performing their turn. As a result, the camera was in the wrong position for this zoomed in view (or more accurately, the party member was standing in the wrong place). The camera now moves with the hero and frames them as the original game does. Thanks to [NonHumani](https://github.com/NonHumani) for the report ([#25](https://github.com/ausnick2001/OpenFF3-Enhanced/issues/25)).

**Instructions**

**Windows**

Make sure you have Final Fantasy III 3D installed from either Steam or GOG (GOG is untested but should work). Download the zip below, unzip it anywhere, run `OpenFF3 Enhanced.exe` and play. If you already have 0.9.7 or later, the game offers this update itself; your saves and settings in `userdata` are kept.

**Android (experimental)**

Tested so far only on an AYN Thor and RG 406V, so expect rough edges. It is made for handhelds with buttons (or a pad connected), and now also works by touch on a single screen (see the Touch buttons setting). You need your own copy of Final Fantasy III (3D remake) from Steam or GOG, copied onto the device.

1. On the device, download `OpenFF3-Enhanced-1.1.8-android.apk` from the GitHub release page and tap it to install. Android will ask you to allow installs from your browser (or file manager) the first time, and because the app does not come from the Play Store it may also say it has not seen this app before: choose the option to install anyway (under "More details" if you do not see it).
2. Open OpenFF3 Enhanced. It asks for "All files access" (this keeps your saves, mods and game files safe across reinstalls). Allow it and open the game again.
3. If it says the game files were not found, choose "Yes, find them", pick your Final Fantasy III folder (the one that holds `files`, 'platforms' `sound`, the game .exe etc.) and wait for it to be copied. Or copy that folder yourself into `/sdcard/OpenFF3/FF3` (copying from Windows Explorer over a cable can take hours and skip files; `adb push` or the picker is faster and more reliable). If the copy is incomplete, the game now tells you which files are missing and offers to copy again. When the copy is done the game asks you to open it again.
4. The game then offers the HD textures: an Android version, smaller than the PC one (about 0.8 GB to download, 1.4 GB on the device). The game closes afterwards to switch them on; open it again.
5. The game keeps its settings, saves, logs and mods in `/sdcard/OpenFF3/app`. To save space on the device, the OpenFF3 menu's Move game data row moves them, and the game files, to a folder you pick, such as an SD card. Updates are offered on the title screen, and Android asks you to confirm each one.
6. The opening movie: handhelds cannot play Steam's `opening.mkv` smoothly, so when you start a New Game the game asks whether you would like to watch it on YouTube instead. Choosing yes opens Youtube in your browser, then switching back starts the game.

**Steam Deck / Linux (experimental)**

1. In Game Mode, make sure Final Fantasy III (the 3D remake) is installed from Steam on your Deck.
2. Switch to Desktop Mode (Steam button > Power > Switch to Desktop).
3. In the Deck's web browser, download `OpenFF3-Enhanced-1.1.8-linux-x64.tar.gz` from the GitHub release page.
4. Open your Downloads folder, right-click the file and choose Extract > Extract archive here.
5. Open the extracted folder and double-click `OpenFF3-Enhanced.desktop`. If the Deck asks whether to run or trust it, choose yes.
6. The first time, if the game asks where Final Fantasy III is, choose the game's folder, the one that contains FF3_Win32.exe. It is usually /home/deck/.local/share/Steam/steamapps/common/FINAL FANTASY III, or /run/media/mmcblk0p1/steamapps/common/FINAL FANTASY III if the game is on your SD card. (.local is a hidden folder: press Ctrl+H in the folder window to show it.) It remembers your choice.

**If double-clicking does not work**, start it from a terminal instead, the way earlier versions did: in the extracted folder, right-click an empty space and choose Open Terminal Here, then type `./openff3-enhanced.sh` and press Enter. (If it says permission denied, run `chmod +x openff3-enhanced.sh "OpenFF3 Enhanced"` once and try again.) Don't run the .dll file. Then carry on from step 6 above.

If it gives an error when downloading the HD textures, they can be downloaded manually from here: https://github.com/ausnick2001/OpenFF3-Enhanced/releases/tag/hd-textures then just copy and paste into your "mods" folder in the game directory (make sure you download and extract the update into the textures folder as well, saying yes when it asks you to overwrite the files).

To play from Game Mode: in Desktop Mode, open Steam, choose Games > Add a Non-Steam Game to My Library > Browse, set the file filter to All files, pick openff3-enhanced.sh and add it.

This build is experimental and has had little testing on the Deck, so if something goes wrong please report it on GitHub with your logs/ff3.log.





## 1.1.7 - OpenFF3 Enhanced (2026-12-13)

**Changed**
- **Gambits:** a job command that needs a foe (Provoke, Steal, Jump...) now shows greyed out, with a note, when the gambit's condition is on an ally or yourself, instead of disappearing from the list.
- **Battle camera set to behind the party:** while you choose a party member for a spell or item, the pointer over the heroes on the field is no longer drawn (it suggested left and right); the pointer on the party menu and the turn order bar, which move with up and down, stay.

**Fixed**
- **Gambit screens' button prompts:** the lines naming the buttons (turn on, remove, move up, another hero, show all, page) showed the wrong letters on a pad. They now show your Button icons setting's own pictures: the real PlayStation, Xbox or Switch button pictures. The Xbox and Switch pictures also replace the drawn lettered buttons everywhere else the game shows pad buttons (hints, the Controller configuration page).
- **Gambits' command names:** a gambit that used a job command such as Provoke announced it as Attack, or as the command you had last picked by hand in that fight. It now announces the command it uses.

**Instructions**

**Windows**

Make sure you have Final Fantasy III 3D installed from either Steam or GOG (GOG is untested but should work). Download the zip below, unzip it anywhere, run `OpenFF3 Enhanced.exe` and play. If you already have 0.9.7 or later, the game offers this update itself; your saves and settings in `userdata` are kept.

**Android (experimental)**

Tested so far only on an AYN Thor and RG 406V, so expect rough edges. It is made for handhelds with buttons (or a pad connected), and now also works by touch on a single screen (see the Touch buttons setting). You need your own copy of Final Fantasy III (3D remake) from Steam or GOG, copied onto the device.

1. On the device, download `OpenFF3-Enhanced-1.1.7-android.apk` from the GitHub release page and tap it to install. Android will ask you to allow installs from your browser (or file manager) the first time, and because the app does not come from the Play Store it may also say it has not seen this app before: choose the option to install anyway (under "More details" if you do not see it).
2. Open OpenFF3 Enhanced. It asks for "All files access" (this keeps your saves, mods and game files safe across reinstalls). Allow it and open the game again.
3. If it says the game files were not found, choose "Yes, find them", pick your Final Fantasy III folder (the one that holds `files`, 'platforms' `sound`, the game .exe etc.) and wait for it to be copied. Or copy that folder yourself into `/sdcard/OpenFF3/FF3` (copying from Windows Explorer over a cable can take hours and skip files; `adb push` or the picker is faster and more reliable). If the copy is incomplete, the game now tells you which files are missing and offers to copy again. When the copy is done the game asks you to open it again.
4. The game then offers the HD textures: an Android version, smaller than the PC one (about 0.8 GB to download, 1.4 GB on the device). The game closes afterwards to switch them on; open it again.
5. The game keeps its settings, saves, logs and mods in `/sdcard/OpenFF3/app`. To save space on the device, the OpenFF3 menu's Move game data row moves them, and the game files, to a folder you pick, such as an SD card. Updates are offered on the title screen, and Android asks you to confirm each one.
6. The opening movie: handhelds cannot play Steam's `opening.mkv` smoothly, so when you start a New Game the game asks whether you would like to watch it on YouTube instead. Choosing yes opens Youtube in your browser, then switching back starts the game.

**Steam Deck / Linux (experimental)**

1. In Game Mode, make sure Final Fantasy III (the 3D remake) is installed from Steam on your Deck.
2. Switch to Desktop Mode (Steam button > Power > Switch to Desktop).
3. In the Deck's web browser, download `OpenFF3-Enhanced-1.1.7-linux-x64.tar.gz` from the GitHub release page.
4. Open your Downloads folder, right-click the file and choose Extract > Extract archive here.
5. Open the extracted folder and double-click `OpenFF3-Enhanced.desktop`. If the Deck asks whether to run or trust it, choose yes.
6. The first time, if the game asks where Final Fantasy III is, choose the game's folder, the one that contains FF3_Win32.exe. It is usually /home/deck/.local/share/Steam/steamapps/common/FINAL FANTASY III, or /run/media/mmcblk0p1/steamapps/common/FINAL FANTASY III if the game is on your SD card. (.local is a hidden folder: press Ctrl+H in the folder window to show it.) It remembers your choice.

**If double-clicking does not work**, start it from a terminal instead, the way earlier versions did: in the extracted folder, right-click an empty space and choose Open Terminal Here, then type `./openff3-enhanced.sh` and press Enter. (If it says permission denied, run `chmod +x openff3-enhanced.sh "OpenFF3 Enhanced"` once and try again.) Don't run the .dll file. Then carry on from step 6 above.

If it gives an error when downloading the HD textures, they can be downloaded manually from here: https://github.com/ausnick2001/OpenFF3-Enhanced/releases/tag/hd-textures then just copy and paste into your "mods" folder in the game directory (make sure you download and extract the update into the textures folder as well, saying yes when it asks you to overwrite the files).

To play from Game Mode: in Desktop Mode, open Steam, choose Games > Add a Non-Steam Game to My Library > Browse, set the file filter to All files, pick openff3-enhanced.sh and add it.

This build is experimental and has had little testing on the Deck, so if something goes wrong please report it on GitHub with your logs/ff3.log.





## 1.1.6 - OpenFF3 Enhanced (2026-12-12)

**Added**
- **Move game data (Android):** a new row in the OpenFF3 menu moves the game files, HD textures, mods, settings and saves to a folder you pick, such as an SD card, to free up space on the device's own storage. The game closes and the move runs the next time you open it, with a progress screen; nothing is removed from the old place until every file has been checked at the new one. Once moved, the same row offers Move back. If the SD card is out when you start the game, it says so instead of starting empty. Thanks to [goosemontana](https://github.com/goosemontana) for the suggestion.
- **World map on the bottom screen (dual-screen Android):** the Reset button on the bottom screen's button row is now a Map button. On the overworld it swaps the party for the world map, with your position, the towns, caves, castles and other places you have visited, and any ships or airships; the button then says Party, and tapping it brings the party back. In a dungeon the same button swaps the dungeon map and the party. Reset is still in the OpenFF3 menu.
- **World map in the minimap box (PC and single-screen Android):** with the minimap on, the overworld now shows the world map in the minimap's corner box, with your position, the places you have visited, and any ships or airships on it. It uses the minimap's on/off and size settings.
- **Battle spoils on the top screen (dual-screen Android):** at the end of a battle the spoils (gil, experience, items) and the defeat message now show in the help bar at the top of the top screen, where you are looking by then, and no longer on the bottom screen.

**Fixed**
- **Save file list on a touch screen:** there was no way to leave it by touch. It now has a Back button in the bottom left corner.
- **Mod list on a touch screen:** the Back button was hard to hit and could seem unresponsive; it is now easier to tap.

**Instructions**

**Windows**

Make sure you have Final Fantasy III 3D installed from either Steam or GOG (GOG is untested but should work). Download the zip below, unzip it anywhere, run `OpenFF3 Enhanced.exe` and play. If you already have 0.9.7 or later, the game offers this update itself; your saves and settings in `userdata` are kept.

**Android (experimental)**

Tested so far only on an AYN Thor and RG 406V, so expect rough edges. It is made for handhelds with buttons (or a pad connected), and now also works by touch on a single screen (see the Touch buttons setting). You need your own copy of Final Fantasy III (3D remake) from Steam or GOG, copied onto the device.

1. On the device, download `OpenFF3-Enhanced-1.1.6-android.apk` from the GitHub release page and tap it to install. Android will ask you to allow installs from your browser (or file manager) the first time, and because the app does not come from the Play Store it may also say it has not seen this app before: choose the option to install anyway (under "More details" if you do not see it).
2. Open OpenFF3 Enhanced. It asks for "All files access" (this keeps your saves, mods and game files safe across reinstalls). Allow it and open the game again.
3. If it says the game files were not found, choose "Yes, find them", pick your Final Fantasy III folder (the one that holds `files`, 'platforms' `sound`, the game .exe etc.) and wait for it to be copied. Or copy that folder yourself into `/sdcard/OpenFF3/FF3` (copying from Windows Explorer over a cable can take hours and skip files; `adb push` or the picker is faster and more reliable). If the copy is incomplete, the game now tells you which files are missing and offers to copy again. When the copy is done the game asks you to open it again.
4. The game then offers the HD textures: an Android version, smaller than the PC one (about 0.8 GB to download, 1.4 GB on the device). The game closes afterwards to switch them on; open it again.
5. The game keeps its settings, saves, logs and mods in `/sdcard/OpenFF3/app`. To save space on the device, the OpenFF3 menu's Move game data row moves them, and the game files, to a folder you pick, such as an SD card. Updates are offered on the title screen, and Android asks you to confirm each one.
6. The opening movie: handhelds cannot play Steam's `opening.mkv` smoothly, so when you start a New Game the game asks whether you would like to watch it on YouTube instead. Choosing yes opens Youtube in your browser, then switching back starts the game.

**Steam Deck / Linux (experimental)**

1. In Game Mode, make sure Final Fantasy III (the 3D remake) is installed from Steam on your Deck.
2. Switch to Desktop Mode (Steam button > Power > Switch to Desktop).
3. In the Deck's web browser, download `OpenFF3-Enhanced-1.1.6-linux-x64.tar.gz` from the GitHub release page.
4. Open your Downloads folder, right-click the file and choose Extract > Extract archive here.
5. Open the extracted folder and double-click `OpenFF3-Enhanced.desktop`. If the Deck asks whether to run or trust it, choose yes.
6. The first time, if the game asks where Final Fantasy III is, choose the game's folder, the one that contains FF3_Win32.exe. It is usually /home/deck/.local/share/Steam/steamapps/common/FINAL FANTASY III, or /run/media/mmcblk0p1/steamapps/common/FINAL FANTASY III if the game is on your SD card. (.local is a hidden folder: press Ctrl+H in the folder window to show it.) It remembers your choice.

**If double-clicking does not work**, start it from a terminal instead, the way earlier versions did: in the extracted folder, right-click an empty space and choose Open Terminal Here, then type `./openff3-enhanced.sh` and press Enter. (If it says permission denied, run `chmod +x openff3-enhanced.sh "OpenFF3 Enhanced"` once and try again.) Don't run the .dll file. Then carry on from step 6 above.

If it gives an error when downloading the HD textures, they can be downloaded manually from here: https://github.com/ausnick2001/OpenFF3-Enhanced/releases/tag/hd-textures then just copy and paste into your "mods" folder in the game directory (make sure you download and extract the update into the textures folder as well, saying yes when it asks you to overwrite the files).

To play from Game Mode: in Desktop Mode, open Steam, choose Games > Add a Non-Steam Game to My Library > Browse, set the file filter to All files, pick openff3-enhanced.sh and add it.

This build is experimental and has had little testing on the Deck, so if something goes wrong please report it on GitHub with your logs/ff3.log.





## 1.1.5 - OpenFF3 Enhanced (2026-12-10)

**Fixed**
- **Quest log on a touch screen:** there was no way to leave it by touch. The button prompts at the bottom can now be tapped or clicked, and a Back button sits in the bottom left corner. Without a controller on a touch screen the prompts show as buttons.

**Instructions**

**Windows**

Make sure you have Final Fantasy III 3D installed from either Steam or GOG (GOG is untested but should work). Download the zip below, unzip it anywhere, run `OpenFF3 Enhanced.exe` and play. If you already have 0.9.7 or later, the game offers this update itself; your saves and settings in `userdata` are kept.

**Android (experimental)**

Tested so far only on an AYN Thor and RG 406V, so expect rough edges. It is made for handhelds with buttons (or a pad connected), and now also works by touch on a single screen (see the Touch buttons setting). You need your own copy of Final Fantasy III (3D remake) from Steam or GOG, copied onto the device.

1. On the device, download `OpenFF3-Enhanced-1.1.5-android.apk` from the GitHub release page and tap it to install. Android will ask you to allow installs from your browser (or file manager) the first time, and because the app does not come from the Play Store it may also say it has not seen this app before: choose the option to install anyway (under "More details" if you do not see it).
2. Open OpenFF3 Enhanced. It asks for "All files access" (this keeps your saves, mods and game files safe across reinstalls). Allow it and open the game again.
3. If it says the game files were not found, choose "Yes, find them", pick your Final Fantasy III folder (the one that holds `files`, 'platforms' `sound`, the game .exe etc.) and wait for it to be copied. Or copy that folder yourself into `/sdcard/OpenFF3/FF3` (copying from Windows Explorer over a cable can take hours and skip files; `adb push` or the picker is faster and more reliable). If the copy is incomplete, the game now tells you which files are missing and offers to copy again. When the copy is done the game asks you to open it again.
4. The game then offers the HD textures: an Android version, smaller than the PC one (about 0.8 GB to download, 1.4 GB on the device). The game closes afterwards to switch them on; open it again.
5. The game keeps its settings, saves, logs and mods in `/sdcard/OpenFF3/app`. Updates are offered on the title screen, and Android asks you to confirm each one.
6. The opening movie: handhelds cannot play Steam's `opening.mkv` smoothly, so when you start a New Game the game asks whether you would like to watch it on YouTube instead. Choosing yes opens Youtube in your browser, then switching back starts the game.

**Steam Deck / Linux (experimental)**

1. In Game Mode, make sure Final Fantasy III (the 3D remake) is installed from Steam on your Deck.
2. Switch to Desktop Mode (Steam button > Power > Switch to Desktop).
3. In the Deck's web browser, download `OpenFF3-Enhanced-1.1.5-linux-x64.tar.gz` from the GitHub release page.
4. Open your Downloads folder, right-click the file and choose Extract > Extract archive here.
5. Open the extracted folder and double-click `OpenFF3-Enhanced.desktop`. If the Deck asks whether to run or trust it, choose yes.
6. The first time, if the game asks where Final Fantasy III is, choose the game's folder, the one that contains FF3_Win32.exe. It is usually /home/deck/.local/share/Steam/steamapps/common/FINAL FANTASY III, or /run/media/mmcblk0p1/steamapps/common/FINAL FANTASY III if the game is on your SD card. (.local is a hidden folder: press Ctrl+H in the folder window to show it.) It remembers your choice.

**If double-clicking does not work**, start it from a terminal instead, the way earlier versions did: in the extracted folder, right-click an empty space and choose Open Terminal Here, then type `./openff3-enhanced.sh` and press Enter. (If it says permission denied, run `chmod +x openff3-enhanced.sh "OpenFF3 Enhanced"` once and try again.) Don't run the .dll file. Then carry on from step 6 above.

If it gives an error when downloading the HD textures, they can be downloaded manually from here: https://github.com/ausnick2001/OpenFF3-Enhanced/releases/tag/hd-textures then just copy and paste into your "mods" folder in the game directory (make sure you download and extract the update into the textures folder as well, saying yes when it asks you to overwrite the files).

To play from Game Mode: in Desktop Mode, open Steam, choose Games > Add a Non-Steam Game to My Library > Browse, set the file filter to All files, pick openff3-enhanced.sh and add it.

This build is experimental and has had little testing on the Deck, so if something goes wrong please report it on GitHub with your logs/ff3.log.




## 1.1.4 - OpenFF3 Enhanced (2026-12-09)

**Added**
- **Android: touch support on a single screen.** A finger now works as a mouse click: the field Menu and Map buttons, the touch buttons in battle, the OpenFF3 menu, the quest log, the save file list and the mod list can all be tapped. It follows the Touch buttons setting (on by default); the two-screen handheld view is unchanged.
- **Android: a gear button at the top left** (title screen and out in the field, with Touch buttons on) opens the OpenFF3 menu.
- **OpenFF3 menu: the button prompts at the bottom (Select, Back, Bind) can be tapped or clicked**, so the menu can be used by touch or mouse alone.
- **Battle camera option** (Config > Text > Battle menus > Camera): Classic keeps the overhead command view; Behind (Vanilla) uses the game's own lower camera behind the party while you choose commands.

**Changed**
- **Android: the Menu and Map touch buttons are redrawn in high resolution**, so they are crisp instead of blurry.
- **Android: the game now fills the whole screen on a single screen** (no black strip or gesture bar at the bottom).
- **Battle, touch buttons on:** the help bar now starts to the right of the Back button, the foe name bar is only as wide as the name needs and sits clear of the All / Group / Player buttons, and the turn order bar sits below the help bar and the buttons.
- **Minimap:** with the touch Menu button showing, the minimap sits below it.
- **Turn order bar:** a monster stays on the bar until it has vanished, rather than dropping off as soon as its HP reaches 0.
- **Update window:** the scroll hints now sit at the top of the window.

**Fixed**
- **Android HD textures:** the thin black line beside the fir trees in the town of Ur is gone. The corrected texture is delivered with the app and put in place at start-up, so the update fixes existing installs.

**Instructions**

**Windows**

Make sure you have Final Fantasy III 3D installed from either Steam or GOG (GOG is untested but should work). Download the zip below, unzip it anywhere, run `OpenFF3 Enhanced.exe` and play. If you already have 0.9.7 or later, the game offers this update itself; your saves and settings in `userdata` are kept.

**Android (experimental)**

Tested so far only on an AYN Thor and RG 406V, so expect rough edges. It is made for handhelds with buttons (or a pad connected), and now also works by touch on a single screen (see the Touch buttons setting). You need your own copy of Final Fantasy III (3D remake) from Steam or GOG, copied onto the device.

1. On the device, download `OpenFF3-Enhanced-1.1.4-android.apk` from the GitHub release page and tap it to install. Android will ask you to allow installs from your browser (or file manager) the first time, and because the app does not come from the Play Store it may also say it has not seen this app before: choose the option to install anyway (under "More details" if you do not see it).
2. Open OpenFF3 Enhanced. It asks for "All files access" (this keeps your saves, mods and game files safe across reinstalls). Allow it and open the game again.
3. If it says the game files were not found, choose "Yes, find them", pick your Final Fantasy III folder (the one that holds `files`, 'platforms' `sound`, the game .exe etc.) and wait for it to be copied. Or copy that folder yourself into `/sdcard/OpenFF3/FF3` (copying from Windows Explorer over a cable can take hours and skip files; `adb push` or the picker is faster and more reliable). If the copy is incomplete, the game now tells you which files are missing and offers to copy again. When the copy is done the game asks you to open it again.
4. The game then offers the HD textures: an Android version, smaller than the PC one (about 0.8 GB to download, 1.4 GB on the device). The game closes afterwards to switch them on; open it again.
5. The game keeps its settings, saves, logs and mods in `/sdcard/OpenFF3/app`. Updates are offered on the title screen, and Android asks you to confirm each one.
6. The opening movie: handhelds cannot play Steam's `opening.mkv` smoothly, so when you start a New Game the game asks whether you would like to watch it on YouTube instead. Choosing yes opens Youtube in your browser, then switching back starts the game.

**Steam Deck / Linux (experimental)**

1. In Game Mode, make sure Final Fantasy III (the 3D remake) is installed from Steam on your Deck.
2. Switch to Desktop Mode (Steam button > Power > Switch to Desktop).
3. In the Deck's web browser, download `OpenFF3-Enhanced-1.1.4-linux-x64.tar.gz` from the GitHub release page.
4. Open your Downloads folder, right-click the file and choose Extract > Extract archive here.
5. Open the extracted folder and double-click `OpenFF3-Enhanced.desktop`. If the Deck asks whether to run or trust it, choose yes.
6. The first time, if the game asks where Final Fantasy III is, choose the game's folder, the one that contains FF3_Win32.exe. It is usually /home/deck/.local/share/Steam/steamapps/common/FINAL FANTASY III, or /run/media/mmcblk0p1/steamapps/common/FINAL FANTASY III if the game is on your SD card. (.local is a hidden folder: press Ctrl+H in the folder window to show it.) It remembers your choice.

**If double-clicking does not work**, start it from a terminal instead, the way earlier versions did: in the extracted folder, right-click an empty space and choose Open Terminal Here, then type `./openff3-enhanced.sh` and press Enter. (If it says permission denied, run `chmod +x openff3-enhanced.sh "OpenFF3 Enhanced"` once and try again.) Don't run the .dll file. Then carry on from step 6 above.

If it gives an error when downloading the HD textures, they can be downloaded manually from here: https://github.com/ausnick2001/OpenFF3-Enhanced/releases/tag/hd-textures then just copy and paste into your "mods" folder in the game directory (make sure you download and extract the update into the textures folder as well, saying yes when it asks you to overwrite the files).

To play from Game Mode: in Desktop Mode, open Steam, choose Games > Add a Non-Steam Game to My Library > Browse, set the file filter to All files, pick openff3-enhanced.sh and add it.

This build is experimental and has had little testing on the Deck, so if something goes wrong please report it on GitHub with your logs/ff3.log.



## 1.1.3 - OpenFF3 Enhanced (2026-12-08)

**Changed**
- **Shops:** pressing Circle on the Buy or Sell list now takes you up to the Buy / Sell / Exit row (the same way you back out of the Equipment menu), so you can move across and pick the other one. L and R still switch between Buy and Sell directly.
- **Android:** backing out of the game folder picker now says "No folder was picked" instead of "Game files not found".

**Fixed**
- **Quest log:** long quest names no longer overlap the tick box, and the full details text no longer runs into the button prompts at the bottom.

**Instructions**

**Windows**

Make sure you have Final Fantasy III 3D installed from either Steam or GOG (GOG is untested but should work). Download the zip below, unzip it anywhere, run `OpenFF3 Enhanced.exe` and play. If you already have 0.9.7 or later, the game offers this update itself; your saves and settings in `userdata` are kept.

**Android (experimental)**

Tested so far only on an AYN Thor and RG 406V, so expect rough edges. Apart from the row of buttons on the lower screen of a two-screen handheld there is no touch control support: it is made for handhelds with buttons (or a pad connected). You need your own copy of Final Fantasy III (3D remake) from Steam or GOG, copied onto the device.

1. On the device, download `OpenFF3-Enhanced-1.1.3-android.apk` from the GitHub release page and tap it to install. Android will ask you to allow installs from your browser (or file manager) the first time, and because the app does not come from the Play Store it may also say it has not seen this app before: choose the option to install anyway (under "More details" if you do not see it).
2. Open OpenFF3 Enhanced. It asks for "All files access" (this keeps your saves, mods and game files safe across reinstalls). Allow it and open the game again.
3. If it says the game files were not found, choose "Yes, find them", pick your Final Fantasy III folder (the one that holds `files`, 'platforms' `sound`, the game .exe etc.) and wait for it to be copied. Or copy that folder yourself into `/sdcard/OpenFF3/FF3` (copying from Windows Explorer over a cable can take hours and skip files; `adb push` or the picker is faster and more reliable). If the copy is incomplete, the game now tells you which files are missing and offers to copy again. When the copy is done the game asks you to open it again.
4. The game then offers the HD textures: an Android version, smaller than the PC one (about 0.8 GB to download, 1.4 GB on the device). The game closes afterwards to switch them on; open it again.
5. The game keeps its settings, saves, logs and mods in `/sdcard/OpenFF3/app`. Updates are offered on the title screen, and Android asks you to confirm each one.
6. The opening movie: handhelds cannot play Steam's `opening.mkv` smoothly, so when you start a New Game the game asks whether you would like to watch it on YouTube instead. Choosing yes opens Youtube in your browser, then switching back starts the game.

**Steam Deck / Linux (experimental)**

1. In Game Mode, make sure Final Fantasy III (the 3D remake) is installed from Steam on your Deck.
2. Switch to Desktop Mode (Steam button > Power > Switch to Desktop).
3. In the Deck's web browser, download `OpenFF3-Enhanced-1.1.3-linux-x64.tar.gz` from the GitHub release page.
4. Open your Downloads folder, right-click the file and choose Extract > Extract archive here.
5. Open the extracted folder and double-click `OpenFF3-Enhanced.desktop`. If the Deck asks whether to run or trust it, choose yes.
6. The first time, if the game asks where Final Fantasy III is, choose the game's folder, the one that contains FF3_Win32.exe. It is usually /home/deck/.local/share/Steam/steamapps/common/FINAL FANTASY III, or /run/media/mmcblk0p1/steamapps/common/FINAL FANTASY III if the game is on your SD card. (.local is a hidden folder: press Ctrl+H in the folder window to show it.) It remembers your choice.

**If double-clicking does not work**, start it from a terminal instead, the way earlier versions did: in the extracted folder, right-click an empty space and choose Open Terminal Here, then type `./openff3-enhanced.sh` and press Enter. (If it says permission denied, run `chmod +x openff3-enhanced.sh "OpenFF3 Enhanced"` once and try again.) Don't run the .dll file. Then carry on from step 6 above.

If it gives an error when downloading the HD textures, they can be downloaded manually from here: https://github.com/ausnick2001/OpenFF3-Enhanced/releases/tag/hd-textures then just copy and paste into your "mods" folder in the game directory (make sure you download and extract the update into the textures folder as well, saying yes when it asks you to overwrite the files).

To play from Game Mode: in Desktop Mode, open Steam, choose Games > Add a Non-Steam Game to My Library > Browse, set the file filter to All files, pick openff3-enhanced.sh and add it.

This build is experimental and has had little testing on the Deck, so if something goes wrong please report it on GitHub with your logs/ff3.log.


## 1.1.2 - OpenFF3 Enhanced (2026-12-08)

**Added**
- **SIDEQUEST LOG IS NOW HERE** (pause menu > Quest log, shown once you are in a game): follows the optional side quests started by the letters from Topapa, Takka, Sara, Cid, the Four Old Men and Alus. Also tracks the optional bosses. The sidequest flags have been deduced from the game's code so there should be no more guesswork over what triggers each letter to be available! You can choose what level of spoilers you would like by pressing triangle/Enter (from just the next steps, all the way to a full quest description, what happens and how to finish the quest). Also shows the Bestiary, enemies beaten and treasure chests found.
- **More save files:** Save and Load now begin with a list of five save files to choose from (similar to memory card slots from the ps1/ps2 era), each with the game's usual three slots and its own autosave (so 15 saves in all). File 1 is your existing `save.bin`, untouched; files 2 to 5 are new (`file2-save.bin` to `file5-save.bin` in the saves folder). The file you pick stays current, so Continue and the autosave follow it. If only one file holds saves, Load goes straight to the usual three slots.

**Changed**
- **Update window:** when the release notes are longer than the window, it now shows how to scroll them (L and R on a pad, drawn as your own buttons; mouse wheel, Page Up / Down or Q / E on a keyboard).

**Fixed**
- **Android: copying the game files could pick the wrong folder or leave an incomplete copy.** The copier now chooses the folder with the most game files, skips unfinished and trashed files, writes a copy report to `logs/copy-report.txt`, and says clearly which files are still missing.

**Instructions**

**Windows**

Make sure you have Final Fantasy III 3D installed from either Steam or GOG (GOG is untested but should work). Download the zip below, unzip it anywhere, run `OpenFF3 Enhanced.exe` and play. If you already have 0.9.7 or later, the game offers this update itself; your saves and settings in `userdata` are kept.

**Android (experimental)**

Tested so far only on an AYN Thor and RG 406V, so expect rough edges. Apart from the row of buttons on the lower screen of a two-screen handheld there is no touch control support: it is made for handhelds with buttons (or a pad connected). You need your own copy of Final Fantasy III (3D remake) from Steam or GOG, copied onto the device.

1. On the device, download `OpenFF3-Enhanced-1.1.2-android.apk` from the GitHub release page and tap it to install. Android will ask you to allow installs from your browser (or file manager) the first time, and because the app does not come from the Play Store it may also say it has not seen this app before: choose the option to install anyway (under "More details" if you do not see it).
2. Open OpenFF3 Enhanced. It asks for "All files access" (this keeps your saves, mods and game files safe across reinstalls). Allow it and open the game again.
3. If it says the game files were not found, choose "Yes, find them", pick your Final Fantasy III folder (the one that holds `files`, 'platforms' `sound`, the game .exe etc.) and wait for it to be copied. Or copy that folder yourself into `/sdcard/OpenFF3/FF3` (copying from Windows Explorer over a cable can take hours and skip files; `adb push` or the picker is faster and more reliable). If the copy is incomplete, the game now tells you which files are missing and offers to copy again. When the copy is done the game asks you to open it again.
4. The game then offers the HD textures: an Android version, smaller than the PC one (about 0.8 GB to download, 1.4 GB on the device). The game closes afterwards to switch them on; open it again.
5. The game keeps its settings, saves, logs and mods in `/sdcard/OpenFF3/app`. Updates are offered on the title screen, and Android asks you to confirm each one.
6. The opening movie: handhelds cannot play Steam's `opening.mkv` smoothly, so when you start a New Game the game asks whether you would like to watch it on YouTube instead. Choosing yes opens Youtube in your browser, then switching back starts the game.

**Steam Deck / Linux (experimental)**

1. In Game Mode, make sure Final Fantasy III (the 3D remake) is installed from Steam on your Deck.
2. Switch to Desktop Mode (Steam button > Power > Switch to Desktop).
3. In the Deck's web browser, download `OpenFF3-Enhanced-1.1.2-linux-x64.tar.gz` from the GitHub release page.
4. Open your Downloads folder, right-click the file and choose Extract > Extract archive here.
5. Open the extracted folder and double-click `OpenFF3-Enhanced.desktop`. If the Deck asks whether to run or trust it, choose yes.
6. The first time, if the game asks where Final Fantasy III is, choose the game's folder, the one that contains FF3_Win32.exe. It is usually /home/deck/.local/share/Steam/steamapps/common/FINAL FANTASY III, or /run/media/mmcblk0p1/steamapps/common/FINAL FANTASY III if the game is on your SD card. (.local is a hidden folder: press Ctrl+H in the folder window to show it.) It remembers your choice.

**If double-clicking does not work**, start it from a terminal instead, the way earlier versions did: in the extracted folder, right-click an empty space and choose Open Terminal Here, then type `./openff3-enhanced.sh` and press Enter. (If it says permission denied, run `chmod +x openff3-enhanced.sh "OpenFF3 Enhanced"` once and try again.) Don't run the .dll file. Then carry on from step 6 above.

If it gives an error when downloading the HD textures, they can be downloaded manually from here: https://github.com/ausnick2001/OpenFF3-Enhanced/releases/tag/hd-textures then just copy and paste into your "mods" folder in the game directory (make sure you download and extract the update into the textures folder as well, saying yes when it asks you to overwrite the files).

To play from Game Mode: in Desktop Mode, open Steam, choose Games > Add a Non-Steam Game to My Library > Browse, set the file filter to All files, pick openff3-enhanced.sh and add it.

This build is experimental and has had little testing on the Deck, so if something goes wrong please report it on GitHub with your logs/ff3.log.

## 1.1.1 - OpenFF3 Enhanced (2026-12-07)

**Added**
- **Android: the game checks your copy of the game files before it starts.** If files the Steam release has are missing (an incomplete copy), it now says so up front and offers to find the folder and copy it again, or to play anyway.

**Fixed**
- **Crash at the start of a new game on Android (falling through the hole).** It happened when the copy of the game files was incomplete and a text file the game needs was missing. The game now checks for this at start-up, and a line of text that is missing from the files is skipped (and noted in the log) instead of crashing the game.
- **The battle command screen on the lower screen of a two-screen handheld** no longer overlaps when the party has fewer than four heroes.

**Instructions**

**Windows**

Make sure you have Final Fantasy III 3D installed from either Steam or GOG (GOG is untested but should work). Download the zip below, unzip it anywhere, run `OpenFF3 Enhanced.exe` and play. If you already have 0.9.7 or later, the game offers this update itself; your saves and settings in `userdata` are kept.

**Android (experimental)**

Tested so far only on an AYN Thor and RG 406V, so expect rough edges. Apart from the row of buttons on the lower screen of a two-screen handheld there is no touch control support: it is made for handhelds with buttons (or a pad connected). You need your own copy of Final Fantasy III (3D remake) from Steam or GOG, copied onto the device.

1. On the device, download `OpenFF3-Enhanced-1.1.1-android.apk` from the GitHub release page and tap it to install. Android will ask you to allow installs from your browser (or file manager) the first time, and because the app does not come from the Play Store it may also say it has not seen this app before: choose the option to install anyway (under "More details" if you do not see it).
2. Open OpenFF3 Enhanced. It asks for "All files access" (this keeps your saves, mods and game files safe across reinstalls). Allow it and open the game again.
3. If it says the game files were not found, choose "Yes, find them", pick your Final Fantasy III folder (the one that holds `files`, 'platforms' `sound`, the game .exe etc.) and wait for it to be copied. Or copy that folder yourself into `/sdcard/OpenFF3/FF3` (copying from Windows Explorer over a cable can take hours and skip files; `adb push` or the picker is faster and more reliable). If the copy is incomplete, the game now tells you which files are missing and offers to copy again. When the copy is done the game asks you to open it again.
4. The game then offers the HD textures: an Android version, smaller than the PC one (about 0.8 GB to download, 1.4 GB on the device). The game closes afterwards to switch them on; open it again.
5. The game keeps its settings, saves, logs and mods in `/sdcard/OpenFF3/app`. Updates are offered on the title screen, and Android asks you to confirm each one.
6. The opening movie: handhelds cannot play Steam's `opening.mkv` smoothly, so when you start a New Game the game asks whether you would like to watch it on YouTube instead. Choosing yes opens Youtube in your browser, then switching back starts the game.

**Steam Deck / Linux (experimental)**

1. In Game Mode, make sure Final Fantasy III (the 3D remake) is installed from Steam on your Deck.
2. Switch to Desktop Mode (Steam button > Power > Switch to Desktop).
3. In the Deck's web browser, download `OpenFF3-Enhanced-1.1.1-linux-x64.tar.gz` from the GitHub release page.
4. Open your Downloads folder, right-click the file and choose Extract > Extract archive here.
5. Open the extracted folder and double-click `OpenFF3-Enhanced.desktop`. If the Deck asks whether to run or trust it, choose yes.
6. The first time, if the game asks where Final Fantasy III is, choose the game's folder, the one that contains FF3_Win32.exe. It is usually /home/deck/.local/share/Steam/steamapps/common/FINAL FANTASY III, or /run/media/mmcblk0p1/steamapps/common/FINAL FANTASY III if the game is on your SD card. (.local is a hidden folder: press Ctrl+H in the folder window to show it.) It remembers your choice.

**If double-clicking does not work**, start it from a terminal instead, the way earlier versions did: in the extracted folder, right-click an empty space and choose Open Terminal Here, then type `./openff3-enhanced.sh` and press Enter. (If it says permission denied, run `chmod +x openff3-enhanced.sh "OpenFF3 Enhanced"` once and try again.) Don't run the .dll file. Then carry on from step 6 above.

If it gives an error when downloading the HD textures, they can be downloaded manually from here: https://github.com/ausnick2001/OpenFF3-Enhanced/releases/tag/hd-textures then just copy and paste into your "mods" folder in the game directory (make sure you download and extract the update into the textures folder as well, saying yes when it asks you to overwrite the files).

To play from Game Mode: in Desktop Mode, open Steam, choose Games > Add a Non-Steam Game to My Library > Browse, set the file filter to All files, pick openff3-enhanced.sh and add it.

This build is experimental and has had little testing on the Deck, so if something goes wrong please report it on GitHub with your logs/ff3.log.

## 1.1.0 - OpenFF3 Enhanced (2026-12-06)

**Added**
- **Android (experimental).** An Android version, `OpenFF3-Enhanced-1.1.0-android.apk`, made for handhelds with buttons. It has the HD textures (a smaller Android version of the pack), the minimap, the mod list and updates from GitHub. On a handheld with two screens (tested on the AYN Thor) the lower screen shows the party, the minimap and the battle menus, with a row of buttons you can tap: Menu, Save, Reset, Speed, Encounters and the OpenFF3 Menu. Apart from that row there are no touch controls. The game picks one or two screens by itself (a device with a single screen just shows the game as usual); to change it, open the OpenFF3 Menu, then Settings, then Second screen (Auto, Single screen or Dual screen). See the instructions below.
- **A warning when game files are missing.** If the game asks for several files that the Steam release has and your copy does not (an incomplete copy, most often on Android), it now says so over the title and what to do about it. It only alerts when the game actually asks for a missing file, so files the game never reads cannot set it off.
- **Support for more aspect ratios:** the game now, in addition to ultrawide support, now supports other resolutions such as 4:3 to be more compatible with various android devices.
- **Libra shows the enemy's HP.** Once you have cast Libra on an enemy, its HP is shown whenever you target it: after its name on the bar across the top (with Reduce clutter in battle on), and on its row of the target list on the lower screen of a two-screen handheld.

**Changed**
- The enemies' tiles on the turn order bar are now the same blue as the menus instead of purple.
- The short description bar across the top of a battle is now centred and no longer sits under the first tile of the turn order bar.

**Instructions**

**Windows**

Make sure you have Final Fantasy III 3D installed from either Steam or GOG (GOG is untested but should work). Download the zip below, unzip it anywhere, run `OpenFF3 Enhanced.exe` and play. If you already have 0.9.7 or later, the game offers this update itself; your saves and settings in `userdata` are kept.

**Android (experimental)**

Tested so far only on an AYN Thor and RG 406V, so expect rough edges. Apart from the row of buttons on the lower screen of a two-screen handheld there is no touch control support: it is made for handhelds with buttons (or a pad connected). You need your own copy of Final Fantasy III (3D remake) from Steam or GOG, copied onto the device.

1. On the device, download `OpenFF3-Enhanced-1.1.0-android.apk` from the GitHub release page and tap it to install. Android will ask you to allow installs from your browser (or file manager) the first time, and because the app does not come from the Play Store it may also say it has not seen this app before: choose the option to install anyway (under "More details" if you do not see it).
2. Open OpenFF3 Enhanced. It asks for "All files access" (this keeps your saves, mods and game files safe across reinstalls). Allow it and open the game again.
3. If it says the game files were not found, choose "Yes, find them", pick your Final Fantasy III folder (the one that holds `files`, 'platforms' `sound`, the game .exe etc.) and wait for it to be copied. Or copy that folder yourself into `/sdcard/OpenFF3/FF3`. When the copy is done the game asks you to open it again.
4. The game then offers the HD textures: an Android version, smaller than the PC one (about 0.8 GB to download, 1.4 GB on the device). The game closes afterwards to switch them on; open it again.
5. The game keeps its settings, saves, logs and mods in `/sdcard/OpenFF3/app`. Updates are offered on the title screen, and Android asks you to confirm each one.
6. The opening movie: handhelds cannot play Steam's `opening.mkv` smoothly, so when you start a New Game the game asks whether you would like to watch it on YouTube instead. Choosing yes opens Youtube in your browser, then switching back starts the game.

**Steam Deck / Linux (experimental)**

1. In Game Mode, make sure Final Fantasy III (the 3D remake) is installed from Steam on your Deck.
2. Switch to Desktop Mode (Steam button > Power > Switch to Desktop).
3. In the Deck's web browser, download `OpenFF3-Enhanced-1.1.0-linux-x64.tar.gz` from the GitHub release page.
4. Open your Downloads folder, right-click the file and choose Extract > Extract archive here.
5. Open the extracted folder and double-click `OpenFF3-Enhanced.desktop`. If the Deck asks whether to run or trust it, choose yes.
6. The first time, if the game asks where Final Fantasy III is, choose the game's folder, the one that contains FF3_Win32.exe. It is usually /home/deck/.local/share/Steam/steamapps/common/FINAL FANTASY III, or /run/media/mmcblk0p1/steamapps/common/FINAL FANTASY III if the game is on your SD card. (.local is a hidden folder: press Ctrl+H in the folder window to show it.) It remembers your choice.

**If double-clicking does not work**, start it from a terminal instead, the way earlier versions did: in the extracted folder, right-click an empty space and choose Open Terminal Here, then type `./openff3-enhanced.sh` and press Enter. (If it says permission denied, run `chmod +x openff3-enhanced.sh "OpenFF3 Enhanced"` once and try again.) Don't run the .dll file. Then carry on from step 6 above.

If it gives an error when downloading the HD textures, they can be downloaded manually from here: https://github.com/ausnick2001/OpenFF3-Enhanced/releases/tag/hd-textures then just copy and paste into your "mods" folder in the game directory (make sure you download and extract the update into the textures folder as well, saying yes when it asks you to overwrite the files).

To play from Game Mode: in Desktop Mode, open Steam, choose Games > Add a Non-Steam Game to My Library > Browse, set the file filter to All files, pick openff3-enhanced.sh and add it.

This build is experimental and has had little testing on the Deck, so if something goes wrong please report it on GitHub with your logs/ff3.log.

## 1.0.4 - OpenFF3 Enhanced (2026-12-04)

**Fixed**
- **Crash when leaving the airship, and vehicles in the wrong place, after importing a Steam save.** A late-game Steam save copied in as `SAVE.BIN` could come out with its vehicles scattered (the Invincible hundreds of thousands of units off the map, the ship and the Nautilus missing, a "!" over the hero wherever they walked), and leaving the Invincible then closed the game. The importer now copies the vehicles exactly. **If this happened to you:** close the game, delete `save.bin` in `userdata\saves`, copy `save.steam-backup.bin` to `SAVE.BIN` in the same folder and start the game again (progress made since the first import is not carried over). (Issue #18.)
- A vehicle saved off the map can no longer close the game when you leave the ship: the hero is put back where they stood before, or in the middle of the map.

**Changed**
- The download now includes an empty `userdata\saves` folder, so you can copy your saves in (including a Steam `SAVE.BIN`) before you ever start the game.

## 1.0.3 - OpenFF3 Enhanced (2026-12-01)

**Added**
- **Keyboard configuration.** The keyboard can now be rebound, just like the controller: Settings > Keyboard configuration. Each function can have up to three keys. Left / Right picks which of the three keys you are setting, Enter on a row then a key sets it, Delete clears it, and a Reset row puts the defaults back. A key already used by another button is taken from it, so nothing ever does two jobs; Esc, the Alt and Windows keys, F9, F12 and Print Screen are kept for the game. The button hints in the menus and in the game's text follow your keys. The choices are saved in `userdata\settings.json` and the defaults are the keys the game has always used.
- **Button prompts follow what you are using.** Previously, with Settings > Button icons on Auto, the game would display controller buttons if a controller was plugged in, even if you were using the keyboard. It now goes off whatever was used last, regardless of if a controller is plugged in or not.
- The Auto battle prompt in battle now shows the keyboard key (F, or the one you chose) instead of the controller's R3 when you are on the keyboard.

**Instructions**

**Windows**

Make sure you have Final Fantasy III 3D installed from either Steam or GOG (GOG is untested but should work). Download the zip below, unzip it anywhere, run `OpenFF3 Enhanced.exe` and play. If you already have 0.9.7 or later, the game offers this update itself; your saves and settings in `userdata` are kept.

**Steam Deck / Linux (experimental)**

1. In Game Mode, make sure Final Fantasy III (the 3D remake) is installed from Steam on your Deck.
2. Switch to Desktop Mode (Steam button > Power > Switch to Desktop).
3. In the Deck's web browser, download `OpenFF3-Enhanced-1.0.3-linux-x64.tar.gz` from the GitHub release page.
4. Open your Downloads folder, right-click the file and choose Extract > Extract archive here.
5. Open the extracted folder and double-click `OpenFF3-Enhanced.desktop`. If the Deck asks whether to run or trust it, choose yes.
6. The first time, if the game asks where Final Fantasy III is, choose the game's folder, the one that contains FF3_Win32.exe. It is usually /home/deck/.local/share/Steam/steamapps/common/FINAL FANTASY III, or /run/media/mmcblk0p1/steamapps/common/FINAL FANTASY III if the game is on your SD card. (.local is a hidden folder: press Ctrl+H in the folder window to show it.) It remembers your choice.

**If double-clicking does not work**, start it from a terminal instead, the way earlier versions did: in the extracted folder, right-click an empty space and choose Open Terminal Here, then type `./openff3-enhanced.sh` and press Enter. (If it says permission denied, run `chmod +x openff3-enhanced.sh "OpenFF3 Enhanced"` once and try again.) Don't run the .dll file. Then carry on from step 6 above.

If it gives an error when downloading the HD textures, they can be downloaded manually from here: https://github.com/ausnick2001/OpenFF3-Enhanced/releases/tag/hd-textures then just copy and paste into your "mods" folder in the game directory (make sure you download and extract the update into the textures folder as well, saying yes when it asks you to overwrite the files).

To play from Game Mode: in Desktop Mode, open Steam, choose Games > Add a Non-Steam Game to My Library > Browse, set the file filter to All files, pick openff3-enhanced.sh and add it.

This build is experimental and has had little testing on the Deck, so if something goes wrong please report it on GitHub with your logs/ff3.log.

## 1.0.2 - OpenFF3 Enhanced (2026-11-30)

**Added**
- Steam Deck / Linux: the download now holds `OpenFF3-Enhanced.desktop`, a launcher you can double-click in Desktop Mode instead of opening a terminal and typing `./openff3-enhanced.sh`. It is new and has had little testing, so the terminal way below still works.

**Changed**
- Steam Deck / Linux: a game on the SD card (or another drive Steam can see) is now found without asking, and when the game's folder does have to be chosen by hand the window names the usual Deck folders and reminds you that `.local` is hidden (Ctrl+H shows it).

**Fixed**
- The Gambits picker (the list of conditions and actions): pressing Up on the first entry now takes you to the last entry on the last page, and Down on the last entry to the first, instead of landing on the bottom row of the first page.
- Battle menu, the weapons screen reached from the Items list (R. Hand / L. Hand): the pointing hand covered the first letters of the weapon's name whenever the battle menu size was below 100%. It now stands left of the name at every size.
- Steam Deck and other Linux systems: the in-game HD texture download stopped with a "not enough room" message even when the disk had plenty of space. The check was measuring the system partition instead of the disk the game and its mods folder are on. It now checks the right folders, and the numbers it sees are written to the log. If the download still fails, please report it on GitHub with your logs/ff3.log; the manual install in the instructions below always works.

**Instructions**

**Windows**

Make sure you have Final Fantasy III 3D installed from either Steam or GOG (GOG is untested but should work). Download the zip below, unzip it anywhere, run `OpenFF3 Enhanced.exe` and play. If you already have 0.9.7 or later, the game offers this update itself; your saves and settings in `userdata` are kept.

**Steam Deck / Linux (experimental)**

1. In Game Mode, make sure Final Fantasy III (the 3D remake) is installed from Steam on your Deck.
2. Switch to Desktop Mode (Steam button > Power > Switch to Desktop).
3. In the Deck's web browser, download `OpenFF3-Enhanced-1.0.2-linux-x64.tar.gz` from the GitHub release page.
4. Open your Downloads folder, right-click the file and choose Extract > Extract archive here.
5. Open the extracted folder and double-click `OpenFF3-Enhanced.desktop`. If the Deck asks whether to run or trust it, choose yes.
6. The first time, if the game asks where Final Fantasy III is, choose the game's folder, the one that contains FF3_Win32.exe. It is usually /home/deck/.local/share/Steam/steamapps/common/FINAL FANTASY III, or /run/media/mmcblk0p1/steamapps/common/FINAL FANTASY III if the game is on your SD card. (.local is a hidden folder: press Ctrl+H in the folder window to show it.) It remembers your choice.

**If double-clicking does not work**, start it from a terminal instead, the way earlier versions did: in the extracted folder, right-click an empty space and choose Open Terminal Here, then type `./openff3-enhanced.sh` and press Enter. (If it says permission denied, run `chmod +x openff3-enhanced.sh "OpenFF3 Enhanced"` once and try again.) Don't run the .dll file. Then carry on from step 6 above.

If it gives an error when downloading the HD textures, they can be downloaded manually from here: https://github.com/ausnick2001/OpenFF3-Enhanced/releases/tag/hd-textures then just copy and paste into your "mods" folder in the game directory (make sure you download and extract the update into the textures folder as well, saying yes when it asks you to overwrite the files).

To play from Game Mode: in Desktop Mode, open Steam, choose Games > Add a Non-Steam Game to My Library > Browse, set the file filter to All files, pick openff3-enhanced.sh and add it.

This build is experimental and has had little testing on the Deck, so if something goes wrong please report it on GitHub with your logs/ff3.log.

## 1.0.1 - OpenFF3 Enhanced (2026-11-30)

**Added**
- **Ultrawide and other wide screens.** On a window or monitor wider than 16:9 (21:9, 32:9 and so on) the picture is no longer stretched sideways. The 3D world is now widened instead, so more of it shows at the sides as it did in the original game, while the menus, text, battle menus, turn order bar and the pause menu stay in a centred 16:9 area at the same size they have on a 16:9 screen, with the sides of a dimmed screen dimmed too. 16:9 and narrower windows look exactly as before. 2560 x 1080 and 3440 x 1440 are in the pause menu's window size list (the list only offers sizes that fit your desktop). `--stretch` brings back the old stretched picture. Thanks to [kolomeets80](https://github.com/kolomeets80) for the report (#16).

**Fixed**
- The pause menu's steppers (the values with an arrow at each end, on every page of the menu) could not be stepped down with the mouse: a click on the left arrow stepped the value up like the right one. The left arrow now steps down and the right arrow up.
- The pause menu's Window size row, greyed out in Borderless full screen, showed the saved window size (1920 x 1080 by default) rather than the size the game was drawing at. It now shows your desktop's size while the window is borderless. Reported by a Linux player on a 3440 x 1440 monitor.

**Instructions**

**Windows**

Make sure you have Final Fantasy III 3D installed from either Steam or GOG (GOG is untested but should work). Download the zip below, unzip it anywhere, run `OpenFF3 Enhanced.exe` and play. If you already have 0.9.7 or later, the game offers this update itself; your saves and settings in `userdata` are kept.

**Steam Deck / Linux (experimental)**

1. In Game Mode, make sure Final Fantasy III (the 3D remake) is installed from Steam on your Deck.
2. Switch to Desktop Mode (Steam button > Power > Switch to Desktop).
3. In the Deck's web browser, download `OpenFF3-Enhanced-1.0.1-linux-x64.tar.gz` from the GitHub release page.
4. Open your Downloads folder, right-click the file and choose Extract > Extract archive here.
5. Open the extracted folder, right-click an empty space and choose Open Terminal Here.
6. Type `./openff3-enhanced.sh` and press Enter. (If it says permission denied, run `chmod +x openff3-enhanced.sh "OpenFF3 Enhanced"` once and try again.) Don't run the .dll file.
7. The first time, if the game asks where Final Fantasy III is, choose the game's folder, the one that contains FF3_Win32.exe. It is usually /home/deck/.local/share/Steam/steamapps/common/FINAL FANTASY III (or the same path on your SD card). It remembers your choice.
8. If it gives an error when downloading the HD textures, they can be downloaded manually from here: https://github.com/ausnick2001/OpenFF3-Enhanced/releases/tag/hd-textures then just copy and paste into your "mods" folder in the game directory (make sure you download and extract the update into the textures folder as well, saying yes when it asks you to overwrite the files).

To play from Game Mode: in Desktop Mode, open Steam, choose Games > Add a Non-Steam Game to My Library > Browse, set the file filter to All files, pick openff3-enhanced.sh and add it.

This build is experimental and has had little testing on the Deck, so if something goes wrong please report it on GitHub with your logs/ff3.log.

## 1.0.0 - OpenFF3 Enhanced (2026-11-30)

**Added**
- **Health bars** (Text and Menus > Battle menus > Health bars): a bar for each hero's health on the battle party panel, beside the numbers. Off, Short bar (under the numbers), Full row (the whole row fills from the left as health drops) or Long bar (a thin line along the bottom of the row). The bar is green while the hero is well, amber at half or less, red at a quarter or less. Short bar by default. A Colour scheme row under it (greyed out while the bars are off) picks the greens: Forest (the default), Emerald, Mint, Lime, Teal or Jade, each with a deeper shade at full health. Numbers take the bar's colours. The HP numbers on the party panel are a little smaller than the game's in every setting, including with health bars off.
- **Weakness indicator** (Text and Menus > Damage popups > Weakness, off by default): shows when a hit lands on an enemy's weak point or is resisted. On: orange numbers with a higher bounce for a weakness, steel blue with a lower bounce for a resisted hit. Numbers only: just the colours. Bounce only: just the bounce. The number's size does not change.

**Changed**
- The minimap's Area uncovered setting now runs from 50% to 150%, and 100% (the default) is what used to be 200%, which was the setting most people wanted. The setting starts again at 100%.
- The main menu's Equipment screen: resting the hand on a weapon or armour slot now shows what it could take in the list below straight away (before, the list stayed blank until the slot was pressed).
- The battle magic and item lists: the top row's text and icons sat a little high in its box and the bottom row's a little low (the panel's border covers the edges of those rows); they now sit in the middle of the visible row. The spell level number also sits closer to its "LV." lettering.
- The inn's "Rest here?" box is much smaller: the panel now fits its question and the Yes / No choices instead of leaving most of the box empty, the text is a little smaller, and the Gil box in the corner is cut down to the width of the number.
- After you change a hero's job you now go straight to that hero's Equipment screen instead of back to the job list. A job change takes off everything the hero was wearing, so this makes it obvious and quick to dress them again (Back from there returns to the main menu).
- On the main menu's Equipment screen, L and R now change the hero from the top row (Equipment / Remove / Remove All) too, not only while choosing a slot.

**Fixed**
- Princess Sara's mouth was a different colour from the rest of her face, giving a visible rectangle. The HD textures pack now updates itself at start-up when a newer revision is out: only the few changed files are downloaded (a few KB), checked and copied over the installed pack, with nothing to do and nothing shown. This is how later small texture fixes will arrive.
- The turn order bar now shows a monster that acts more than once a turn, as most bosses do, for each of its turns.
- Turn by turn battles: a hero who has fallen no longer stays on the turn order bar, and no longer gets a command menu that does nothing when revived. A hero who falls before their turn loses that turn, even if revived later in the same round; one who is down at the start of a round and revived acts from the next round.
- Battle: choosing a target for a spell or attack that hits everyone (all the party, or all the foes) put an extra pointing hand at the top of the screen with nothing to point at. It stood on the All button's place, and that button is not drawn when the menu's Touch buttons setting is off. The hand is now hidden then; the hands on the heroes or foes themselves still show who is aimed at. The same goes for the Group button.
- The turn order bar sat under the buttons along the top of the target screen (All, Player / Enemy) when the menu's Touch buttons setting is on. The bar now starts below them in that case, at any battle menu size.
- At 60 fps on the world map with Speed up on (or on the zoom into a random encounter), patches of the ground near the corners of the screen jumped out of place for a frame, with a dark seam along their edges, and trees flickered. The same cause made the bridge and the water in Canaan flicker and judder. When the camera crossed more than a quarter of the screen in one step, the smoothing took each piece of the ground for a different piece and drew it a half step out of step with its neighbours. A piece is now matched with its own after allowing for the camera's movement.
- At 60 fps, a small ice ball flashed up for one frame at the very end of Blizzard. The smoothing blended the spell's last step, in which the ice shrinks to nothing, into a half-size ball the game never draws. A small model that shrinks to nothing (or grows from nothing) between two steps is now drawn as the game draws it, without blending. Spell effects were checked at 30 and 60 fps.
- Gambits: the action list now follows the hero's job. Job commands such as Steal, Jump, Check and Cover can be chosen (Steal for the Thief), and Guard is only offered to a hero who has it.
- On the world map, setting the hero to run (the Run setting, or holding B) drew him running in apparent slow motion - they only ever moved at walking pace. The restriction to walking pace is deliberate as being able to run on the world map allows clipping through walls. The character is now always drawn walking on the world map.
- The shop screens: the right-hand panel's equipment icons are a little smaller (about 10%) so they no longer crowd each other, and in the magic shop the white orb beside each spell is smaller and sits in the middle of its row, with the spell name nudged down to match.
- The main menu's Equipment screen: the pointer covered the weapon / armour icon; the names now start a little further right and the pointer sits a little further left.
- The small equipment, element and status icons used in menus and shops (the weapon/armour type icons and the like) are now drawn from a 4x upscaled picture that comes with the game, so they are smoother beside the HD portraits.
- The title screen hint reads "Esc / press Start: settings".
- At 60 fps, small objects (pots, barrels, crates) and small details on walls and ledges could judder, appear twice or flick in and out of view while the camera moved quickly: zooming in and out in towns and dungeons, or running at a high speed. The smoothing between game steps matched some of them with the wrong neighbouring object. Each object is now matched with its own, taking the camera's own movement into account.
- The minimap could stop filling in as you walked in a large dungeon: once you were a long way from where you entered the floor, only tiny specks of it were drawn and a staircase or other way out was not marked, until the save was reloaded. The map now keeps filling in around the party wherever it goes.
- The Learn screen's spell orbs are a little smaller and sit in the middle of their rows, as in the magic shop.
- The turn order bar numbered the monsters by their place in the monster party, so E1 was often not the one at the top. They are now numbered from the top of the screen down: E1 is the highest, then E2, and so on.
- The border of the help bar at the top of the battle screen (and the foe name box) broke in a spot at the smaller battle menu sizes (85% and below). Its frame pieces overlapped more than they do at full size; they now overlap as they do at 100%.

**Instructions**

**Windows**

Make sure you have Final Fantasy III 3D installed from either Steam or GOG (GOG is untested but should work). Download the zip below, unzip it anywhere, run `OpenFF3 Enhanced.exe` and play. If you already have 0.9.7 or later, the game offers this update itself; your saves and settings in `userdata` are kept.

**Steam Deck / Linux (experimental)**

1. In Game Mode, make sure Final Fantasy III (the 3D remake) is installed from Steam on your Deck.
2. Switch to Desktop Mode (Steam button > Power > Switch to Desktop).
3. In the Deck's web browser, download `OpenFF3-Enhanced-1.0.0-linux-x64.tar.gz` from the GitHub release page.
4. Open your Downloads folder, right-click the file and choose Extract > Extract archive here.
5. Open the extracted folder, right-click an empty space and choose Open Terminal Here.
6. Type `./openff3-enhanced.sh` and press Enter. (If it says permission denied, run `chmod +x openff3-enhanced.sh "OpenFF3 Enhanced"` once and try again.) Don't run the .dll file.
7. The first time, if the game asks where Final Fantasy III is, choose the game's folder, the one that contains FF3_Win32.exe. It is usually /home/deck/.local/share/Steam/steamapps/common/FINAL FANTASY III (or the same path on your SD card). It remembers your choice.
8. If it gives an error when downloading the HD textures, they can be downloaded manually from here: https://github.com/ausnick2001/OpenFF3-Enhanced/releases/tag/hd-textures then just copy and paste into your "mods" folder in the game directory (make sure you download and extract the update into the textures folder as well, saying yes when it asks you to overwrite the files).

To play from Game Mode: in Desktop Mode, open Steam, choose Games > Add a Non-Steam Game to My Library > Browse, set the file filter to All files, pick openff3-enhanced.sh and add it.

This build is experimental and has had little testing on the Deck, so if something goes wrong please report it on GitHub with your logs/ff3.log.



## 0.9.15 - OpenFF3 Enhanced (2026-11-27)

**Fixed**
- A crash when a monster died in battle (seen on Linux arm64 with auto battle on, an access violation in the scene's list of drawn objects): the game's lists now remove an entry by a direct call instead of reflection. Reported and tested by [3122380113Linh Vu Nhat](https://github.com/3122380113).
- A picture flashing up for a frame or two every few seconds at 60 fps while walking around Ur's forest and lake (the map seen from ground level under a blue sky, or a close-up of wood): the smoothing blended a big piece of the ground with another piece. Found by [3122380113Linh Vu Nhat](https://github.com/3122380113).
- After a game over, pressing A on the blank Continue row at the title screen locked the menu up (only restarting the game got out). The pad now ignores it, as touch already did. Found and fixed by [3122380113Linh Vu Nhat](https://github.com/3122380113).

**Instructions:** make sure you have Final Fantasy III 3D installed from either Steam or GOG (GOG is untested but should work). Download the zip below, unzip it anywhere, run `OpenFF3 Enhanced.exe` and play. If you already have 0.9.7 or later, the game offers this update itself; your saves and settings in `userdata` are kept.

## 0.9.14 - OpenFF3 Enhanced (2026-11-26)

**Added**
- **Turn order bar**: a column down the right edge of the battle screen (in turn-by-turn battles) showing who acts next this round, as in Final Fantasy X. Heroes show their party-menu face in their current job, monsters are violet squares labelled E1, E2 and so on by their place in the fight, and a boss is a dark square with a pulsing ember border marked BOSS. The one acting now is highlighted and the bar empties as turns are taken, then fills again when the next round's order is rolled. When you choose a target, a small hand on the bar points at who the battle's hand is on (all of them, for an all-target spell). Turn it off under Text and Menus > Battle menus > Turn order bar.
- **FAQ** (`Docs/FAQ.md`), linked from the bug report and feature request forms, answering the questions that come up most, with a reminder to attach the log to a bug report.

**Fixed**
- The "4 HITS" label now sits under the damage number of the monster you hit, not over the attacking hero, so it no longer lands on your own character from our camera angle. It also appears at once and stays still, as in the game, instead of lifting like the damage number (Original (upscaled) style).

**Instructions:** make sure you have Final Fantasy III 3D installed from either Steam or GOG (GOG is untested but should work). Download the zip below, unzip it anywhere, run `OpenFF3 Enhanced.exe` and play. If you already have 0.9.7 or later, the game offers this update itself; your saves and settings in `userdata` are kept.

## 0.9.13 - OpenFF3 Enhanced (2026-11-26)

**Added**
- **Battle Menu: Clear / Opaque** now works (Esc > Config, the row that was greyed out). Clear makes the battle windows see-through, with the list lines faded to a soft grey to match the window's outline.
- **Compact mode** (Text and Menus > Battle menus): condenses the battle menus by reducing empty space either side of the spell, item and equipment lists. Off by default.
- **Custom music**: a `custom music` folder beside the game (made the first time a tune plays) with a folder for each of the game's 59 tunes. Drop one `.ogg` or `.wav` in a tune's folder and it plays instead of the game's, looped for the tunes the game loops. Some folders are named for where the tune plays (Battle, Boss battle, Final boss battle, Victory fanfare and a few towns and dungeons); the rest are just `BGM01`, `BGM02`, and so on, for you to work out by ear. A `README.txt` in the folder explains it.

**Fixed**
- Minimaps now save: each dungeon's map is kept in every save slot and in the autosave, and survives quitting and loading. Before, opening the save menu in a dungeon could wipe the map you had filled in.
- Choppy motion at 60 fps in caves (Altar Cave at two spots on the way round): the frame smoothing mistook the big cave floor pieces for a scene cut as the camera followed the hero, and drew those frames unblended. It now ignores large pieces whose middle is behind the camera or far off the screen. 30 fps was never affected.

**Instructions:** make sure you have Final Fantasy III 3D installed from either Steam or GOG (GOG is untested but should work). Download the zip below, unzip it anywhere, run `OpenFF3 Enhanced.exe` and play. If you already have 0.9.7 or later, the game offers this update itself; your saves and settings in `userdata` are kept.

## 0.9.12 - OpenFF3 Enhanced (2026-11-26)

**Added**
- **Touch buttons** switch (Esc > Text and Menus): takes down the touch screen's on-screen buttons - the menus' Back and player switch, and the battle's Back, Player / Enemy, All and Group - for those who play with a pad. On by default; the pad and keys do everything either way.
- **Transition sounds** switch (Esc > Quality of Life): turn off the swoosh the game plays as an area loads and as the menu opens and closes, for those it grates on. On by default.
- Steam saves now come over. Copy the Steam game's own `SAVE.BIN` into `userdata\saves` (as `save.bin`) and the game converts it to its own format the first time it starts, party, items, gil, job levels, position and story progress included. The Steam file is kept beside it as `save.steam-backup.bin`. If you already have a `save.bin` of your own there, it is left alone and the conversion is written as `save.from-steam.bin`.

**Changed**
- Gambits may now be set across sides: Attack on an ally (to cure a confused hero, say), and spells and items at the other side where the game lets them be aimed (Cure at the undead, a Potion at a foe). Those are listed after the ones that suit the condition's side.
- A save the game cannot read now shows as a broken slot in the load list instead of crashing it.

**Fixed**
- Auto-battle rules (gambits) no longer fall back to "Foe (any) > Attack" once you are playing: the game's reads of the save file (options, slot headers, the save menu) used to wipe them, most of all before a first save was made.
- On the Gambits screen, coming back from choosing a target or action returns to the hero you switched to with L / R, not the one you first opened the screen with.
- Opening and closing the list screens (the Gambits screen's scroll arrows) no longer uses up the game's image slots, which crashed the world map after about two dozen openings.
- Running from a fight: the hero whose turn it was no longer pops back onto the empty field for a moment as the screen fades out.

**Instructions:** make sure you have Final Fantasy III 3D installed from either Steam or GOG (GOG is untested but should work). Download the zip below, unzip it anywhere, run `OpenFF3 Enhanced.exe` and play. If you already have 0.9.7 or later, the game offers this update itself; your saves and settings in `userdata` are kept.

## 0.9.11 - OpenFF3 Enhanced (2026-11-25)

**Added**
- A "Play opening FMV" entry on the title screen, above Mods, plays the game's opening movie from your install, and New Game now asks whether you would like to watch it first. Press any key or button to skip the movie. Both only appear if the movie file is found in your game folder.
- Battle menu size (Text and Menus > Battle menus): shrink the command list and help bar in battle down to 75% in 5% steps, resize the party's names and health on their own, and set the text size (also down to 75%) on top. The text follows the size of the menus. The target boxes (foe names, Back, Player/Enemy, All, Group) follow the size too, and so do the spell list, the item list and the equipment screens (the hands and weapons, and the weapons-in-hand screen): their windows shrink toward the middle of the screen with the text, icons, numbers, scroll arrows and hand. "Reduce clutter in battle" (same page) takes away the target name lists: the hand stands on the foe, with its name in the help bar at the top, or on the hero's line of the party menu. On by default; switch it off to get the name lists back.

**Changed**
- The battle item list now has four rows in the room of its three, like the magic list, so more items show at once. Its scroll arrows are smaller and sit inside the box (the top one used to float above it), and the hand stands on the item's icon, not over its name.
- The Back button in battle is a fifth smaller.
- The battle equipment screen and the weapons-in-hand screen (R. Hand / L. Hand) are tidied: everything is moved right so the hand no longer covers the names, and the weapon list's lines line up with its rows, with the centre line running the full height.

**Fixed**
- Fixed the cursor in the battle magic list: scrolling up from the top wrapped to the last page but left the hand on that page's first row instead of its last. The list now has four rows in the same space as its three, so the last page ends on level 8 (it stopped at level 7 before, with level 8 never on show).
- Fixed scrolling up in the battle item list opening an empty equipment screen when the hero has nothing in hand.
- Fixed the game opening behind Steam Big Picture mode when it is added to Steam as a non-Steam game, so you had to Alt+Tab to it. The game now comes to the front when it starts, and a black console window no longer opens before it.

**Instructions:** make sure you have Final Fantasy III 3D installed from either Steam or GOG (GOG is untested but should work). Download the zip below, unzip it anywhere, run `OpenFF3 Enhanced.exe` and play. If you already have 0.9.7 or later, the game offers this update itself; your saves and settings in `userdata` are kept.

## 0.9.10 - OpenFF3 Enhanced (2026-11-25)

**Added**
- Damage popups (Text and Menus > Damage popups), contributed by zerafidev. Battle damage, healing, hit counts, critical hits and misses are drawn as outlined text in the style of the NES and FF6 games, each with its own animation. Style has three choices: Original (upscaled), the default, which moves the same way as the game's own numbers but in our sharper font; Bouncy, with each digit hopping in turn; and Original, the game's own numbers. Except for Original, you can choose the number colour (red, white or gold), the size (small, medium or large) and the shadow (off, light, medium or heavy).
- Battle descriptions (Text and Menus > Battle descriptions): choose Off, Minimal or On for the descriptions shown at the top of the battle screen for commands, spells, songs and items. Minimal skips the obvious commands (Attack, Guard, Magic, Steal, Summon and so on) and keeps the rest. On by default.

**Fixed**
- Fixed multi-language support: The game was supposed to match the language of your vanilla FF3 3D install but it wasn't. To change the language, right click on FF3 3D in Steam and then click properties and select a language. Steam will then download the language files. OpenFF3 can then use them to display in that language. Unfortunately this only applies to in-game menus and dialogue. The OpenFF3 menus will still be in English. Players wishing to play in Japanese, Chinese or Korean may need to provide their own fonts to display correctly
- Fixed Sort in the Item menu and the Magic menu tabs not being reachable with a gamepad.
- Fixed the hand pointer in battle sitting slightly too far to the right of party members. It now points at the character.
- Fixed backing out of choosing a target for a spell, song or item taking you back to the main battle menu. It now takes you back to the list you chose from, with the cursor on the spell, song or item you picked.

**Changed**
- In the pause menu, the left or right arrow of a setting is greyed out when there is no further value that way (for example the shadow at Heavy, or the dialogue box size at its limit).
- The game no longer checks its files against the release when it starts (it warned about a language installed through Steam, and about harmless changes). Settings > Check game files still does the check when you ask for it.

**Instructions:** make sure you have Final Fantasy III 3D installed from either Steam or GOG (GOG is untested but should work). Download the zip below, unzip it anywhere, run `OpenFF3 Enhanced.exe` and play. If you already have 0.9.7, the game offers this update itself; your saves and settings in `userdata` are kept.

## 0.9.9 - OpenFF3 Enhanced (2026-11-24)

**Added**
- Dialogue shadow and Menu text shadow (Esc or Start, then Font / Dialogue) now have four levels each: Off, Light, Medium and Heavy. Each is set on its own, and both start on Medium. Battle text and the story scenes (the prologue, the crystal's words) keep their own look whatever you choose.

**Changed**
- The spell, item and song lists in battle open at once. The magic list used to grow open slowly, like a dialogue box, and the commands and party bars blinked off for a moment before any of the lists came in.
- The Font / Dialogue page no longer has its description lines, which ran off the page.

**Instructions:** make sure you have Final Fantasy III 3D installed from either Steam or GOG (GOG is untested but should work). Download the zip below, unzip it anywhere, run `OpenFF3 Enhanced.exe` and play. If you already have 0.9.7, the game offers this update itself; your saves and settings in `userdata` are kept.

## 0.9.8 - OpenFF3 Enhanced (2026-11-24)

**Fixed**
- Settings > Check for updates, in a game started from a launcher such as RecompLauncher, now says that the launcher keeps the game up to date. It used to say "only an installed release updates itself, not a source build", which read like a fault.

**Instructions:** make sure you have Final Fantasy III 3D installed from either Steam or GOG (GOG is untested but should work). Download the zip below, unzip it anywhere, run `OpenFF3 Enhanced.exe` and play. If you already have 0.9.7, the game offers this update itself; your saves and settings in `userdata` are kept.

## 0.9.7 - OpenFF3 Enhanced (2026-11-24)

**Added**
- Font / Dialogue options (Esc or Start, then Font / Dialogue): the size of the dialogue box (60% to 100%) with its text and the speaker's name together, and the dialogue text and the speaker's name larger or smaller on their own.  Two shadow switches, Dialogue shadow and Menu text shadow, take the dark drop shadow off the dialogue and off the menus' text. The prologue's and cutscenes' centred text is not changed. Final Fantasy III only.

**Fixed**
- The game's own tips now name the right button for auto battle. They used to say "Square" (the NPC who teaches it, and the battle help page); they now show the button you bound on the Controller configuration page (R3 by default, F on a keyboard).
- The shadow behind dialogue and menu text is now the same on every line. It used to be heavier on some lines of a box than on others (with three lines of text, the first and third looked raised and the second flat), because the shadow's distance was rounded differently depending on which row the line sat on.
- The help page's escape tip said to hold one shoulder button; escaping takes both shoulders together, and the tip now says so with your own buttons.

**Changed**
- The text over black screens and cutscenes (the crystal's words, for one) is crisper: pale lettering now has a thin dark outline with a soft glow further out, in place of a glow that blurred its edges.

**Instructions:** make sure you have Final Fantasy III 3D installed from either Steam or GOG (GOG is untested but should work). Download the zip below, unzip it anywhere, run `OpenFF3 Enhanced.exe` and play. If you already have 0.9.6, the game offers this update itself; your saves and settings in `userdata` are kept.

## 0.9.6 - OpenFF3 Enhanced (2026-11-24)

**Instructions:** make sure you have Final Fantasy III 3D installed from either Steam or GOG (GOG is untested but should work). Download the zip below, unzip it anywhere, run `OpenFF3 Enhanced.exe` and play. If you already have 0.9.5, the game offers this update itself; your saves and settings in `userdata` are kept.

**Fixed**
- The Job menu now scrolls. With more jobs open than the list has rows (the list shows 16), pressing Down on the bottom row or Up on the top row moves the list, so every job after Black Belt can be chosen.
- Loading a save with a mod's data (a mod's own chests, a hero's job progress) now brings back the data of the slot you chose. The game reads every slot at the title screen, and a mod could be left holding the last slot read rather than the one picked.

## 0.9.5 - OpenFF3 Enhanced (2026-11-23)

**Instructions:** make sure you have Final Fantasy III 3D installed from either Steam or GOG (GOG is untested but should work). Download the zip below, unzip it anywhere, run `OpenFF3 Enhanced.exe` and play. If you already have 0.9.4, the game offers this update itself; your saves and settings in `userdata` are kept.

**Changed**
- The release is lighter: the Crystal editor is no longer in the game's zip. It is its own download, the "Crystal editing tools" release, only for those who want to edit the game or make mods. If you already have a `Crystal Modding Tools` folder, it stays as it is.
- The sample mods are no longer shipped (they stay in the source repository). They were experiments to show what the modding tools can do and are not supported.
- Updating: the game now checks that Crystal is closed before it downloads an update, and says so if it is open. The updater itself is simpler.

## 0.9.4 - OpenFF3 Enhanced (2026-11-23)

**Instructions:** make sure you have Final Fantasy III 3D installed from either Steam or GOG (GOG is untested but should work). Download the zip below, unzip it anywhere, run `OpenFF3 Enhanced.exe` and play. If you already have 0.9.3, the game offers this update itself; your saves and settings in `userdata` are kept.

**Fixed**
- The "missing files" warning no longer appears for the font files some copies of the game lack (arial.ttf, mona.ttf and similar). The game does not need them.
- The Speed setting no longer speeds up the title menu. It now applies only once you start a new game or load a save.

**Added**
- Quality of Life: **Critical hit flash**. Switch it off to stop the white screen flash on critical hits (on by default, as the game plays).
- Debug overlay (F1) in an FF3 battle: the status test keys (Insert chooses a status, Home a party member, End inflicts it, Delete clears it) for seeing how each status looks, and a new PageUp that makes the party's hits always critical. They only work while the overlay is up and never run in a normal game.

## 0.9.3 - OpenFF3 Enhanced (2026-11-23)

**Instructions:** make sure you have Final Fantasy III 3D installed from either Steam or GOG (GOG is untested but should work). Download the zip below, unzip it anywhere, run `OpenFF3 Enhanced.exe` and play. If you already have 0.9.2, the game offers this update itself; your saves and settings in `userdata` are kept.

**Fixed**
- Character dialogue showed as garbled text on copies of the game installed in Japanese (treasure chest messages were fine). The game now recognises Japanese dialogue files and reads them correctly. English and other languages are unchanged. If you play in Japanese, please let us know whether it now reads correctly.

## 0.9.2 - OpenFF3 Enhanced (2026-11-23)

**Instructions:** make sure you have Final Fantasy III 3D installed from either Steam or GOG (GOG is untested but should work). Download the zip below, unzip it anywhere, run `OpenFF3 Enhanced.exe` and play. If you already have 0.9.1, the game offers this update itself; your saves and settings in `userdata` are kept.

**Fixed**
- If the game could not find your copy of Final Fantasy III on its own, it closed without saying anything. It now tells you and lets you choose the game's folder (the one holding `FF3_Win32.exe`). Your choice is remembered, so you are only asked once.

**Added**
- An experimental Linux build (`linux-x64` tar.gz, for desktops and the Steam Deck's desktop mode) is attached to the release. It looks for Steam's library folders on Linux and reads the Windows files of the game you own. It has not been tested on a real machine yet, so bug reports are welcome. Windows players are not affected.

## 0.9.1 - OpenFF3 Enhanced (2026-11-22)

**Instructions:** make sure you have Final Fantasy III 3D installed from either Steam or GOG (GOG is untested but should work). Download the zip below, unzip it anywhere, run `OpenFF3 Enhanced.exe` and play. If you already have 0.9.0, the game offers this update itself; your saves and settings in `userdata` are kept.

**Changed**
- The quality-of-life indicator (top left) now only shows once you are in the game, not on the title screen or while loading.
- When you load a save or start a new game, the indicator appears for the first few seconds to remind you what is switched on (including the minimap), even if it is normally turned off.
- The OpenFF3 Enhanced menu's rows sit a little higher, so the line under Exit Game no longer touches the button icons.
- Window size now offers 3840 x 2160 (4K), and only lists sizes your screen supports: in a window the sizes that fit your desktop, in full screen the sizes your display reports.
- Window size is greyed out when selecting borderless mode, as this setting always draws at your desktop's resolution.

**Fixed**
- The game now overrides Windows' high DPI scaling by default, so it draws at your screen's real resolution instead of being stretched. Useful if you play on a TV or 4K screen with Windows scaling set up.

**Added**
- RecompLauncher support: the release now includes a `recomplauncher.json`, so players who use [RecompLauncher](https://recomplauncher.com) get one-click setup and settings. Nothing changes for anyone else.

## 0.9.0 - OpenFF3 Enhanced (2026-11-22)

**Instructions:** make sure you have Final Fantasy III 3D installed from either Steam or GOG (GOG is untested but should work). Download the zip below, unzip it anywhere, run `OpenFF3 Enhanced.exe` and play. On first start it offers a one-off download of the HD textures (about 1.5 GB).

Builds on zerratar's excellent OpenFF to make a further enhanced version of Final Fantasy III 3D on PC. New features are listed below. This release is for FF3 only.

Saves, settings and achievements live in a `userdata` folder beside the exe, so deleting the game's folder removes everything. Use `--data-dir=<folder>` to put it elsewhere. On first run it also copies any existing save data from `%APPDATA%\FF3` and `%LOCALAPPDATA%\OpenFF`, and leaves the originals where they were.

**Added**
- Turn-based battles: An FFX style battle system where each combatant acts one by one at their turn in speed order. The camera stays on the command view. Enabled through the quality of life options menu. Can be enabled and disabled at any time.
- Customisable Dungeon Minimap (Quality of Life > Minimap): a toggleable minimap in the top right corner of the screen. Can be turned on or off. Can alter the size and zoom. Can set whether to display unopened chests. Can be set to an FF4 3D style "Fog of War" map that you need to uncover as you walk, or a pre-completed map. You can also set how much of the map your character will uncover as they walk if you are finding it too narrow. Be wary though that higher settings (and minimap use in general) may spoil the location of hidden passages.
- Faster battles: the game is faster to display spoils at the end of battle. End of battle notifications can be skipped through more quickly by pressing cross/B/A.
- Battle windows and OpenFF start menu redesigned to be more aesthetically pleasing and coherent with the in-game menu.
- The OpenFF3 Enhanced menu - brought up by pressing esc on keyboard or start on the controller. Pauses the game in the background while open.
- Status menu for each character now shows the number of Job Points needed for the next Level.
- The party menu now shows what job level each character is.
- Encounter rate modifier: Change Encounter rate (0x, 0.5x, 1x, 2x, 4x; 0x turns random encounters off, replacing the separate on/off switch). Too many random battles for your liking? Reduce the encounter rate to 0.5x and double the EXP and job points! In addition to the existing OpenFF features (Game speed modifier, turning off random encounters, battle EXP/Job EXP multipliers, Save anywhere, removing Job change adjustment penalty)
- The field's on-screen Map and Menu buttons are now hidden by default to reduce clutter as they serve no purpose on a non-touchscreen device. The `--show-field-buttons` launch option restores them
- the company logos are skipped. The launch argument `--show-logos` restores them.
- Indicator that displays what cheats/modifiers you are currently using in the top left corner now has an additional option to just display the game speed and encounter rate when they are above or below the default setting (most frequent modifier players are likely to want to see constantly). Options are now: Off, Speed and encounters, All.
- Option to change controller icons in the OpenFF3 Enhanced menu (Auto, PS, Xbox, Switch, Keyboard).
- "Report a Bug / Request a Feature" in the OpenFF3 Enhanced menu: opens the project's GitHub page, where bug reports and feature requests have their own forms.
- Option to reset the game back to the opening menu in the Open FF3 Enhanced menu. Useful for if you want to load a save (attempts to create a "load save" option from the Open FF3 Enhanced menu have led to lots of bugs).
- Better PlayStation icons
- Fonts: fonts have been divided into 4 categories  `menus`, `dialogue`, `names` and `title`. A `fonts` folder now appears in the games main directory beside the .exe with these 4 folders - drop a font in and it is used. If dialogue is too big or too small, put a text file called scale.txt in the dialogue folder with a number from 0.5 to 1.5: 0.88 is the default.
- The story text (prologue, cutscenes) has been changed to be more readable; a pale glow now illuminates it so it reads over the prologue pictures (`storyGlow` 0-3 in settings.json).
- Setting text speed to "fast" in game now makes text appear immediately
- Compatibility with my FF3 HD Textures mod and Retextured Portraits mod. In order for these textures to all work, some changes to the code needed to be made to prevent errors (e.g. only the top corner of an upscaled texture displaying).
- The party screen shows each hero's job level after the job name; Status shows the job and its level on the name row and the job points still needed for the next job level.
- Added command line options: `--data-dir`, `--no-gpu-drain`, `--log-stalls` (every frame over 50 ms, with where the time went: game step, engine, drawing, garbage collector, textures); `--help` lists every option.

**Changed**
- Saves, settings, achievements and the game-files check's cache moved into `userdata` beside the game (see above); the updater leaves that folder, `mods` and `logs` alone. Everything is now contained in one folder which is the preference of many recomp launcher devs.

**Fixes**
- Petrified characters now turn grey with the HD Textures pack installed. The game petrifies a character by swapping in a grey palette, which a full-colour HD picture ignored, so the hero froze but stayed coloured; the picture is now drawn grey while petrified and its colour returns when cured.
- On the world map a full push of the left stick no longer runs. Running on the world map moved the character faster than intended, looked strange and led to collision issues (running at a wall for example would eventually let you clip through it, causing sequence breaks).
- Fixed stutter with VSync on: with v-sync on the game would stutter frequently. The first time a model, text or picture was shown, the driver held about three frames queued and the texture upload waited for all of them - about 50 ms each time. The queue is now emptied right after each frame is shown, so the upload returns at once, and replaced textures are released a frame later.
- Shops: L / R (or d-pad left / right) on the gamepad switch between Buy and Sell; the tab had previously worked by touch only.
- Controller configuration: rebinding a button no longer double-presses. The press that picked the row (Cross) was also taken as the new button, so whatever you chose ended up bound to Cross. The note under the list is now sized to its text and no longer sits over the button hints.
- A map button: there was no way to open the world map with a gamepad or keyboard (the game only offered an on-screen touch button, now hidden by default). Press Y on a controller or M on the keyboard on the overworld.
- Select on the gamepad now changes the party leader on the field, as on the DS. The game's code for it was never connected.
- Controller configuration (was "Pad buttons", Settings menu): lists every function with its button (Start, Select, Y for the map, auto battle, speed up...) so you can see what is assigned and rebind it. Auto battle (R3) was missing from it.
- The Equipment menu on a gamepad: Previously it was impossible to select "unequip" from the equipment menu on a controller as pressing circle would back you out into the main menu. Pressing circle now backs up to the command menu above where "Remove" and "Remove all" can now be selected.
- HD textures: a thin pale outline around trees and other cut-out sprites (most visible on the big pines in the goblin battle) is gone. The game tests see-through textures at a very low cut-off, so the almost invisible fringe round a sharp edge still blocked what was drawn behind it and showed the background colour as a line. Large textures are now cut off at the usual halfway point. If you ever need the old behaviour, launch with `--alpharef=game`.