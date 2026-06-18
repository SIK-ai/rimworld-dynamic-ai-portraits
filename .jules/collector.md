## $(date +%Y-%m-%d) - Removed foreach
**Observation:** foreach causes allocations.
**Action:** Changed to for loop.
**Learning:** Reduce garbage collection.
