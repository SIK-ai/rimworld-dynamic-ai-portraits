## 2024-06-16 - [Compatibility safety]
**Observation:** `PawnStateExtractor.cs` accesses DLC-specific fields (ideo, genes, royalty, anomaly) without explicitly checking if the respective DLCs are active, potentially causing null references or errors if players don't have the DLCs installed or active.
**Action:** Added `ModsConfig.IdeologyActive`, `ModsConfig.RoyaltyActive`, `ModsConfig.BiotechActive`, and `ModsConfig.AnomalyActive` defensive checks before accessing their respective data.
**Learning:** Always use `ModsConfig.XActive` (or `ModLister.GetActiveModWithIdentifier` for third-party mods) before accessing specific DLC fields to ensure seamless cross-mod/cross-DLC integration.
