# Your items in the Stationpedia

Every prefab you register already gets its own Stationpedia page. What's missing is a place where players find all of your mod's items together. The base game builds its lists in `Stationpedia.PopulateLists`, and you can add your own list there with a Harmony postfix.

The list is used in a page text with `{LIST_OF_<KEY>}`, so `LIST_OF_MYMOD` for the key `MYMOD`. Write the page itself in your language XML (see [Language](../../xml/language.md)).

??? example "A list of the mod's items"
    ```cs
    using Assets.Scripts.Objects;
    using Assets.Scripts.UI;
    using HarmonyLib;

    [HarmonyPatch(typeof(Stationpedia), "PopulateLists")]
    static class StationpediaList
    {
      static readonly string[] Items = { "ItemMyMachineKit", "StructureMyMachine" };

      static void Postfix()
      {
        foreach (var name in Items)
        {
          var thing = Prefab.Find(name);
          if (thing == null)
            continue;
          Stationpedia.DataHandler.AddNewListItem("MYMOD", "MyMod", new StationCategoryInsert
          {
            PageLink = "Thing" + thing.PrefabName,
            NameOfThing = thing.DisplayName,
            PrefabHash = thing.PrefabHash,
            InsertImage = thing.Thumbnail
          });
        }
        Stationpedia.DataHandler.AddToAllLists("MYMOD");
      }
    }
    ```

    ```xml
    <StationpediaPage>
      <Key>MyModGuide</Key>
      <Title>MyMod - Parts</Title>
      <DisplayFilter>Guides</DisplayFilter>
      <Text>
    {LIST_OF_MYMOD}
      </Text>
    </StationpediaPage>
    ```

`PopulateLists` runs again whenever the Stationpedia is rebuilt, for example after a language change. Keep the postfix cheap and don't keep state between calls.

Use the exact prefab names. A name that doesn't exist just leaves a gap in the list, so check the list once in game after renaming things.
