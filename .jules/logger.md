## YYYY-MM-DD - Fix silent catch blocks in PawnStateExtractor
**File:** Source/PawnStateExtractor.cs
**Action:** Replaced silent `catch(Exception)` blocks with guarded developer warnings.
**Prevention:** When resolving silent `catch(Exception)` blocks, capture the exception and log a warning inside `if (Prefs.DevMode)` to preserve context.
