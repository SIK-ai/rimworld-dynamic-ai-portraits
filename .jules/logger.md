## YYYY-MM-DD - Initial Journal Entry
**Vulnerability:** Many unconditional Log.Message and silent catch blocks found in AsyncAIClient.cs and other files.
**Learning:** We need to wrap debug logs in `if (Prefs.DevMode)` and sanitize `catch(Exception)` blocks by binding the exception and logging via `Log.WarningOnce` or `Log.ErrorOnce`.
**Action:** Starting cleanup process.
