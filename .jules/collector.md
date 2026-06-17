## 2026-06-17 - Refactor OnGUI foreach loops in UI_StoryBook
**Observation:** `UI_StoryBook.DoWindowContents` uses `foreach` loops over the `elements` List every frame, which causes GC allocation churn.
**Action:** Replaced the `foreach` loops with `for` loops and cached the list element access inside the loop.
**Learning:** Even simple `foreach` loops over Lists cause enumerator allocations in Unity IMGUI/C# 5, leading to frame stutters in heavily populated UI windows.
