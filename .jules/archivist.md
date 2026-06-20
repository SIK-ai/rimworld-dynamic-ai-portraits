## 2026-06-20 - PostLoadInit Dead Code in ModSettings
**Vulnerability:** ModSettings initialization logic inside LoadSaveMode.PostLoadInit is unreachable dead code.
**Action:** Moved legacy variable migration and prompt modification logic to LoadSaveMode.LoadingVars.
**Learning:** ModSettings.ExposeData only executes during LoadingVars and Saving, never during PostLoadInit.
