## 2024-06-28 - Cross-mod compatibility checks
**Vulnerability:** Missing support for Humanoid Alien Races and Combat Extended.
**Learning:** HAR xenotypes are often ignored if `pawn.genes` is null, defaulting to "human", and CE loadout gear (backpacks/ammo pouches) pollutes the visual prompt.
**Prevention:** Added defensive checks using `ModLister.GetActiveModWithIdentifier` to explicitly support these mods.
