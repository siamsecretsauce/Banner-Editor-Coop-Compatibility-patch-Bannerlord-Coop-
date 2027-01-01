Coop Banner Colour Fix v1.0.0
For Bannerlord 1.5.7 and Bannerlord Coop 0.1.9. Made for use with Banner Editor (Nexus 4944).

This is a separate, unofficial module. It contains nothing from Banner Editor or Coop and does not change
their files. It has been tested against the real game and Coop files outside the game, but not yet in a
running game. Keep a copy of your server's save before you first use it.

WHAT IT DOES
1. Sends your edit. Coop only sends a banner when the game's own banner screen closes. Banner Editor has its
   own screen, so Coop misses the edit. When you come back to the map and your clan's banner has changed,
   this module passes it to Coop, which sends it to the server and the other players.
2. Keeps the colours on loading. Every time a world loads, the game repaints all clan banners with two stored
   colours. This module puts a player clan's saved colours back. It is needed on the server and on every
   player's PC, because each player loads the server's world when joining.

INSTALL (the server and every player)
1. Close the game and stop the server. Back up the server's save.
2. Copy the folder DedicatedServer.CoopBannerColourFix into the Modules folder:
   - on each player's PC, the game's Modules folder;
   - on the server, the Modules folder the server loads its mods from.
3. If Windows marks the files as downloaded, right-click the DLL in both bin folders, choose Properties and
   tick Unblock.
4. Turn the module on, below Coop and Banner Editor in the load order.
Coop does not compare modules whose name starts with "DedicatedServer.", so a player who forgets it can still
join. That player will see repainted banners, and their own edits will not be saved.

FIRST USE
Each clan leader edits the banner once more (or pastes the code again) and confirms. Colours the server never
received cannot be brought back.

HOW TO TEST
1. With two players in different clans online, one edits a banner, confirms and returns to the map.
2. The other player should see the new banner. If not, the edit did not reach the server.
3. The first player leaves and joins again. Then restart the server and have both players join.
The module writes CoopBannerColourFix.log in its own folder. It starts afresh with each start.
- "ready"                                    the module is running
- "edit: ... sent to the server"             your edit was passed to Coop (player's log)
- "load: ... repainted ... and put back"     the repaint happened and was undone
- "load: ... unchanged"                      no repaint was needed
Each "load" line ends with the saved banner code. If the server's log shows the old code after a restart, the
edit never reached it. If it shows the new code but a player sees other colours, check that player's log.

KNOWN LIMITS
- Joining or leaving a kingdom still repaints your clan's banner, as in the normal game. Edit it again after.
- When a ruler edits the kingdom's banner, Coop repaints the other clans in that kingdom.
- Only the clan leader's edits are sent. That is Coop's rule.
- It covers clans that Coop created for joining players. Computer clans are left as they are.
- Changing the banner without leaving the map screen is not noticed.

REMOVE
Turn it off and delete its folder on the server and on each PC. It adds nothing to the save.
