## 2024-05-18 - Sanitize Log.Message and Catch Blocks

**Observation:**
I scanned the codebase for unconditional Log.Message calls and empty or silent catch (Exception) blocks which could spam logs or hide important errors.

**Action:**
1. Wrapped all occurrences of Log.Message with if (Prefs.DevMode) to ensure they only output during developer mode.
2. Replaced completely silent catch (Exception) { } and catch (Exception) { return null; } blocks with a developer warning if (Prefs.DevMode) Log.Warning("[Dynamic AI Portraits] Ignored exception: " + ex.Message);.

**Learning:**
Logging hygiene prevents spam for end-users while retaining valuable debugging details for developers. Silent catches should be audited to at least warn in DevMode so issues can be diagnosed.
