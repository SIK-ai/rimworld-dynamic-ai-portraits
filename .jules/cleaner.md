## 2026-06-03 - Remove unused using statement
**Action:** Removed unused `using System.Text;` from `Source/PawnStateExtractor.cs`.
**Learning:** Verified with `mcs --parse` that no classes from `System.Text` were in use in this file.
