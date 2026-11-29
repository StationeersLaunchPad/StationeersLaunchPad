# Settings for your mod

Ask for a `ConfigFile` in `OnLoaded` and bind your entries to it. SLP shows them in its settings panel, both on the startup screen and from the workshop page in the main menu. Players don't need to edit a file.

The file is named after the `ModID` in your About.xml. Entries are grouped by section, and the key becomes the label (`RenderDistance` shows as "Render Distance").

Supported types are `bool`, numbers, `string`, `char`, enums, `Color` and `Vector2/3/4`. Give a number an `AcceptableValueRange` and players can't go outside it.

??? example "Binding a few settings"
    ```cs
    using System.Collections.Generic;
    using BepInEx.Configuration;
    using UnityEngine;

    public class MyMod : MonoBehaviour
    {
      public static ConfigEntry<bool> ShowLights;
      public static ConfigEntry<float> RenderDistance;

      public void OnLoaded(List<GameObject> prefabs, ConfigFile config)
      {
        ShowLights = config.Bind("Visuals", "ShowLights", true,
          "Light strips along the track.");

        RenderDistance = config.Bind("Visuals", "RenderDistance", 400f,
          new ConfigDescription("How far away the models are drawn, in meters.",
            new AcceptableValueRange<float>(50f, 4000f)));
      }
    }
    ```

    Read `ShowLights.Value` wherever you need it. If you need to react to a change right away, use `ShowLights.SettingChanged += ...`.

SLP also reads a few optional tags from the description: `Order` (int, sort order), `DisplayName` (string, a nicer label), `RequireRestart` (bool, shows a restart hint after a change), `Visible` and `Disabled` (bool).

??? example "Tags"
    ```cs
    config.Bind("General", "Mode", 1, new ConfigDescription(
      "Takes effect after a restart.",
      new AcceptableValueRange<int>(0, 3),
      new KeyValuePair<string, int>("Order", 10),
      new KeyValuePair<string, string>("DisplayName", "Simulation mode"),
      new KeyValuePair<string, bool>("RequireRestart", true)));
    ```

Settings are per player. Don't use them for anything server and client must agree on, the server won't know what a player picked.
