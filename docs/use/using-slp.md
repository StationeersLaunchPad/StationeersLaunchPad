# Using SLP

## The startup screen

When the game starts, SLP shows a box at the bottom of the splash screen: your mod packs and a countdown. When it runs out, the active pack's mods load and the game starts.

![The startup box](../assets/ui/startup-box.webp){ .slp-shot }

| Key | |
|---|---|
| ++space++ | start now |
| ++p++ or ++esc++ | stay on the splash |
| ++m++ | open the SLP menu |

Click a pack tile to switch packs before the mods load.

## The SLP menu

![The SLP menu](../assets/ui/slp-menu.webp){ .slp-shot }

On the left is every installed mod. **The checkbox adds a mod to the active pack** or removes it. The button at the end of a row marks it clientside. The tabs on the right show mod details, mod settings, your packs and SLP's own settings.

## Mod packs

A pack is a named set of mods. One pack is always active, and that's what loads.

- **Vanilla** loads nothing. **Vanilla+** loads only your clientside mods. **My Mods** is your mod list from before you had packs.
- **New pack** creates one, the **Mod Packs** tab renames, duplicates, deletes and shares them (share codes contain Workshop mods only).
- The load order is sorted for you, the same on every machine.

![The Mod Packs tab](../assets/ui/mod-packs-page.webp){ .slp-shot }

!!! tip "New Workshop subscriptions"
    Subscribing to a mod doesn't add it to a pack by itself. On the next start SLP asks whether to add it to the pack you're starting, or you tick it in the menu.

If a pack needs mods you don't have, SLP waits and shows them. Workshop mods can be downloaded with one click.

## Clientside mods

Mods that only run on your side, like UI tweaks, can be marked clientside. They load with every pack except Vanilla, server packs included. SLP asks before adding one and shows its guess of whether the mod needs the server.

## Server packs

Join a server running SLP 1.0 and SLP offers to save its mods as a **server pack**.

![The server pack offer](../assets/ui/server-pack-offer.webp){ .slp-shot }

If a join fails because your mods don't match, SLP shows what's different and can save the server's mods in one click.

![A failed join with the server's mods](../assets/ui/join-failed.webp){ .slp-shot }

Start the game with a server pack selected and SLP checks it against the server during the countdown. If it matches, SLP loads it and joins you straight in. If not, it shows a side-by-side comparison and what to do about each mod.

![The server check before loading](../assets/ui/server-check-mismatch.webp){ .slp-shot }

Server packs need SLP 1.0 on both sides and Workshop mods only. Hosts, see [dedicated server](../servers/dedicated-server.md).

Not interested? **No thanks** on the offer is remembered for that server. **Forget declined servers** under Server Packs in the LaunchPad Settings brings the offers back.

## Beta versions of mods

Some mods offer a beta: a separate Workshop item with the next version, for players who want to try it early. If a mod has one, its Mod Info tab in the SLP menu shows **Subscribe to beta**. That subscribes to the beta and downloads it.

Once it's there, **Use beta** switches between the two. SLP never loads both: with the box ticked the beta loads in place of the stable version, untick it to go back. Switching subscribes or unsubscribes the beta on the Workshop for you, and works only before the mods load.

<div class="slp-video">
  <iframe src="https://www.youtube-nocookie.com/embed/Kd3bZ56MGLY" title="Switching a mod to its beta in SLP" loading="lazy" allow="encrypted-media; picture-in-picture" allowfullscreen></iframe>
</div>

Modders: see `BetaProgram` and `IsBetaProgramMod` in the [mod structure](../modding/structure.md).

## Saves

Since 1.2, every save remembers the Workshop mods it was made with. Expand a save in the game's load menu and SLP lists them: **Not installed**, **Not enabled** and **Loaded**. Hover a mod for its full name, click it to open its Workshop page. A world's row sums up its latest save, like "3 missing mods".

When mods are missing, **Get N mods** (or **Enable N mods**) restarts the game with exactly that save's mods and downloads what's missing. This only lasts for one start: your packs stay as they are, and the next start loads your usual pack again. In the meantime the save's mods show up as a card of their own in the pack gallery. Playing that world a lot? **Keep as pack** turns it into a real pack, and next time the button just switches to it.

Saves made while a local (non-Workshop) mod was loaded don't get a list.

## Settings

SLP's settings are on the **LaunchPad Settings** tab, each with a description. They're stored in `BepInEx/config/stationeers.launchpad.cfg`.
