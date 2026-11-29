# Pitfalls

Things that cost modders hours, collected so they cost you minutes.

**Saving fails with an error about `CustomColor`.** The game reads the thing's paint colour when it saves. If the material on your prefab is not one of the game's colour swatches, the colour is never set and the save throws. Set the colour with Booster's `SetPaintableColor` (see [Prefabs](../booster.md#prefabs)), or use a swatch material from the game.

**Your structure network gets the wrong type on clients.** Networks of structures are rebuilt on clients from a network type number sent by the server. If your own network class reuses a number the base game already uses, clients create the base game's network instead of yours. See [Structure networks](../../internals/networks.md) for what exists.

**Network updates read garbage.** Sharing an update flag with the base class is fine, but only if you call `base` first and read in exactly the order you write. Otherwise every value after the mismatch is wrong. Flags the base class sets often, like `Thermal`, also drag your values along all the time. See [Syncing device state](sync.md).

**A saved `Button3` lands on `Button1`.** When a save loads, the game hands the saved `Button3` state to `Button1` instead (a mix-up in `Thing.HasState`). Your `Button1` gets the wrong state, and a thing without `Button1` throws while loading. Don't use `Button3` for a state that has to survive a save, use `Button1`, `Button2` or a named action like `OnOff` or `Mode`. `Button4` and up are saved but not put back on load, restore them yourself in `DeserializeSave` if you need them.

**`OnLoaded` touches the world.** Mods load on the splash screen, before any world exists. Register things there, and do anything that needs a world when the game is running (`GameManager.OnGameStateChange`, or the Booster hooks).

**Missing characters flood the log.** TextMeshPro warns for every character that the game font doesn't have. Stick to the characters the base game uses in its own texts, or ship a font that has them.
