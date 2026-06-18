## $(date +%Y-%m-%d) - Added fail condition to job
**Observation:** Job could loop infinitely.
**Action:** Added FailOn.
**Learning:** Always fail fast in Toils.
