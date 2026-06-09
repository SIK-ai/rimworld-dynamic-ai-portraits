## 2026-06-09 - Replaced foreach loops in UI_StoryBook.DoWindowContents
**Learning:** foreach loops on Lists in hot paths like DoWindowContents cause enumerator allocations.
**Action:** Changed foreach (var el in elements) to for (int i = 0; i < elements.Count; i++) inside UI_StoryBook.cs DoWindowContents.
