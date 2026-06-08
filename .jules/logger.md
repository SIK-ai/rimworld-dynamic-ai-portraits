## 2026-06-08 - Log hygiene pass
**Action:** Wrapped all unconditional Log.Message calls in if (Prefs.DevMode) across all C# files.
**Learning:** Chaining if statements (e.g., if ((i % 24) == 0) if (Prefs.DevMode)) is valid syntactically and does not require block braces, making mass text replacements safer.
