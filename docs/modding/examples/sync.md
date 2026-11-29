# Syncing device state in multiplayer

The server owns the world. When a value on your thing changes on the server and clients need to see it, the base game way is a network update flag: set a bit in `NetworkUpdateFlags`, then write the value in `BuildUpdate` and read it in `ProcessUpdate`. A player who joins later gets the state from `SerializeOnJoin` and `DeserializeOnJoin`. Saving is a separate thing, see [Save data](../booster.md#save-data).

There are only 16 bits, and bits 1 to 128 are taken by `Thing` itself. For your own values use bits 10 to 15 (1024 to 32768), and check the [list below](#all-flags-in-the-base-game) for what the class you inherit from already uses.

!!! tip "Inheriting from `Device`, `SmallDevice` or `Structure`?"
    Then bits 10 to 15 (1024 to 32768) are all yours, these classes use none of them. `Setting` (256) and `Processing` (512) are free on these three as well, but classes in between like `DeviceAtmospherics` or `ElectricalInputOutput` use them. Bits 0 to 7 always belong to `Thing` and `Structure`.

Read and write in the same order on both sides, and always call `base` first.

??? example "Syncing one value"
    ```cs
    using Assets.Scripts.Networking;
    using Assets.Scripts.Objects.Pipes;

    public class MyMachine : Device
    {
      private const ushort SpeedFlag = 1 << 10;
      private float speed;

      public float Speed
      {
        get => speed;
        set
        {
          if (speed == value)
            return;
          speed = value;
          if (NetworkManager.IsServer)
            NetworkUpdateFlags |= SpeedFlag;
        }
      }

      public override void BuildUpdate(RocketBinaryWriter writer, ushort networkUpdateType)
      {
        base.BuildUpdate(writer, networkUpdateType);
        if (IsNetworkUpdateRequired(SpeedFlag, networkUpdateType))
          writer.WriteSingle(speed);
      }

      public override void ProcessUpdate(RocketBinaryReader reader, ushort networkUpdateType)
      {
        base.ProcessUpdate(reader, networkUpdateType);
        if (IsNetworkUpdateRequired(SpeedFlag, networkUpdateType))
          speed = reader.ReadSingle();
      }

      public override void SerializeOnJoin(RocketBinaryWriter writer)
      {
        base.SerializeOnJoin(writer);
        writer.WriteSingle(speed);
      }

      public override void DeserializeOnJoin(RocketBinaryReader reader)
      {
        base.DeserializeOnJoin(reader);
        speed = reader.ReadSingle();
      }
    }
    ```

## Several values on one flag

A flag doesn't stand for one value, it stands for "this part changed". Six bits run out fast, so group values that change together and send the whole group whenever any of them changes. A few extra bytes now and then cost far less than running out of bits. The train in the Monorail mod sends speed, mode, throttle and direction on one flag, and all the screen values on another.

??? example "A group of values on one flag"
    ```cs
    private const ushort DriveFlag = 1 << 10;

    public override void BuildUpdate(RocketBinaryWriter writer, ushort networkUpdateType)
    {
      base.BuildUpdate(writer, networkUpdateType);
      if (IsNetworkUpdateRequired(DriveFlag, networkUpdateType))
      {
        writer.WriteSingle(speed);
        writer.WriteInt32(mode);
        writer.WriteBoolean(reversed);
      }
    }

    public override void ProcessUpdate(RocketBinaryReader reader, ushort networkUpdateType)
    {
      base.ProcessUpdate(reader, networkUpdateType);
      if (IsNetworkUpdateRequired(DriveFlag, networkUpdateType))
      {
        speed = reader.ReadSingle();
        mode = reader.ReadInt32();
        reversed = reader.ReadBoolean();
      }
    }
    ```

Inside a group the data doesn't have to be fixed. Write a small state value first and only the fields that state needs after it, the reader checks the same value. If a big group has parts that really do change on their own, write a byte with your own sub flags first and then only the marked parts. The base game does that for plant grow status.

??? example "Own sub flags inside one flag"
    ```cs
    private const ushort StatusFlag = 1 << 11;
    private const byte TempDirty = 1;
    private const byte PressureDirty = 1 << 1;
    private byte statusDirty;

    public override void BuildUpdate(RocketBinaryWriter writer, ushort networkUpdateType)
    {
      base.BuildUpdate(writer, networkUpdateType);
      if (!IsNetworkUpdateRequired(StatusFlag, networkUpdateType))
        return;
      writer.WriteByte(statusDirty);
      if ((statusDirty & TempDirty) != 0)
        writer.WriteSingle(temperature);
      if ((statusDirty & PressureDirty) != 0)
        writer.WriteSingle(pressure);
      statusDirty = 0;
    }

    public override void ProcessUpdate(RocketBinaryReader reader, ushort networkUpdateType)
    {
      base.ProcessUpdate(reader, networkUpdateType);
      if (!IsNetworkUpdateRequired(StatusFlag, networkUpdateType))
        return;
      var dirty = reader.ReadByte();
      if ((dirty & TempDirty) != 0)
        temperature = reader.ReadSingle();
      if ((dirty & PressureDirty) != 0)
        pressure = reader.ReadSingle();
    }
    ```

    The setters set their bit in `statusDirty` and `StatusFlag` in `NetworkUpdateFlags`. The game builds each update once for all clients and resets the flags right after, so clearing your own byte at the end of `BuildUpdate` is fine. `Plant` does the same.

## Sharing a flag with the base class

Using a bit the base class already uses doesn't break anything by itself. The base writes its part, you append yours after `base.BuildUpdate`, and the reader reads both in the same order. It only costs traffic: every time either side sets the bit, both parts are sent. `Thermal` (128) for example is set whenever the heat exchange of a thing changes by more than 5 percent, so values on it go out often. What does break is reading in a different order than writing, or forgetting to call `base`.

## When not to use flags

This is the right tool for state that belongs to one thing and changes now and then. For anything that isn't tied to a thing, or that a client has to send to the server (a button in your own UI, a request), use a Booster [network message](../booster.md#network-messages). For things that move every frame, sending every change is too much, send a target and let clients smooth towards it.

## All flags in the base game

From `Assets.Scripts.Networking.NetworkUpdateType.Thing`. The first ten bits are the same for every thing.

| Bit | Value | Name | Written by |
|---|---|---|---|
| 0 | 1 | `Transform` | `Thing` |
| 1 | 2 | `Interactable` | `Thing` |
| 2 | 4 | `Damage` | `Thing` |
| 3 | 8 | `ReagentMixture` | `Thing` |
| 4 | 16 | `Burning` | `Thing` |
| 5 | 32 | `CustomColour` | `Thing` |
| 6 | 64 | `BuildState` | `Structure` |
| 7 | 128 | `Thermal` | `Thing` |
| 8 | 256 | `Setting` | `DynamicThing` (every item, drag offset), `LogicUnitBase`, `DeviceAtmospherics`, `Motherboard`, and about 60 device classes for their own setting |
| 9 | 512 | `Processing` | `ElectricalInputOutput`, and about 50 device classes for their own values |
| 10 to 15 | 1024 to 32768 | generic | see below, depends on the class |

??? example "Generic bits 10 to 15 by class"
    Each group reuses the same six bits, so the names only mean something for the classes in that group. If you inherit from one of these classes, its bits are taken.

    | Group | Bits used | Classes |
    |---|---|---|
    | `Item` | 10 `Quantity`, 11 `Decay` | `Item` (Decay), `Stackable`, `Consumable`, chute digital valve and flip flop splitter (Quantity) |
    | `Item.Egg` | 12 `Viable`, 13 `Fertilized` | `FertilizedEgg` |
    | `Item.Plant` | 12 `GrowthStage`, 13 `HarvestQuantity`, 14 `FertilizerBoost`, 15 `GrowStatus` | `Plant` |
    | `Item.Motherboard.RocketMotherboard` | 12 `CONNECTED_ROCKETS`, 14 `LOGIC_VALUES`, 15 `ROCKET_SELECTED` | `RocketMotherboard` |
    | `Entity` | 10 `State`, 11 `Cosmetics`, 12 `MedicalEffects` | `Entity`, `Human`, `Animal`, `Brain`, `DynamicBodyBag` |
    | `InternalAtmosphere` | 12 `Leak` | `AtmosphericItem`, `Pipe` |
    | `InternalAtmosphere.AdvancedSuit` | 13 `Volume`, 14 `SoundAlert` | `SuitBase`, `AdvancedSuit`, `GasMask`, `AdvancedTablet`, `SurvivalToolbelt` |
    | `IndustrialBurner` | 10 `StressedToFailure`, 11 `Stress`, 12 `MachineTemperature` | `IndustrialBurner`, `IndustrialCombustor` |
    | `RoboticArm` | 10 `CurrentPosition`, 11 `TargetJunctionIndex`, 12 `ArmPosition`, 13 `ArmRotation`, 14 `ArmObstructed`, 15 `Dock` | `RoboticArmDock`, `RoboticArmDockCargo`, `RoboticArmDockHydroponics` |
    | `RocketMiner` | 10 `NextYield`, 11 `Quantity` | `RocketMiner`, `RocketGasCollector` |
    | `Manufacturing` | 14 `MakingIndex` | `SimpleFabricatorBase` |
    | `Speaker` | 14 `SoundAlert` | `PassiveSpeaker` |
    | `MusicMachines` | 10 `Bpm`, 11 `Attack`, 12 `Release`, 13 `AudioOutput`, 14 `Volume`, 15 `WaveForm` | `AudioSequencer`, `LfoVolume`, `StepUnit` |
    | `CircuitHousing` | 10 to 15 `DeviceId0` to `DeviceId5` | `CircuitHousing` |
    | `InputOutputCircuit` | 10 `DeviceId0`, 11 `DeviceId1` | `DeviceInputOutputCircuit` and its import and export variants |
    | `InputOutputCircuit.AirConditioner` | 12 `OperationalEfficiency`, 13 `TemperatureDifferentialEfficiency`, 14 `OptimalPressureEfficiency`, 15 `EnergyMoved` | `AirConditioner` |
    | `InputOutputCircuit.CombustionCentrifuge` | 12 `Throttle`, 13 `CombustionLimiter`, 14 `Rpm`, 15 `Stress` | `CombustionCentrifuge`, `CombustionDeepMiner`, `InternalCombustion`, and `Centrifuge`, `ElectricDeepMiner` (Rpm only) |
    | `InputOutputCircuit.RocketEngine` | 12 `Throttle`, 13 `Thrust`, 14 `ExhaustVelocity`, 15 `ExhaustTemperature` | `RocketEngineBase` |
    | `LogicUnit` | 10 `CurrentDevice`, 11 `LogicType`, 12 `Hash` | logic readers, writers, batch readers and writers, `LogicMirror`, `LogicTransmitter`, `ReagentReader` |
    | `LogicUnit.Reader` | 13 `Method`, 14 `Index` | batch and slot readers |
    | `LogicUnit.Writer` | 13 `Input1`, 14 `Input2`, 15 `Input3` | `LogicWriterBase`, `LogicUnitProcessor` |
    | `LogicUnit.Pid` | 13 `Proportional`, 14 `Integral`, 15 `Derivative` | `LogicPidController` |
    | `RocketLink` | 10 `Connected` | `RocketDataUpLink`, `RocketDataDownLink` |
    | `SatelliteDish` | 10 `InterrogatingContact`, 11 `SignalsUpdated` | `SatelliteDish` |
    | `LandingPad` | 10 `ParentMotherboard`, 11 `CurrentTradingContact`, 12 `Waypoints`, 13 `VirtualWaypoint`, 14 `ShuttleInfo`, 15 `ShuttleLanded` | `LandingPadCenter`, `Waypoint` (Waypoints) |
    | `WirelessPower` | 10 `Receiver` | `PowerTransmitter` |
    | `CelestialTracker` | `Index` is `Setting` (256) | `RocketCelestialTracker` |

    A plain `Device`, `SmallDevice` or `Structure` uses none of the generic bits.

`NetworkUpdateType` also has masks for things that aren't a `Thing` (`Rocket`, `Atmosphere`, `SpaceMapNode`, `DynamicThingPosition`, `TraderContact` and a few more). They are separate and don't touch your thing's flags.
