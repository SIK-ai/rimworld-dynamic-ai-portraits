## YYYY-MM-DD - Defensive Prefix Patching
**Vulnerability:** A Harmony Prefix that conditionally returns `false` lacked error handling, which could break the game loop and other mods if an exception occurred.
**Learning:** Adding a `try/catch` block to a Prefix that conditionally skips the original method ensures a fail-silent fallback if an exception is thrown.
**Prevention:** Always wrap risky logic in a Prefix with `try/catch`, log errors using `Verse.Log.WarningOnce`, and return `true` in the catch block to let the original method execute.
