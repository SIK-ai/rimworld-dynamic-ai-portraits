## 2026-06-14 - Redundant LoadFolders.xml Removed
**Quirk:** The repository had a `LoadFolders.xml` that only explicitly defined the default game behavior (loading `/` and the version folder like `1.5`).
**Action:** Removed the redundant `LoadFolders.xml` file.
**Learning:** In RimWorld 1.1+, if `LoadFolders.xml` is absent, the game automatically defaults to loading the root directory and the active version directory. Explicitly defining this default behavior is redundant and can be cleaned up.
