## 2025-01-01 - [Save system fix]
**Vulnerability:** In RimWorld ModSettings classes, ExposeData does not run during LoadSaveMode.PostLoadInit.
**Action:** Replaced PostLoadInit with LoadingVars for legacy key migration and prompt normalization.
**Learning:** Never put initialization logic inside PostLoadInit for ModSettings, as it will never execute.
