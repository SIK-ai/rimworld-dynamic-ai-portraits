## YYYY-MM-DD - [GC allocation reduction in UI hot paths]
**Observation:**
- `pawn.ThingID` was allocating a new string on every frame because it performs string concatenation under the hood (`def.defName + thingIDNumber.ToString()`). This is highly problematic when called continuously in UI methods like `AIPortraitsManager.GetActiveKeyForFraming`.
- `GetPortraitTexture` allocated `new[] { "portrait", "bodyshot", "special" }` every frame and iterated over it using `foreach` (which creates an enumerator object).

**Action:**
- Added a `thingIdCache` keyed by integer `pawn.thingIDNumber` to cache and return the `ThingID` string.
- Replaced `pawn.ThingID` with `AIPortraitsManager.GetCachedThingID(pawn)` across all `.cs` files.
- Moved the `allFramings` inline string array to a static `readonly` field `CachedFramings`.
- Swapped the `foreach` iteration to a `for` loop over `CachedFramings`.
