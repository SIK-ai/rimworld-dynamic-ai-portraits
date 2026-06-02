## $(date +%Y-%m-%d) - Log hygiene
**Action:** Wrapped unconditional `Log.Message` calls in `if (Prefs.DevMode)` across the codebase to prevent debug log spam in production code.
**Learning:** Found several `Log.Message` calls detailing prompt content, initialization successes, file paths, and external API requests that would clutter the logs for regular users without providing actionable information outside of a debug context.
**Action:** Replaced silent `catch (Exception) { }` blocks in `Source/PawnStateExtractor.cs` and `Source/ModSettings.cs` with `catch (Exception ex) { if (Prefs.DevMode) Log.Warning(...) }`
**Learning:** Found several silent catch blocks designed to swallow errors during non-critical operations (like pawn state extraction or reading a cached log text file). Added DevMode warnings so developers can still see what went wrong without penalizing the end user.
