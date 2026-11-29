# LaunchPadBooster

[LaunchPadBooster](https://github.com/StationeersLaunchPad/LaunchPadBooster) is a library that ships with SLP, so every player with SLP already has it. It does the work every content mod needs and nobody wants to write twice: getting your prefabs into the game, saving your own data with the world, and making multiplayer refuse to start when server and player don't run the same mod.

You don't need it for a mod that only patches existing behaviour (a UI fix, a tweak). You want it as soon as your mod adds things to the world.

## Referencing it

Reference the copy in your game install and **don't ship it with your mod**:

```xml
<Reference Include="LaunchPadBooster">
  <HintPath>$(StationeersDirectory)\BepInEx\plugins\StationeersLaunchPad\LaunchPadBooster.dll</HintPath>
  <Private>false</Private>
</Reference>
```

In a Unity project, add `LaunchPadBooster.dll` to your assembly definition's precompiled references instead. Copy it from the game install again after SLP updates, or the compiler sees an old API.

## One `Mod` per mod

Everything starts from a static `Mod` with your mod's name and version:

```cs
using System.Collections.Generic;
using BepInEx.Configuration;
using LaunchPadBooster;
using UnityEngine;

public class MyMod : MonoBehaviour
{
  public const string Version = "1.2.3";
  public static readonly Mod MOD = new("MyMod", Version);

  public void OnLoaded(List<GameObject> prefabs, ConfigFile config)
  {
    MOD.AddPrefabs(prefabs);
  }
}
```

Name and version go to the other side when someone joins a server. Keep the version in sync with `Version` in your About.xml.

## Prefabs

`MOD.AddPrefabs(prefabs)` registers every `Thing` from your asset bundles with the game, so they can be built, spawned and saved. Pass it the `prefabs` list SLP hands to `OnLoaded`.

`MOD.SetupPrefabs()` then adjusts them once the game's own prefabs exist. Without a name it applies to all your prefabs, with a name only to that one:

```cs
using Assets.Scripts.Objects.Motherboards; // ColorType
using LaunchPadBooster.Utils;              // PrefabNames

// holographic build preview materials on everything
MOD.SetupPrefabs().SetBlueprintMaterials();

MOD.SetupPrefabs("StructureMyMachine")
  .SetEntryTool("ItemMyMachineKit")                  // the kit that places it
  .SetEntryTool(PrefabNames.Welder, 1)               // tool for build state 1
  .SetEntry2Tool(PrefabNames.SteelSheets, 1)         // second item for build state 1
  .SetExitTool(PrefabNames.AngleGrinder, 1)          // tool that takes build state 1 apart
  .SetExitTool(PrefabNames.Screwdriver)
  .SetPaintableColor(ColorType.White)
  .AddToMultiConstructorKit("ItemKitMyMachines");    // one of several structures in a multi kit
```

The number is the build state the tool belongs to, `0` when left out. A tool or kit can be any prefab name, your own or the game's.

`RunFunc(prefab => ...)` runs your own code on each matched prefab. `IgnoreEmpty()` stops the warning when no prefab matched the name.

### PrefabNames

`LaunchPadBooster.Utils.PrefabNames` holds the names of the vanilla tools and materials you need most:

| Constant | Prefab |
|---|---|
| `Crowbar` | `ItemCrowbar` |
| `Screwdriver` | `ItemScrewdriver` |
| `WireCutters` | `ItemWireCutters` |
| `Wrench` | `ItemWrench` |
| `DuctTape` | `ItemDuctTape` |
| `AngleGrinder` | `ItemAngleGrinder` |
| `Drill` | `ItemDrill` |
| `Welder` | `ItemWeldingTorch` |
| `IronSheets` | `ItemIronSheets` |
| `GlassSheets` | `ItemGlassSheets` |
| `PlasticSheets` | `ItemPlasticSheets` |
| `SteelSheets` | `ItemSteelSheets` |
| `Pipe` | `ItemKitPipe` |
| `LiquidPipe` | `ItemKitPipeLiquid` |
| `CableCoil` | `ItemCableCoil` |
| `ElectronicParts` | `ItemElectronicParts` |

For anything else, use the prefab name as a string.

## Save data

To keep your own state in a save, give your thing its own save data class and register it:

```cs
using System.Xml.Serialization;
using Assets.Scripts.Objects;

[XmlInclude(typeof(StructureSaveData))]
public class MyMachineSaveData : StructureSaveData
{
  [XmlElement] public float Speed;
  [XmlElement] public int Mode;
}
```

```cs
public class MyMachine : Structure
{
  private float speed;
  private int mode;

  public override ThingSaveData SerializeSave()
  {
    var saveData = new MyMachineSaveData();
    InitialiseSaveData(ref saveData);
    return saveData;
  }

  protected void InitialiseSaveData(ref MyMachineSaveData saveData)
  {
    ThingSaveData baseData = saveData;
    base.InitialiseSaveData(ref baseData); // everything the game saves for a structure
    saveData.Speed = speed;
    saveData.Mode = mode;
  }

  public override void DeserializeSave(ThingSaveData saveData)
  {
    base.DeserializeSave(saveData);
    if (saveData is not MyMachineSaveData data)
      return; // a save from before your mod had this data
    speed = data.Speed;
    mode = data.Mode;
  }
}
```

```cs
// in OnLoaded, once per save data class
MOD.AddSaveDataType<MyMachineSaveData>();
```

Derive from the save data class that matches your thing's base class (`StructureSaveData` for structures, and so on). New fields in later versions are fine, older saves just load them with their default value.

## Multiplayer

For most mods there is nothing to do. A mod that registers prefabs is required on both sides automatically: when a player joins, Booster compares the mod lists and refuses the join with a readable `[Booster]` message when one side misses the mod or the versions differ. The check covers Booster mods only, mods without a `Mod` aren't part of it.

A mod without prefabs that still has to run on both sides, because it changes game logic or sends its own messages, says so:

```cs
MOD.Networking.Required = true;
```

By default the versions have to match exactly, so every patch release forces everyone to update. Booster 0.4 (SLP 1.3) has rules that allow more:

```cs
using LaunchPadBooster.Networking;

MOD.Networking.VersionValidator = VersionValidators.SameMinor(MOD); // 1.2.0 joins 1.2.5, not 1.3.0
MOD.Networking.VersionValidator = VersionValidators.SameMajor(MOD); // 1.2.0 joins 1.4.0, not 2.0.0
```

- Versions are read as numbers with dots. A leading `v` and anything after the numbers (`-beta`, `+build`) are ignored, `1` counts as `1.0`.
- A version that doesn't start with a number, like `nightly`, only matches itself.
- Both sides check with their own rule, so a join needs both to agree and the stricter side wins.
- A mod using the rules needs SLP 1.3 or newer. On an older SLP it fails to load.

For anything else, implement `IVersionValidator` yourself:

??? example "A custom version check"
    ```cs
    using LaunchPadBooster.Networking;

    MOD.Networking.VersionValidator = new SameMinorVersion();

    class SameMinorVersion : IVersionValidator
    {
      // remote is the other side's version, true lets the join go ahead
      public bool ValidateVersion(string remote)
      {
        var local = new System.Version(MyMod.Version);
        var other = new System.Version(remote);
        return local.Major == other.Major && local.Minor == other.Minor;
      }
    }
    ```

## Network messages

When a player does something only the server may decide, like picking a destination on a train, the player's game sends a message and the server acts on it. A message is a class with the data, how to write and read it, and what to do when it arrives:

```cs
using Assets.Scripts.Networking;
using Assets.Scripts.Objects;
using LaunchPadBooster.Networking;

public class SetModeMessage : INetworkMessage
{
  public long MachineId;
  public int Mode;

  public void Serialize(RocketBinaryWriter writer)
  {
    writer.WriteInt64(MachineId);
    writer.WriteInt32(Mode);
  }

  public void Deserialize(RocketBinaryReader reader)
  {
    MachineId = reader.ReadInt64();
    Mode = reader.ReadInt32();
  }

  // runs on the side that received it, clientId is who sent it
  public void Process(long clientId)
  {
    if (!NetworkManager.IsServer)
      return;
    Referencable.Find<MyMachine>(MachineId)?.SetMode(Mode);
  }
}
```

Register every message type once in `OnLoaded`, on every side:

```cs
MOD.Networking.RegisterMessage<SetModeMessage>();
```

Then send it from the player's game:

```cs
new SetModeMessage { MachineId = machine.ReferenceId, Mode = 2 }.SendToHost();
```

Identify things by `ReferenceId`, it's the same number on the server and every player. Check on the server that the request makes sense before acting on it, any player can send any message.

The server talks back with `SendToClient(client)` for one player or `SendAll(excludeConnectionId)` for everyone. For state that simply has to be the same everywhere, the game's own sync (logic types, interactables) is usually the better tool than a message.

Registering messages alone doesn't make the mod required, set `MOD.Networking.Required = true` if it has no prefabs.

!!! note "Booster's older API"
    `MOD.SetVersionCheck(...)`, `MOD.SetMultiplayerRequired()` and `MOD.RegisterNetworkMessage<T>()` with `ModNetworkMessage<T>` and `SendToServer()` are from before Booster's networking rework. Mods built with them keep working, but they no longer compile against the current Booster. Use `Networking.VersionValidator`, `Networking.Required` and `Networking.RegisterMessage` instead. `Networking.RegisterLegacyMessage<T>()` keeps an old `ModNetworkMessage<T>` working while you move over.

## Everything else

Booster has more: RPC calls (`INetworkRPC`), custom join checks (`IJoinValidator`), data attached to the join and update packets, Harmony patches that only apply on certain game versions or branches, and more helpers. They work and SLP itself relies on some of them, but there is no guide for them yet. If you need them, read the [Booster source](https://github.com/StationeersLaunchPad/LaunchPadBooster) and ask on Discord.

!!! warning "Use Booster, not StationeersLaunchPad"
    Classes in the `StationeersLaunchPad` namespace are not an API and change without notice.
