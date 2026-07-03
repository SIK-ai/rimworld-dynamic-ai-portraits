## YYYY-MM-DD - Ensure unconditional logs and silent catch blocks are sanitized

**Vulnerability:** Found multiple instances of unconditional `Log.Message` that would spam production console and `catch` blocks ignoring errors without logging them properly.
**Learning:** It's important to use `if (Prefs.DevMode) Log.Message(...)` for all debug logs, and replace silent `catch { }` blocks with `catch (Exception ex) { Log.WarningOnce(..., unique_id); }`.
**Action:** Replaced unconditional `Log.Message` throughout the `Source/` directory with `if (Prefs.DevMode) Log.Message`. Changed empty `catch { }` to `catch (Exception ex)` and logged `WarningOnce` with a unique ID to prevent console spam but still retain the error information. Validated via bracket checking script to ensure no syntax errors were introduced.
