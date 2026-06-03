
## 2026-06-03 - [Log hygiene]
**Action:** Wrapped all unconditional `Log.Message` calls and silent `catch (Exception)` blocks in `if (Prefs.DevMode)` checks.
**Learning:** Unconditional logging and silent swallows obscure valid debug information and spam the production logs. Context must be provided via dev mode.
