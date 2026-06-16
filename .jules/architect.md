## 2026-06-16 - No XML Defs
**Quirk:** Mod does not contain any XML Defs in the `Defs/` folder.
**Action:** Gracefully acknowledge the absence of XML Defs without modifying `LoadFolders.xml`.
**Learning:** Some mods (purely C# UI/Harmony mods) do not use XML Defs, and `LoadFolders.xml` must remain intact for version loading and tools logic.
