## 2024-05-20 - [UI enhancement]
**Action:** Wrapped Text.Anchor and Text.Font changes in try...finally blocks to prevent permanent UI state leakage.
**Learning:** Always restore global text properties in a finally block.
