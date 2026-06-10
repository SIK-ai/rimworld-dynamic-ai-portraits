## 2026-06-10 - LoadFolders.xml Redundancy
**Quirk:** This codebase lacks a standard `Defs/` directory, meaning there are no standard XML defs to optimize.
**Action:** Identified that `LoadFolders.xml` contains explicit declarations for `1.5` and `1.6` folders, which are entirely redundant with RimWorld's default version folder loading behavior. Removing this file cleans up the repository.
**Learning:** Even without Defs, core mod metadata XML can be improved by removing unnecessary files that duplicate core RimWorld behavior.
