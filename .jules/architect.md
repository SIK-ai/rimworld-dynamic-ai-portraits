## 2026-06-19 - Add Harmony to modDependencies
**Action:** Added missing `<modDependencies>` block for Harmony in `About.xml`.
**Learning:** Even if a mod is primarily C#, explicitly declaring `<modDependencies>` prevents load order issues and ensures the in-game mod manager correctly prompts the user to download required frameworks.
