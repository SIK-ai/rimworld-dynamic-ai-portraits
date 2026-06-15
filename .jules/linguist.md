## 2026-06-15 - Translate Harmony Patches UI Strings
**Observation:** Found hardcoded English strings ("Making alive..." and "Click \u21bb to animate") used in Widgets.Label calls within Source/HarmonyPatches.cs.
**Action:** Moved the strings to Languages/English/Keyed/AIPortraits_English.xml with appropriate keys (AIPortraits_MakingAlive, AIPortraits_ClickToAnimate) and converted the C# unicode escape \u21bb to the XML entity &#x21bb;. Refactored the C# code to use the .Translate() method.
