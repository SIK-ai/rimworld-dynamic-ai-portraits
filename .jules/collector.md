
## 2026-06-04 - UI DoWindowContents GC Allocation Reduction
**Action:** Replaced LINQ and `foreach` with `for` loops in hot path UI rendering methods (`UI_StoryBook.DoWindowContents`), and eliminated frame-by-frame instantiation of `Dictionary<string, List<SavedPortrait>>` and `List<SavedPortrait>` in `ModSettings.DrawPawnGallery` by using a static scratchpad list (`scratchActivePortraits`) that gets `.Clear()`ed and reused.
**Learning:** `DoSettingsWindowContents` and `DoWindowContents` execute per-frame similar to `OnGUI` in RimWorld IMGUI. Refactoring frame-by-frame collection instantiations to static scratchpads drastically reduces GC churn.
