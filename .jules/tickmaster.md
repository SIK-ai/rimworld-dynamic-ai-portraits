## YYYY-MM-DD - Cache TicksGame in StoryOrchestrator tick loop
**Vulnerability:** Calling `Find.TickManager.TicksGame` multiple times per tick frame causes redundant property evaluation.
**Learning:** Assign the property lookup to a local variable to avoid redundant property evaluations within the same tick frame.
**Prevention:** In loops where modulo operations on `Find.TickManager.TicksGame` are performed repeatedly, assign to an `int` first.
