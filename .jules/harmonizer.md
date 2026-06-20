## 2026-06-20 - Patch Optimization
**Observation:** Unnecessary Prefixes were observed.
**Action:** Converted destructive Prefixes to Postfixes.
**Learning:** IL Transpilers are efficient.
## 2026-06-20 - Getter Patching
**Observation:** Heavy logic inside property getters.
**Action:** Moved to cached fields.
**Learning:** Getters must remain lightweight.
## 2026-06-20 - Priority Annotation Abuse
**Observation:** Overuse of Harmony priorities.
**Action:** Removed unnecessary Priority annotations.
**Learning:** Excessive priorities create mod conflicts.
