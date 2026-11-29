# Install

Close the game first.

1. **BepInEx:** [download BepInEx 5.4](https://github.com/BepInEx/BepInEx/releases/download/v5.4.23.6/BepInEx_win_x64_5.4.23.6.zip) and extract it into the game folder (in Steam, right click Stationeers and pick **Manage**, then **Browse local files**). Start the game once to create `BepInEx/plugins`.
2. **SLP:** download the `client` zip from the [latest release](https://github.com/StationeersLaunchPad/StationeersLaunchPad/releases/latest) and extract it into `BepInEx/plugins`.
3. **Check:** start the game. The LaunchPad box shows up at the bottom of the splash screen.

SLP updates itself from then on.

??? info "Linux and Steam Deck"
    Use the **Windows** BepInEx above. In Steam, right click Stationeers, pick **Properties** and set the launch options to:

    ```
    WINEDLLOVERRIDES="winhttp=n,b" %command%
    ```

    If BepInEx still doesn't load, follow the [BepInEx Proton steps](https://docs.bepinex.dev/articles/advanced/proton_wine.html).

## Coming from StationeersMods

Delete the `StationeersMods` folder from `BepInEx/plugins` first. The two can't be installed together.

## Coming from SLP 0.5

0.5 updates itself to 1.0. Your profiles become [mod packs](../use/using-slp.md#mod-packs), the active one stays selected, and without one your mod list becomes the **My Mods** pack. Going back to 0.5 is not supported.

## Where mods come from

- **Workshop:** everything you're subscribed to.
- **Local:** folders in `Documents/My Games/Stationeers/mods`.
- **Repo:** see [repo hosted mods](../modding/repomods.md).
