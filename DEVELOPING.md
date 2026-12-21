# Developing Wide Ocean Big Jacket Access

## Building

```bash
dotnet build src/WideOceanBigJacketAccess -c Release
```

This builds against the game's own DLLs (set `-p:GameDir=...` if the game is elsewhere) and copies the result into `BepInEx\plugins\WideOceanBigJacketAccess` of the full game and the demo, where BepInEx 5 x64 is installed. Skip the copy with `-p:SkipDeploy=true`. Close the game before building. The test tools are kept in the private development repository.

One DLL serves both games. The demo runs on an older Unity (2019.1 against 2019.4), so check new code against the demo's DLLs too (`-p:Managed=...`). Known traps: `UnityEngine.Input` directly (use `In`), and `TryGetComponent`.

`scripts/package-release.ps1` builds `dist/WideOceanBigJacketAccess.zip`; `.github/workflows/release.yml` adds the installer and publishes.

## How it works

- `World.cs`: what can be used right now (`Interactable`s that can really show a prompt), places the story waits for (trigger areas), who the player is, and directions.
- `Landmarks.cs`: scenery, and names for things the game leaves unnamed.
- `Scanner.cs`: the list of what's around, and announcements of what's new.
- `Grid.cs`: route finding with the character's own collider: ground, slope, steps, thin invisible walls.
- `Guide.cs`: leads along the route with sounds; never moves the character.
- `Walk.cs`: obstacles, facing, back to the last clear spot.
- `Dialogue.cs`, `Prompts.cs`, `Menus.cs`: reading the game's own texts.
- `Look.cs`: sitting scenes and the binoculars.
- `Beats.cs`: follows the story's parts (objects under `[BEATS]`) to describe silent scenes in time.
- `Describer.cs`, `DescriptionText.cs`: when descriptions are said, and all their texts.
- `Speech/`: Prism.

## Engine facts

- Unity Mono, 64-bit, BepInEx 5 default entry point. The game saves through its own `SaveManager`.
- Each chapter is a scene loaded on top of a base level. One chapter loads two places at once, one far above the other.
- Labels in the scenes that no "hand" ray can reach are leftovers.
- Some two-person rigs have a collider only 0.1 metres wide.
