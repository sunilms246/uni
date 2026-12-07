# Unity UI and HUD System

**Implementation Status:** `VERIFIED`  
**Document Purpose:** Document all three UI overlays in `Mynew` — how canvases are created/shared, anchored, styled, and updated at runtime.

---

## 1. HUD Architecture Overview

All UI in `Mynew` uses **Unity uGUI (`Canvas` in `ScreenSpaceOverlay`)** with `CanvasScaler.ScaleMode.ScaleWithScreenSize` targeting `1920x1080` (`matchWidthOrHeight = 0.5f`). No UI Toolkit (`UIDocument`) runtime overlays are used.

```mermaid
flowchart TB
    subgraph Canvas100["MovieSubtitleCanvas (sortingOrder: 100) / Fallback: FireAlarmPromptCanvas"]
        TopLeft["TopLeftObjectivesPanel (ScenarioProgressionManager)\nAnchor: Top-Left (0,1), Pos (35, -25)\nHeader + Item1_Fire + Item2_Gas + Item3_Electric + CompletionBanner"]
        TopRight["VoiceStatusText (VoiceHUDController)\nAnchor: Top-Right (1,1), Pos (-35, -25)\nMIC ACTIVE / PROCESSING / AI SPEAKING / MIC MUTED"]
        BottomSub["SubtitleContainer (VoiceHUDController)\nAnchor: (0.08, 0.04) to (0.92, 0.22)\nPlayerSubtitleText (Cyan, 5.0s) + SystemSubtitleText (Gold, 7.5s)"]
    end

    subgraph CanvasPrompt["FireAlarmPromptCanvas (Built by FireAlarmPromptSetup)"]
        Prompt["PromptText (FireAlarmPromptUI)\nAnchor: Bottom-Center (0.5, 0.2), 400x60\nContextual E/F Action Prompts"]
    end
```

---

## 2. Detailed UI Layers

### 2.1 Top-Left Objectives HUD (`ScenarioProgressionManager.cs` L291–444)
- **Canvas Resolution:** Searches for `MovieSubtitleCanvas`, then `FireAlarmPromptCanvas`, else creates `ScenarioObjectivesCanvas` (`sortingOrder = 95`). In normal execution `VoiceHUDController.Awake()` runs before `ScenarioProgressionManager.Start()`, so `TopLeftObjectivesPanel` parents directly onto `MovieSubtitleCanvas`.
- **Styling:** Pure text (no background panel) with `LegacyRuntime.ttf`, black `Outline` `(2, -2)`, and `Shadow` `(2.5, -2.5)`.
- **Text States:**
  - `Pending`: `○ 1. Fire Outbreak [PENDING]` (`#B0BEC5` / `#CFD8DC`)
  - `InProgress`: `▶ 1. Fire Outbreak [IN PROGRESS]` (`#FFD700{pulseAlpha}` / `#FFFF00`, pulsing every frame via `Mathf.PingPong`)
  - `Completed`: `✔ 1. Fire Outbreak [COMPLETED]` (`#00FF66` / `#99FF66`)
  - Banner: `Progress: X / 3 Completed` → `★ ALL 3 SAFETY DRILLS COMPLETED! ★` when `completedCount == 3`.

### 2.2 Voice Subtitle & Status HUD (`VoiceHUDController.cs` L119–131, L243–409)
- **Cleanup:** `CleanOldUI()` destroys legacy card/box GameObjects (`VoiceStatusBar`, `PlayerCaptionCard`, `SystemCaptionCard`, `VoiceSafetyHUD_Canvas`) if present.
- **Top-Right Mic Indicator (`VoiceStatusText`):**
  - `listening`: Pulsing green dot (`#00FF66{alphaHex}`) + `MIC ACTIVE [V to Mute]`
  - `processing`: Yellow dot (`#FFCC00`) + `PROCESSING...`
  - `speaking`: Blue dot (`#33B5FF`) + `AI SPEAKING [V to Mute]`
  - `muted`: Red dot (`#FF3B30`) + `MIC MUTED [V to Talk]`
- **Movie Subtitles (`SubtitleContainer`):**
  - `PlayerSubtitleText` (fontSize `28`, Bold, `LowerCenter`): `<color=#00E5FF><b>You:</b></color> "..."` (`playerCaptionDuration = 5.0f`).
  - `SystemSubtitleText` (fontSize `30`, Bold, `MiddleCenter`): `<color=#FFD700><b>Safety AI:</b></color> ...` (`systemCaptionDuration = 7.5f`).

### 2.3 Contextual Interaction Prompt (`FireAlarmPromptUI.cs` & `FireAlarmPromptSetup.cs`)
- **Host:** `FireAlarmPromptCanvas` (`PromptText` child, fontSize `32`, white centered at anchor `(0.5, 0.2)`).
- **Important Note:** `FireAlarmPromptSetup.cs` (L42) assigns `"Arial.ttf"` (`Arial.ttf` in Unity 6 may warn/fall back if `LegacyRuntime.ttf` is expected, though `FireAlarmPromptCanvas` is already saved in `SampleScene.unity`).
- **Shared Access:** Five scripts call `FireAlarmPromptUI.Instance.ShowPrompt(...)` and `HidePrompt()`: `EmergencyButtonPress`, `TorchPickup`, `FireExtinguisherInteraction`, `GasLeakScenario`, and `ElectricMCBBox`.

---

## 3. Related Documents

- [ScenarioProgressionManager & VoiceHUDController](../04-WORKING-AND-WORKFLOWS/module-wise-working.md)
- [Input Bindings and Controls](../05-DATABASE-AND-APIS/input-bindings-and-controls.md)
- [Known Issues and Technical Debt](../11-MAINTENANCE-AND-OPERATIONS/known-issues-and-technical-debt.md)
