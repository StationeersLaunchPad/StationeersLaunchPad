# Logic values and IC10

A device that inherits from `Device` (or a subclass) can already talk to logic readers, writers and IC10. Override four methods: `CanLogicRead` and `CanLogicWrite` say which `LogicType`s you support, `GetLogicValue` and `SetLogicValue` do the work. Always fall back to `base` so the standard values like `PrefabHash` and `ReferenceId` keep working.

Values are `double`. Booleans are 0 and 1.

??? example "A device with On, Power and Setting"
    ```cs
    using Assets.Scripts.Objects.Motherboards;
    using Assets.Scripts.Objects.Pipes;

    public class MyMachine : Device
    {
      public float Speed;

      public override bool CanLogicRead(LogicType logicType) => logicType switch
      {
        LogicType.Setting => true,
        LogicType.PowerActual => true,
        _ => base.CanLogicRead(logicType)
      };

      public override bool CanLogicWrite(LogicType logicType) => logicType switch
      {
        LogicType.Setting => true,
        _ => base.CanLogicWrite(logicType)
      };

      public override double GetLogicValue(LogicType logicType) => logicType switch
      {
        LogicType.Setting => Speed,
        LogicType.PowerActual => UsedPower,
        _ => base.GetLogicValue(logicType)
      };

      public override void SetLogicValue(LogicType logicType, double value)
      {
        if (logicType == LogicType.Setting)
          Speed = (float)value;
        else
          base.SetLogicValue(logicType, value);
      }
    }
    ```

Use the `LogicType`s that already exist. Players know them, and the logic tablets and IC10 editors list them. Adding new `LogicType` values is a much bigger job and not covered here.

Logic writes arrive on the server. If the value changes something players see, sync it to clients, see [Syncing device state](sync.md). If you add a `Setting` to a class that is not a `LogicUnitBase`, the game won't sync it for you.
