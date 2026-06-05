## 2024-05-20 - [GC allocation reduction]
**Action:** Replaced foreach loops and LINQ with for loops in StoryLogTracker.PollNativeLogs().
**Learning:** LINQ is elegant but deadly in RimWorld Ticking. Replaced with for loops to reduce GC pressure.
