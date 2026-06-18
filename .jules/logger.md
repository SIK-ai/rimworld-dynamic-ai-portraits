## 2026-06-18 - [Video Matte Log Hygiene]
**Observation:** Unconditional Log.Message calls were spamming during frame processing, a repetitive frame write error lacked Log.WarningOnce, and a silent catch ignored manifest write failures.
**Action:** Wrapped unconditional logs in if (Prefs.DevMode), replaced repetitive Log.Warning with Log.WarningOnce(msg, id), and added a DevMode warning to the silent catch.
**Learning:** Video processing loops generate significant log spam; using WarningOnce prevents console flooding on frame-by-frame errors while DevMode wrapping keeps normal play clean.
