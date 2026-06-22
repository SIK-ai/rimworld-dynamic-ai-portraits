## 2024-05-24 - Wrapped unconditional logs and sanitized silent catches
**Action:** Wrapped all unconditional `Log.Message` calls in `if (Prefs.DevMode)` across the codebase. Replaced empty `catch { }` blocks and silent catches returning null with `catch (Exception ex)` blocks that log a warning when `Prefs.DevMode` is active.
**Learning:** Found numerous silent catches and unconditional messages spamming the logs. Wrapping them with `Prefs.DevMode` ensures production logs stay clean while still providing context during development.
