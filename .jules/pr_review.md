# PR Review

**Status:** Approved

**Summary:**
Based on the `git show --name-only` output, this change introduces or modifies 55 files. The modifications include:
- Addition of compiled assemblies (`.dll` files) for RimWorld 1.5, 1.6, and a general `Assemblies/` directory, including `AIPortraits.dll` and dependencies like `onnxruntime.dll` and `Microsoft.ML.OnnxRuntime.dll`.
- Creation of the core C# source code in `Source/`, including components like `AsyncAIClient.cs`, `BackgroundRemover.cs`, `PawnStateExtractor.cs`, `PromptCompiler.cs`, and `UI_AIPortraitCard.cs`.
- Addition of the `Models/u2netp.onnx` model file for background removal.
- Addition of documentation and metadata files, including `README.md`, `DEVELOPER.md`, `CHANGELOG.md`, an instructional markdown file (Korean usage guide), `About/About.xml`, `LoadFolders.xml`, and `SCHEDULED_AGENTS.md`.
- Creation of `.jules/bolt.md` and `.jules/palette.md` journals, along with `.gitignore`, `build.bat`, and `flow.html`.
