# Troubleshooting

!!! tip "Not sure?"
    Ask in the [Stationeers Modding Discord](https://discord.gg/5qZbPVTw2U). Someone has probably seen it before.

**No LaunchPad box on the splash screen**
:   Check that `BepInEx` and `doorstop_config.ini` are next to `rocketstation.exe`, that SLP sits in `BepInEx/plugins/StationeersLaunchPad/`, and that StationeersMods isn't installed too.

**A new Workshop mod doesn't load**
:   On the next start SLP asks whether to add new subscriptions to the pack you're starting. If you picked **Keep disabled**, or the pack is a server pack, Vanilla or Vanilla+, tick the mod in the SLP menu (++m++ on the splash) to add it to a pack.

**The game waits on the splash**
:   The pack needs mods you don't have. Download them from the list SLP shows, or remove them from the pack.

**Can't join a server**
:   Read the message, it lists what's missing or which versions differ. On a server running SLP 1.0 or later, save its mods as a server pack and switch to it. Messages starting with `[Booster]` are the same kind of check, done by LaunchPadBooster for the mods built on it.

**A mod crashes the game**
:   Switch to the Vanilla pack and check that the game itself starts. Then remove mods from your pack one by one until the problem is gone, the last one you removed is the likely cause.

**Stuck on v0.2.25**
:   See the [manual update instructions](update-error-0.2.25.md).

## Ask for help

Run `slp debugpkg` in the in-game console. It saves a zip with your logs and mod list to `Documents/My Games/Stationeers`. Attach it when you ask in the [Stationeers Modding Discord](https://discord.gg/5qZbPVTw2U) or on [GitHub](https://github.com/StationeersLaunchPad/StationeersLaunchPad/issues).
