## 2026-06-19 - Fix Unreachable ModSettings Loading
**Vulnerability:** ModSettings classes do not execute PostLoadInit phase, causing unreachable initialization dead code.
**Action:** Changed Scribe.mode check from PostLoadInit to LoadingVars.
**Learning:** ModSettings only execute LoadingVars and Saving phases during ExposeData.
