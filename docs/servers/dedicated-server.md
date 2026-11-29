# Dedicated server

Servers don't use packs, they load `modconfig.xml` as it is.

!!! tip "Using Stationeers Server UI?"
    SSUI installs SLP, imports mod packages and downloads Workshop mods for you, see [with SSUI](#with-ssui) below.

1. Extract [BepInEx 5.4](https://github.com/BepInEx/BepInEx/releases/download/v5.4.23.6/BepInEx_win_x64_5.4.23.6.zip) into the server folder, next to `rocketstation_DedicatedServer.exe`.
2. Extract the `server` zip from the [latest release](https://github.com/StationeersLaunchPad/StationeersLaunchPad/releases/latest) into `BepInEx/plugins`.
3. On your PC, make a pack with the server's mods and [export the server package](#exporting-the-server-package).
4. Stop the server, back up the world, and extract the package into the server folder.

Auto-update is off on servers by default.

## Exporting the server package

The server package is a zip with the mods of a pack and a `modconfig.xml` that loads exactly those. You make it on your PC:

1. Start the game and open the SLP menu (++m++ on the splash).
2. Switch to the pack you want on the server, or make one. Play with it once if you can, a pack that works for you is the best start for the server.
3. On the **Mod Packs** tab, scroll to **Server package**. It lists what will go in, **Show them in the mod list** shows them in the mod list on the left.
4. Click **Export N mods**. SLP saves the zip to `Documents/My Games/Stationeers` and shows the path, **Show in folder** opens it.

Your clientside mods are left out, the server doesn't need them. Mods you don't have installed can't be included, SLP tells you which.

![The Mod Packs tab](../assets/ui/mod-packs-page.webp){ .slp-shot }

The console command `slp modpkg` does the same.

## With SSUI

[Stationeers Server UI](https://ssui.dev/) does the steps above from its web interface. The full guide is [LaunchPad and Workshop mods](https://ssui.dev/Modding-with-StationeersLaunchPad/) in the SSUI docs, in short:

1. Stop the server and back up the world.
2. On your PC, make and test a pack with the server's mods and [export the server package](#exporting-the-server-package).
3. In SSUI, open **Edit Config**, then **LaunchPad Mods**, and click **Install StationeersLaunchPad**.
4. Upload the package with **Upload Mod Package**, then start the server and watch the console.

Importing a package replaces the server's mods and `modconfig.xml` completely, it doesn't add to them. Keep the previous package so you can go back.

Single Workshop mods can be added with **Add Workshop Mods** (IDs or Workshop links) and updated with **Update Workshop Mods**. SSUI's `IsStationeersLaunchPadAutoUpdatesEnabled` setting turns SLP's own auto-update on the server on or off.

## Let players save your mods

SLP 1.0 players can save your mods as a server pack when:

- `[Hosting] ShareModList` is on (the default),
- the server has a unique name, not a default like "Stationeers Server",
- and it only runs Workshop mods.

Mods whose About.xml says `<ModSide>Server</ModSide>` or `<ModSide>Client</ModSide>` aren't shared (SLP 1.2.1 and later): players don't need them, so they aren't asked to install them, and a local server-only mod doesn't stop the list from being shared. See [ModSide](../modding/structure.md#modside).
