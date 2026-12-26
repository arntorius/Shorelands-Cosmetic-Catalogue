# Shorelands Cosmikoi Catalogue

An in-game window for the [Cosmikoi Effect Catalogue](https://cosmikoi-catalogue.netlify.app),
so you can look up effects, compare colours and document discoveries without leaving Shorelands.
A small book button beside the game's menu opens the catalogue.

The mod adds a local interface to your own game. Other players do not need it. It is an unofficial,
fan-made mod, not made or supported by the game's developer. Please report mod issues in this repository.

## Requirements

- **Shorelands Playtest on 64-bit Windows**, started through Steam.
- **Steam running** while you use the catalogue; the embedded browser uses Steam's HTML Surface.
- **[BepInEx 5.4.23.6, x64](https://github.com/BepInEx/BepInEx/releases/tag/v5.4.23.6)**
  (`BepInEx_win_x64_5.4.23.6.zip`). Other versions are untested.
- **An internet connection** to load the shared catalogue.

The browser integration library is included. No separate browser installation is needed for the in-game window.

## Install

1. Close the game and open its folder: Steam, right-click the game, **Manage**, **Browse local files**.
2. If BepInEx is not installed, unzip it there so that `winhttp.dll` and `BepInEx\` are beside
   `Shorelands.exe`. Start the game once, then close it so BepInEx can create its folders.
3. Download the mod ZIP from this repository's **Releases** section and unzip it into the same game folder.
   You should now have `BepInEx\plugins\ShorelandsCatalogue\ShorelandsCatalogue.dll` and
   `ShorelandsCatalogueSteam.dll` beside it.
4. Start the game through Steam and click the book button near the top-right menu button.

Keep both DLLs together with the licence and notice files included in the release. Do not rename
`ShorelandsCatalogueSteam.dll` or use it to replace the game's own `steam_api64.dll`.

To update, close the game and unzip the newer release over the existing files. To uninstall, delete
`BepInEx\plugins\ShorelandsCatalogue`. You can also remove
`BepInEx\config\com.arntorius.shorelands.catalogue.cfg` to delete the settings.
Uninstalling the mod does not delete the shared catalogue.

## Using it

Click the book button to open or close the catalogue. The button looks for a free position beside the
other top-right buttons, including buttons added by other mods.

| Control | Action |
| --- | --- |
| Book button | Open or close the catalogue. |
| Title bar | Drag the window. |
| Bottom-right corner | Resize the window. |
| `Reload` | Reload the catalogue, or retry after a browser error. |
| `Open in browser` | Open the catalogue's home page in your regular browser. |
| `X` | Close the entire window. |
| Circle / B / `Esc` | Go back one level; close the window when no detail or dialog is open. |
| Search | Search by cosmetic name, ID or effect. Press Enter to open a cosmetic matched by its ID or an unambiguous name. |

The game’s virtual controller cursor uses the same pointer events as the normal mouse, including button
release, dragging and scrolling.

Click inside the catalogue before typing. The mod directs keyboard input to the browser while it has focus.
The catalogue does not pause the game.

## CosmiKoi Statue integration

The statue and the in-game catalogue share their selected cosmetic:

- **Statue to catalogue:** click a cosmetic in the statue's list to open its catalogue entry. If the
  catalogue is closed, the selection is remembered until you open it.
- **Catalogue to statue:** open the statue, then click a cosmetic in the catalogue or find it by name or
  ID and press Enter. The mod filters the statue's list to that cosmetic and selects it when available.
- If the statue is closed or the cosmetic is missing from its displayed collection, the catalogue shows
  a message explaining this.

Selecting a cosmetic in the in-game catalogue filters the statue's list to that cosmetic and highlights
it if available. Selecting an item alone never withdraws it. This connection only works
with the in-game catalogue window.

## Colours and the eyedropper

The catalogue remembers up to 12 recently used colours on this device. Click a swatch under **Recently used**
to apply the same colour to another cosmetic. You can also enter a HEX value or use the RGB controls.

With catalogue mod **0.3.0 or later** and the updated website, **Pick from game** samples a colour directly
from Shorelands:

1. Open a cosmetic, choose **Set colour**, then **Pick from game**.
2. The catalogue window disappears temporarily. Move the normal or controller cursor over the colour you want.
3. Click to sample it. The catalogue returns with the sampled colour selected.
4. Click **Save changes** to save it to the shared catalogue.

Right-click, press `Esc`, or use the controller's Back/Cancel button to cancel sampling. A capture is processed
in memory to read the selected pixel; no screenshot file is saved or uploaded. Known game and virtual mouse
cursor graphics are hidden for the sample so their pixels do not replace the colour underneath.

In a supported regular browser, the corresponding button is **Pick from screen**. The browser handles this
screen picker itself.

## The shared catalogue

Anyone can browse the catalogue. Invited editors can assign effects, add colours and notes, and move
cosmetics between effect groups. Cosmetics default to **No colour**. Choosing a colour also adds a thin
matching border around the cosmetic's card.

The administrator manages editor access and can rename effect groups. The website also provides Undo/Redo
for recent edits, JSON/CSV downloads, and administrator backup controls. These features belong to the shared
website, so changes saved there are visible to other users too.

To request editing access, contact **Arntorius** on Twitch or Discord, or
[noitaroulette@gmail.com](mailto:noitaroulette@gmail.com).

## Settings

The mod creates `BepInEx\config\com.arntorius.shorelands.catalogue.cfg` on first start.
Close the game before changing this setting, then restart it.

| Setting | Default | Meaning |
| --- | --- | --- |
| `[Catalogue] Website` | `https://cosmikoi-catalogue.netlify.app` | Address loaded by the embedded browser. Must be a valid HTTPS URL. |

The statue selection link requires a compatible catalogue website.

## Troubleshooting

| Problem | What to check |
| --- | --- |
| No book button | Check that BepInEx loaded and both mod DLLs are in `BepInEx\plugins\ShorelandsCatalogue`. The button is hidden if no free position is available beside the menu. |
| Browser will not connect | Start the game through Steam, keep Steam running, check your internet connection, then click `Reload`. |
| Browser integration library cannot load | Extract the complete release again, including `ShorelandsCatalogueSteam.dll`. |
| Website changes are missing | Click `Reload`. The catalogue normally checks for shared updates while visible. |
| Statue search does not change | Open the statue first and use the catalogue inside the game. A regular browser tab cannot control the statue. |
| Cosmetic not found | It may not be in the statue's displayed collection, or may not have reached the website catalogue yet. |
| A game update breaks the mod | Check `BepInEx\LogOutput.log` for catalogue-related messages and include them in an issue report. |

## Privacy and network

The window loads the catalogue website over HTTPS using an embedded Steam browser. Normal website requests
include your IP address and browser request headers. Signing in and saving an edit use the catalogue's
session and shared storage, just as on the website.

Cosmetic selections are passed locally between the statue and the embedded page. Browsing the catalogue
and saving catalogue edits are separate from the game's server protocol.

Closing the window hides it; the browser stays loaded and may continue background requests until the game
exits. External HTTPS links and email links can open in your regular browser or email application.
ZIP downloads open in your default browser; the in-game catalogue stays open.

## Known limitations

- Windows x64 only.
- Requires Steam and an internet connection.
- The window does not pause gameplay.
- Statue integration depends on the game's UI and may need updating after a game patch.
- The catalogue is maintained by contributors; some effects and colours may still be unknown or unverified.

## Credits and licence

The mod's own source code and original assets are available under the [MIT License](LICENSE).
You may use, modify and redistribute them, including commercially, provided the copyright and licence
notice are preserved.

The release includes an unmodified Valve Steamworks redistributable, renamed to
`ShorelandsCatalogueSteam.dll`. It remains subject to Valve's terms and is not relicensed under MIT.
See the release's `THIRD-PARTY-NOTICES.txt` and `Steamworks.NET-LICENSE.txt` for the supplied component notices.

Cosmetic artwork comes from **Dunkbin**. Shorelands and its game assets belong to their respective owners.
Those third-party materials are not covered by this project's MIT licence.

## Building from source

Requires the **.NET SDK 10 or later** and a local game installation with BepInEx installed.
From the source folder:

```powershell
dotnet build src -c Release -p:GameDir="C:\Program Files (x86)\Steam\steamapps\common\Shorelands Playtest"
dotnet run --project tests -c Release
dotnet run --project browser-tests -c Release
```

The compiled plugin is written to `src\bin\Release\ShorelandsCatalogue.dll`. For a local installation,
copy it into `BepInEx\plugins\ShorelandsCatalogue` alongside the browser integration library and notice files
from a mod release. Game and BepInEx assemblies are referenced from your installation and are not included
in this repository.


## Experimental Colour Builder

Open your own statue, choose Colour Builder, then Sync my statue. Available quantities include the inventory and hotbar. Use duplicates allows up to four copies. Equip recipe asks for confirmation in the builder (Circle or Esc to cancel), then withdraws missing pieces one at a time. Already equipped CosmiKoi stay in place. Extra items of the same effect may change its colour or strength. Deposit all returns every CosmiKoi from the backpack and hotbar, including manually equipped items. Confirm in the builder or cancel with Circle or Esc. Stop prevents the next batch from being sent. Keep the statue and builder open. If interrupted, check your inventory before continuing; items already withdrawn stay equipped.
