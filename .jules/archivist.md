## 2026-06-03 - Dictionary Scribing and Null Checks
**Learning:** Scribing dictionaries requires explicit working lists for keys and values, and collection null checks must occur inside `Scribe.mode == LoadSaveMode.PostLoadInit`.
**Action:** Added explicit working list references to all `Scribe_Collections.Look` calls and moved initialization of null collections to `PostLoadInit`.
