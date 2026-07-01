## 2025-01-20 - Fix silent exceptions in PawnStateExtractor
**Learning:** Empty catch blocks can hide critical data extraction failures, masking downstream bugs in UI rendering.
**Action:** Replaced silent empty catch blocks in `PawnStateExtractor.cs` (Faction, Romance, Captivity, Anomaly) with DevMode-guarded `Log.WarningOnce` calls utilizing unique integer keys.
