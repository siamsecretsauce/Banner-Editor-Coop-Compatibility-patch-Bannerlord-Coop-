# Banner-Editor-Coop-Compatibility-patch-Bannerlord-Coop-
vibes maxed - code wack 

How to install

Requirements

Bannerlord 1.5.7 (not tested on any other versions.)

https://github.com/Bannerlord-Coop-Team/BannerlordCoop/releases (tested on 0.1.9)

[Banner Editor 1.1.1.0
](https://www.nexusmods.com/mountandblade2bannerlord/mods/4944?tab=files)

Simply drop the unzipped "DedicatedServer.CoopBannerColourFix" into your Bannerlord's Modules folder, if you're using a dedicated server, you'll want to also do the same for the server.

Server: \DedicatedServer\engine\Modules

Game: \Steam\steamapps\common\Mount & Blade II Bannerlord

Is is generally wise to load this after both Banner Editor and BLCoop


Coop Banner Colour Fix
Keeps player banner colours in Bannerlord Coop when players use another banner editor, such as
Banner Editor. Without it, an edited banner goes back
to the one from character creation after a relog or a server restart, or keeps its layers but loses its colours.
	
Game	1.5.7
Bannerlord Coop	0.1.9
Banner Editor	1.1.1.0
Needed on	the dedicated server and every player's PC
This is an unofficial module. It contains no code or files from Banner Editor, Bannerlord Coop or the game, and it
does not change theirs.

Cause:

There are two separate problems.
1. The edit never reaches the server. Coop publishes `PlayerBannerChanged` from one place for player edits:
`BannerEditorDonePatch`, a postfix on the game's `GauntletBannerEditorScreen.OnDone`. Banner Editor puts its own screen
in front of the game's, so that method doesn't run. The edit stays on the player's PC and the server keeps the old
banner.
2. Loading repaints the banner. `Clan.PreAfterLoad` always ends with `UpdateBannerColorsAccordingToKingdom`:
A clan without a kingdom is repainted from `BannerBackgroundColorPrimary`, `BannerBackgroundColorSecondary` and
`BannerIconColor`. The game only updates those when its own banner screens are confirmed.
A clan in a kingdom is repainted from the kingdom's two banner colours.
`Banner.ChangeIconColors` gives every layer above the background the same colour. So correct stored colours are not
enough for a banner with several icon colours.
This happens on the server when it loads its save, and on each client when it loads the server's save on joining.
Problem 2 and Coop's side of problem 1 were read from the game and Coop code. Banner Editor's side is inferred from its
public metadata (type names and Harmony attributes), because its method bodies can't be read. The in-game results
fit it.
What the module does
`src/EditWatch.cs`, players only. When the player returns to the map from another screen and their clan's banner
has changed, it sets the clan's stored colours as the game's own screen does and publishes Coop's
`PlayerBannerChanged`. Coop's own handler sends it, and the server still checks that the sender leads the clan. No
editor is named, so it should work with other banner editors too.
`src/LoadGuard.cs`, server and players. It remembers the layer colours of player clans before
`Clan.PreAfterLoad` and puts them back afterwards. Its prefix runs last, after Coop's `ClanBannerLoadRepairPatch`.
Player clans are recognised by the `Player` id prefix that Coop gives to joined players.
Game and Coop members are looked up by name. If one is missing, the module logs one line and leaves that part alone.
Install
Stop the server, close the game and back up the server's save.
Get the module zip from Releases and copy `DedicatedServer.CoopBannerColourFix` into the game's `Modules` folder on
every PC, and into the server's `engine\Modules` folder.
Turn it on, below Coop and Banner Editor in the load order.
Each clan leader edits or pastes their banner once more and returns to the map. Colours the server never received
can't be recovered.
The id starts with `DedicatedServer.` so that Coop's join check skips it. Some managers show it as server only because
of that, but players need it too. A player without it can still join, but sees repainted banners, and their edits
aren't saved.
The module writes `CoopBannerColourFix.log` in its own folder.
Testing so far
In game: one dedicated server with several players. An edit showed up for the other players, and it survived a
relog and a server restart.
Automated: 41 checks, plus 2 for missing game or Coop parts. They run the game's clan, kingdom and banner code,
Harmony, and Coop's message broker, `PlayerBannerHandler`, leader check and empty banner repair. The network, player
lookup, save file and map screen are stand-ins, and Coop's AutoSync patches aren't running.
Not tested in game: kingdom vassals, kingdom rulers, and several players joining at once.
Coop development branch: at `ed965a9e7` (30 December 2026) the types this module looks up still have the same names,
and both causes are still in the code. The module has not been run against it.
Known limits
Joining or leaving a kingdom still repaints the clan's banner, as in the normal game.
When a ruler edits their banner, Coop repaints the other clans in that kingdom (`UpdateKingdomBannerColors`).
A ruler's own clan banner, shown again after losing the throne, gets one icon colour when the kingdom's banner is
edited.
Changing a banner without leaving the map screen isn't noticed.
Notes for the Coop team
If you'd rather fix this in Coop, these are the two places:
Publish `PlayerBannerChanged` when the player's clan banner has changed on returning to the map, instead of only from
`GauntletBannerEditorScreen.OnDone`. Set `Color`, `Color2` and the three stored banner colours first, because the
handler sends the first two and the next load paints from the stored ones.
Keep the layer colours of joined players' clans across `Clan.PreAfterLoad`, next to `ClanBannerLoadRepairPatch`.
Build
On Windows, using the C# compiler that comes with it:
```powershell
.\build.ps1 -GameBin "D:\...\Mount & Blade II Bannerlord\bin\Win64_Shipping_Client" -CoopBin "D:\...\Modules\Coop\bin\Win64_Shipping_Client"
```
The result is in `build\`. The same DLL is used for the client and the server. The released DLL was built from this
source with Roslyn on Linux, and `build.ps1` itself hasn't been tried on a Windows PC yet.
Run the tests
This needs the .NET 10 SDK and your own copies of the game and Coop files. Set four folders first:
```powershell
$env:GAME_BIN    = "...\Mount & Blade II Bannerlord\bin\Win64_Shipping_Client"
$env:SANDBOX_BIN = "...\Modules\SandBox\bin\Win64_Shipping_Client"
$env:COOP_BIN    = "...\Modules\Coop\bin\Win64_Shipping_Client"
$env:HARMONY_BIN = "...\folder with a .NET build of 0Harmony.dll 2.4.2, such as the dedicated server's bin folder"
dotnet run --project tests\Tests.csproj -c Release -- "path\to\DedicatedServer.CoopBannerColourFix.dll"
```
Add `nomethod` or `nocoop` at the end to run one of the two missing part checks.
Credits and licence
The code was written with Claude (Anthropic's AI model), then tested in game on a player-run server.
MIT. Bannerlord Coop, Banner Editor and Mount & Blade II: Bannerlord belong to their own authors. Banner Editor is by
BlocTheWorker. Get it from its Nexus page.
