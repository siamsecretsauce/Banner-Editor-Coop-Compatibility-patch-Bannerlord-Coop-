# Banner Editor compatibility patch for Bannerlord Coop

vibes maxed - code wack

Keeps player banners and their colours in Bannerlord Coop when they were made with Banner Editor. Without it, an edited
banner goes back to the old one, or loses its colours, after a relog, a server restart or leaving a kingdom, or when the kingdom's ruler edits theirs.

## [Download CoopBannerColourFix.zip](https://github.com/siamsecretsauce/Banner-Editor-Coop-Compatibility-patch-Bannerlord-Coop-/raw/main/Downloads/CoopBannerColourFix.zip) (version 1.2.1)

## Requirements

- Bannerlord 1.5.7 (not tested on any other versions)
- [Bannerlord Coop](https://github.com/Bannerlord-Coop-Team/BannerlordCoop/releases) (tested on 0.1.9)
- [Banner Editor 1.1.1.0](https://www.nexusmods.com/mountandblade2bannerlord/mods/4944?tab=files)

## How to install

1. Stop the server, close the game and back up the server's save.
2. **Updating from 1.0.0 or 1.1.0?** Delete the old folder on the server and every PC first. It was called
   `CoopBannerColourFix` or `DedicatedServer.CoopBannerColourFix`.
3. Unzip the download and drop the `CoopBannerColourFix` folder into the `Modules` folder of **every player's game**. If
   you're using a dedicated server, do the same there.
   - Server: `\DedicatedServer\engine\Modules`
   - Game: `\Steam\steamapps\common\Mount & Blade II Bannerlord\Modules`
4. Turn it on everywhere, loaded after both Banner Editor and Bannerlord Coop.
5. Each clan leader edits or pastes their banner once more and returns to the map. Colours the server never received can't
   be recovered.

The server and every player need the same version, or Coop won't let the player join.

**Is your clan already in someone else's kingdom?** Edit your banner once more after updating from 1.1.1 or older. Its own colours from
before aren't known, so they can't come back by themselves when you leave.

**Did a ruler's edit change your clan's banner before 1.2.1?** Edit your banner once more after updating.

**Does your banner look broken inside a kingdom, as if parts had changed size?** The game paints all layers above the
background in one colour, so layers that were hiding something or cutting out details show up. It comes back right when you leave.

**Want to keep your own colours inside a kingdom too?** That also avoids the broken look. On the server, set `KeepOwnColoursInKingdom = true` in
`CoopBannerColourFix\Settings\CoopBannerColourFix.ini` and restart it.

## Does it work?

- **Confirmed in game (1.0.0):** an edited banner showed up for the other players and survived a relog and a server
  restart.
- **Confirmed in game (1.1):** testers report that 1.1, which added the fix for player-founded kingdoms, works.
- **Confirmed in game (1.1.1):** banners of kingdom rulers, also in existing worlds, and of a newly founded kingdom keep
  their colours.
- **Confirmed in game (1.2.1):** when the kingdom's ruler edits the banner, the other players' banners stay as they are, also
  after a relog and a server restart.
- **Confirmed in game (1.2.0):** a player who leaves a kingdom has their own banner again.

## Versions

- **1.2.1:** when a ruler edits the kingdom's banner, the other players' clans keep theirs. Computer clans still get the
  kingdom's new colours.
- **1.2.0:** when a clan leaves a kingdom, its banner gets its own colours back instead of the game's two. New option for
  the host: clans keep their own colours in a kingdom too.
- **1.1.1:** the module is now called `CoopBannerColourFix`, so server managers no longer show it as server only. Coop's
  join check now includes it.
- **1.1.0:** player-founded kingdoms keep their banner colours.
- **1.0.0:** first version.

## For the curious

The code, how it works, known limits and notes for the Coop team are in
[Source/CoopBannerColourFix](Source/CoopBannerColourFix). My patches for other mods are in
[Bannerlord-Coop-Compats](https://github.com/siamsecretsauce/Bannerlord-Coop-Compats).

## Credits and licence

Unofficial, and written with Claude (Anthropic's AI model). It contains nothing from Banner Editor, Bannerlord Coop or the
game, which belong to their own authors. Banner Editor is by BlocTheWorker.

[GPL-3.0](LICENSE): use it, change it and share it. If you share your own version, keep it under the same licence and
include the source.
