# Screens and motherboards

There are two ways to put your own UI on a screen in the world.

**A motherboard for the computer.** Make an item that inherits from `Motherboard`, with a world space canvas in its prefab. Players put it in a Computer like the base game boards. The base class treats a board without linked devices as broken and the computer shows an error. If your board doesn't link devices, override `IsOperable` to return `true`.

??? example "A board that works without linked devices"
    ```cs
    using Assets.Scripts.Objects.Items;

    public class MyMapMotherboard : Motherboard
    {
      public override bool IsOperable => true;
    }
    ```

**A screen on your own structure.** A canvas inside your structure prefab, driven by a `MonoBehaviour` on the same prefab. That's simpler when the screen belongs to one machine anyway.

Either way, every player draws their own copy of the UI. Show what the client already knows (synced values, see [Syncing device state](sync.md)), and send button presses to the server as a Booster [network message](../booster.md#network-messages) instead of changing state locally.

Don't update the UI every frame for screens nobody is looking at. Check the distance to the camera, or only refresh a few times a second.
