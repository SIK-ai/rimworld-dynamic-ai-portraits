## Unity GUI Best Practices

- **Manual Hover States:** Unlike standard UI frameworks, custom interactive elements drawn with primitive boxes (`Widgets.DrawBoxSolid`) and `Widgets.ButtonInvisible` do not receive automatic hover highlights. Always inject `Widgets.DrawHighlightIfMouseover(rect)` beneath the transparent button call to provide visual responsiveness.
- **Sound Feedback:** Standard `Widgets.ButtonText` calls play a sound automatically. `Widgets.ButtonInvisible` does not. When using an invisible overlay button for interaction, always manually append `SoundDefOf.Click.PlayOneShotOnCamera(null);` to provide auditory confirmation to the user.
- **Global State Restoration:** RimWorld's UI framework globally mutates settings when assigned (e.g., `Text.Font`, `Text.Anchor`, `GUI.color`). Always cache their previous values and restore them within a `finally` block to prevent leakage to subsequent UI drawing routines in the event of an exception during layout calculation or drawing.
