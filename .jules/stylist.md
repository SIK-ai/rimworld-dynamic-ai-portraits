## YYYY-MM-DD - Use try-finally for Text.Anchor
**Learning:** Restoring global properties like `Text.Anchor` without a `finally` block leaves the GUI state vulnerable to exceptions thrown during drawing.
**Action:** Wrapped the label drawing in `Source/ModSettings.cs` in a `try...finally` block.
