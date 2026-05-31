## 2026-05-31 - Log hygiene
**Action:** Wrapped unconditional `Log.Message` calls with `if (Prefs.DevMode)` and added `Log.Warning` to silent `catch (Exception)` blocks.
**Learning:** Found and sanitized multiple noisy logs and silent exceptions that made debugging difficult.
