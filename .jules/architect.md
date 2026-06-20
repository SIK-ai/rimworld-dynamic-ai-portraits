## 2026-06-20 - Adding Harmony Dependency
**Observation:** About.xml was missing explicit modDependencies and loadAfter declarations for Harmony, despite the C# code heavily relying on it.
**Action:** Added modDependencies and loadAfter blocks for brrainz.harmony to About.xml to ensure proper load order and in-game framework prompts.
**Learning:** Even if a mod is primarily C#, explicitly declaring required frameworks (like Harmony) in the <modDependencies> and <loadAfter> blocks of About.xml is essential to prevent load order issues.
