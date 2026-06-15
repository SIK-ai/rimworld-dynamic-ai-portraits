## 2026-06-15 - Code hygiene: Unused using removal
**Action:** Removed unused `using System.Collections.Generic;` from `Source/StoryEngine/StoryArtDirector.cs`.
**Learning:** In C#, even if collections aren't explicitly declared, their usage might be implicitly referenced via other generic types, but in this specific file, a manual check confirmed no `List`, `Dictionary`, `HashSet`, `Queue`, or `Stack` were being utilized. Verified using automated script checks and syntax validation.
