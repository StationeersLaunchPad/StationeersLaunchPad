# Mod Structure and About.xml

A mod is a folder. For local testing, put it in `Documents/My Games/Stationeers/mods/`. Once it's on the Workshop, Steam keeps it in its own workshop folder and SLP finds it there.

## Layout

```
About/
  About.xml     # required, without it the game doesn't see the folder as a mod
  thumb.png     # Workshop thumbnail, required for uploading, max 1 MB
  preview.png   # optional: image in the SLP menu and pack cards, thumb.png otherwise
GameData/       # optional: recipes, traders, start conditions... (see GameData XML)
  Language/     # optional: translations
*.dll           # code mods: your assemblies, anywhere in the folder
*.assets        # optional: asset bundles, anywhere in the folder
```

## About.xml

The game itself only reads a handful of fields. SLP reads all of them plus its own. Everything goes into one `ModMetadata` element. Here is a complete example as we write it today:

```xml
<?xml version="1.0" encoding="utf-8"?>
<ModMetadata>
  <Name>My Mod</Name>
  <ModID>MyMod</ModID>
  <Author>Me</Author>
  <Version>1.2.3</Version>
  <ModSide>Both</ModSide>

  <Description>
[h1]My Mod[/h1]
What it does, in Steam formatting.
  </Description>

  <InGameDescription><![CDATA[<size="30"><color=#ffa500>My Mod</color></size>
<b>WARNING:</b> <color=#ff0000>This is a StationeersLaunchPad mod. It requires BepInEx and StationeersLaunchPad.</color>
<br><br>
What it does, in TextMeshPro formatting.
]]></InGameDescription>

  <ChangeLog>
[h3]Version 1.2.3[/h3]
[list]
[*]Fixed something
[/list]
  </ChangeLog>

  <WorkshopHandle>3123456789</WorkshopHandle>
  <Tags>
    <Tag>StationeersLaunchPad</Tag>
  </Tags>

  <DependsOn WorkshopHandle="3751750326" />
  <DependsOn ModID="SomeLibrary" />
  <OrderAfter WorkshopHandle="3123456780" />
  <OrderAfter ModID="SomeOtherMod" />
</ModMetadata>
```

### Fields

| Field | Read by | What it does |
|---|---|---|
| `Name` | Game, SLP | The name everywhere: mod list, Workshop title, packs. Max 128 characters for uploading. |
| `ModID` | SLP | A stable ID for your mod. Other mods use it in `DependsOn` and the order fields. A code mod's config file is named after it (`BepInEx/config/<ModID>.cfg`). Not required, but set it, and never change it. |
| `Author` | Game, SLP | Shown in the mod list. |
| `Version` | Game, SLP | Shown in the mod list and compared when you join a server running SLP ("1.2.0 vs 1.2.3"). Any text works, `1.2.3` reads best. |
| `ModSide` | SLP | Where your mod has to run. See [ModSide](#modside) below. |
| `Description` | Game, SLP | The Workshop description in [Steam formatting](https://steamcommunity.com/comment/Recommendation/formattinghelp). In game, SLP converts it to TextMeshPro if there is no `InGameDescription`. Max 8000 characters for uploading. |
| `InGameDescription` | SLP | The description shown in the game's Workshop menu, in TextMeshPro tags (`<b>`, `<color>`, `<size>`). Wrap it in `<![CDATA[ ... ]]>` so the tags don't break the XML. Optional, but the converted Steam text rarely looks as good. |
| `ChangeLog` | SLP | Sent as the Workshop change note when you upload through the game. Replace it completely for every release. Max 8000 characters. |
| `WorkshopHandle` | Game, SLP | Your Workshop ID. Written automatically after the first upload. SLP uses it everywhere to identify the mod: dependencies, packs, server packs, save mod lists. A local copy of a Workshop mod with this field set counts as that Workshop mod. |
| `Tags` / `Tag` | Game | Workshop tags. The game adds its `Mod` tag on upload. |
| `DependsOn` | SLP | Mods yours needs, by `WorkshopHandle` or `ModID`. A dependency always loads before your mod. If one is missing, SLP warns in the log and pauses the start on the SLP menu. It doesn't download it, players have to subscribe. |
| `OrderBefore` | SLP | Your mod loads before these mods, if they're installed. Not a dependency. |
| `OrderAfter` | SLP | Your mod loads after these mods, if they're installed. Not a dependency. |
| `BetaProgram` | SLP | Points to a separate Workshop item that carries the beta of your mod: `<BetaProgram WorkshopHandle="..." />`. Players then get a "Use beta" switch in the SLP menu. |
| `IsBetaProgramMod` | SLP | `true` on that beta item, so SLP treats it as the beta of the stable mod and never loads both. |

`DependsOn`, `OrderBefore` and `OrderAfter` all work the same way: each entry names a mod by `WorkshopHandle="..."` or by `ModID="..."`, whichever you know, and you can repeat them. A `Version="..."` attribute is accepted but not checked yet.

### ModSide

Tells SLP where the mod has to run. One of:

- **`Both`**: the server and every player need it. Use this for anything that adds items, structures, recipes or network messages.
- **`Client`**: only runs in the player's game, the server doesn't need it. UI mods, visual tweaks, quality of life.
- **`Server`**: only runs on a dedicated server.
- left out: SLP guesses from the files (network messages, added content, save data) and shows "Potentially clientside" or "Probably needs the server" in the mod list. That guess is only for display. Everything below only acts on what you write into `ModSide`, an unmarked mod is treated like before.

What SLP does with it (1.2.1 and later):

- A server running SLP only shares its `Both` and unmarked mods with players, for server packs and the join check. `Client` and `Server` mods stay off the list, so players aren't asked to install them.
- When a `Server` mod is about to load in a player's game, SLP pauses the start and asks first. The player can turn it off for that start or load it anyway.
- Players marking a mod as clientside in the SLP menu see a warning when its `ModSide` says it needs the server.

### Legacy fields

Older mods (and some templates and exporters) still write the StationeersMods format. SLP reads it the same way, there is no need to rush, but use the new names in new mods:

| Old | New |
|---|---|
| `<Dependencies><Mod><Id>123</Id></Mod></Dependencies>` | `<DependsOn WorkshopHandle="123" />` |
| `<LoadBefore><Mod><Id>123</Id></Mod></LoadBefore>` | `<OrderAfter WorkshopHandle="123" />` |
| `<LoadAfter><Mod><Id>123</Id></Mod></LoadAfter>` | `<OrderBefore WorkshopHandle="123" />` |

Careful, the old names read the other way round: `LoadBefore` lists the mods that load *before yours*, so your mod orders *after* them.

Empty `<Dependencies />`, `<LoadBefore />` and `<LoadAfter />` do nothing and can go.

### When you upload through the game

Uploading from the game's Workshop menu with SLP installed checks the size limits and that `thumb.png` exists, then writes the new `WorkshopHandle` back into About.xml. SLP rewrites the whole file for that: comments are lost and legacy fields come back under their new names. Keep a copy if your About.xml carries comments you care about.
