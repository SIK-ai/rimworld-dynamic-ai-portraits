Status: Approved

Summary of changes:
This PR introduces the Dynamic AI Portraits mod for RimWorld 1.5/1.6, adding 55 new files including source code (`Source/*.cs`), pre-compiled assemblies (`1.5/Assemblies/`, `1.6/Assemblies/`, `Assemblies/`), a model file (`Models/u2netp.onnx`), and documentation (`README.md`, `DEVELOPER.md`, `CHANGELOG.md`, `사용방법.md`). The core functionality is implemented via multiple C# classes managing async API communication (`AsyncAIClient.cs`), pawn state extraction (`PawnStateExtractor.cs`), background removal (`BackgroundRemover.cs`, `U2NetRemover.cs`), UI elements (`UI_AIPortraitCard.cs`, `StoryEngine/*.cs`), and Harmony patches (`HarmonyPatches.cs`).
