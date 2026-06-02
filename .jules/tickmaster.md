## 2026-06-02 - Stagger tick checks to prevent CPU spikes
**Action:** Changed tick offsets in `StoryOrchestrator.cs` from `0` to prime numbers (`17` and `37`).
**Learning:** Using `0` as an offset aligns calculation with core engine `TickRare` or `TickLong` batches leading to CPU spikes. Using a prime number distributes the calculation to idle frames.
