# AppData

The files here define the game. The code in the rest of `src/` is the engine that reads them.

The folder is copied beside the executable on every build. A missing or misspelled setting stops the game with an error that names the file.

| File or folder | What it defines |
| --- | --- |
| `Actor/` | Heroes, villains and other named characters, one folder each. Not read by the game yet. |
| `Mob/` | Mobs. Not read by the game yet. |
| `Game.json` | Window title and size. |
| `Input.json` | Keys and gamepad buttons for skip and quit. |
| `SGIntro/` | The studio intro. |
| `SGIntro/SGIntro.json` | Hold and fade after the intro, and its timing, colours and body outline. |
| `SGIntro/ShovelchickGames.png` | The studio name. |
| `TitleScreen/` | The title screen. |
| `TitleScreen/TitleScreen.json` | Images, background, layout and the Play button's delay and size. |
| `TitleScreen/TitleScreenArt.json` | Wording, font and colours of the title images. |
| `TitleScreen/*.png` | The title words and the Play button. |

Each screen has its own folder for its settings and artwork. Files used across the whole game stay at the top level. Paths inside the JSON files are relative to `AppData/`.

Colours are written as `#RRGGBB`, times are in seconds, and "fraction" values are parts of 1.

The title words and Play button are images, so the game does not read `TitleScreenArt.json` itself. After editing it, regenerate the images from the repository root (Windows, PowerShell 7):

```powershell
./tools/make-title-art.ps1
```
