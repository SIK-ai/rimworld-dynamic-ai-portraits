## YYYY-MM-DD - Replace foreach in UI_StoryBook.cs with for loop
**Learning:** `UI_StoryBook.cs` used `foreach` loops in the hot path `DoWindowContents`. This causes memory allocations on every frame.
**Action:** Replaced `foreach (var el in elements)` with `for (int i = 0; i < elements.Count; i++)` to reduce memory allocations.
