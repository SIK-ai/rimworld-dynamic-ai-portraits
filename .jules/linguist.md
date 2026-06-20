## Linguist Journal

### Observation
Many UI strings in `HarmonyPatches.cs`, `UI_AIPortraitCard.cs`, and `ModSettings.cs` are hardcoded.

### Action
Extracting 6 hardcoded strings from `HarmonyPatches.cs` to `English/Keyed/Keys.xml` and replacing them with `.Translate()` calls.

### Learning
TBD
