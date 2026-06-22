## 2024-05-24 - Variable naming casing corrections
**Observation:** `BackgroundRemover.cs` contained several private const fields named in PascalCase (`ChromaStrict`, etc.).
**Action:** Changed private fields to camelCase (`chromaStrict`, etc.) according to the Ludeon style conventions.
**Learning:** In Ludeon coding style, even constant fields should be camelCase rather than PascalCase.
