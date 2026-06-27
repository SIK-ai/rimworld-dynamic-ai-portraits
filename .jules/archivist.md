>> YYYY-MM-DD - Scribe_Collections null fallback fix
**Finding:** Scribe_Collections.Look can leave collection variables as null if their corresponding XML node is missing in the save data.
**Action:** Moved collection null checks and instantiations to occur inside the `if (Scribe.mode == LoadSaveMode.PostLoadInit)` block to ensure they correctly fall back to default empty collections upon loading.
