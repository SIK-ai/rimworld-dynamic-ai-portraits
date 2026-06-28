# PR Review

**Status:** Approved

**Summary of Changes:**
Based on the `git show --stat` output, this PR introduces 55 new files to the repository. The additions encompass:
- C# Source files in `Source/` including `PawnStateExtractor.cs`, `CacheManager.cs`, `ModSettings.cs`, `AsyncAIClient.cs`, `HarmonyPatches.cs`, `UI_AIPortraitCard.cs`, and various others handling background removal, video processing, and story engine logic.
- Compiled assemblies (DLLs) for RimWorld versions 1.5 and 1.6 in the `1.5/Assemblies/`, `1.6/Assemblies/`, and `Assemblies/` directories, including `AIPortraits.dll` and ONNX Runtime dependencies.
- Documentation files such as `README.md`, `CHANGELOG.md`, `DEVELOPER.md`, `SCHEDULED_AGENTS.md`, and Korean markdown files.
- Mod configuration files including `About/About.xml`, `About/Icon.png`, and `LoadFolders.xml`.
- Jules journal files (`.jules/bolt.md`, `.jules/palette.md`).
- A `build.bat` script, `.gitignore` file, `flow.html` file, and an ONNX model file (`Models/u2netp.onnx`).
