## 2026-06-12 - Log hygiene

**Action:**
- Wrapped unconditional `Log.Message` calls across the codebase in `if (Prefs.DevMode)` to prevent debug spam in production.
- Changed repeated GUI/Update exceptions like `overlay draw exception` in `HarmonyPatches.cs` to use `Log.WarningOnce` with a message hash.
- Changed repetitive video playback/load errors in `UI_AIPortraitCard.cs` to `Log.ErrorOnce` to avoid locking up the log UI if video generation/playback fails repeatedly per frame.

**Learning:**
- Catch blocks in `OnGUI` or Harmony Postfixes run per frame; throwing an unchecked exception or standard `Log.Error`/`Log.Warning` there will freeze the RimWorld UI by spamming the log to capacity instantly. `Once` variants are crucial.
