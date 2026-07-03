## YYYY-MM-DD - Scribe_Collections edge case in ModSettings
Scribe_Collections.Look sets the target collection to null if the XML element is missing or empty during the LoadingVars phase. To prevent null reference errors, always perform null checks and re-initialize these collections inside an if (Scribe.mode == LoadSaveMode.PostLoadInit) block after the Scribe calls.
