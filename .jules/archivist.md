## 2026-05-31 - Scribe_Collections.Look Working Lists
**Learning:** Scribe_Collections.Look for dictionaries requires explicit working lists (ref keys, ref values) to function properly without error, and dictionary null-checking must be placed safely inside LoadSaveMode.PostLoadInit.
**Action:** Added working list fields for all dictionaries in AIPortraitsSettings and moved null initialization inside the PostLoadInit block.
