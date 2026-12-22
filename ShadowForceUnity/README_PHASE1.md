# SHADOW FORCE: CITY UNDER PRESSURE — Phase 1 Setup Guide

This folder contains the **complete Phase 1 modular C# foundation** for **Shadow Force: City Under Pressure** (Unity 2D, Android & Windows PC).

> **Honest asset note:** This scaffold contains working C# scripts and architecture documentation. Binary Unity artifacts (`.unity` scenes, `.meta` files, `.controller` Animator graphs, original PNG silhouette sprites, rain/fog textures, TMP font assets, and original audio clips) must be created/imported inside Unity Editor — none are faked here.

---

## 1. Visual Palette (Exact Hex Tokens)

| Token | Hex | Usage |
| :--- | :--- | :--- |
| Primary Background | `#080B12` | Night sky, splash screen, deep overlays |
| Secondary Background | `#101827` | Cards, panels, mission tiles, HUD backing |
| Primary Neon Blue | `#00B7FF` | Selected borders, active buttons, siren pulse A |
| Emergency Red | `#FF334F` | Urgent badges, siren pulse B, alerts |
| Success Green | `#25D98B` | Completed objectives, XP rewards, positive feedback |
| Main Text | `#F4F7FF` | Headings, labels, buttons |
| Secondary Text | `#8793A8` | Subtitles, metadata, hints |

---

## 2. Folder Structure

```text
ShadowForceUnity/
├── README_PHASE1.md
└── Assets/
    └── ShadowForce/
        └── Scripts/
            ├── Core/
            │   ├── GameManager.cs          (State machine, pause, scene loading, Android 60fps)
            │   ├── InputManager.cs         (New Input System + Legacy fallback + Touch hooks)
            │   ├── SaveManager.cs          (Local JSON save/load at persistentDataPath)
            │   └── AudioManager.cs         (Music, ambience, SFX independent volume control)
            ├── Player/
            │   ├── PlayerController.cs     (2D walk/run/jump, coyote time, jump buffer, flip)
            │   ├── PlayerCombatController.cs (Punch/Kick/Block/Dodge/Interact events & cooldowns)
            │   └── PlayerAnimationController.cs (Null-safe Animator bridge)
            ├── Missions/
            │   ├── MissionData.cs          (ScriptableObject for all 7 mission definitions)
            │   └── MissionManager.cs       (Mission list with built-in 7-mission defaults)
            ├── UI/
            │   ├── UIAnimator.cs           (Native unscaled-time Fade, ScalePop, SlideIn)
            │   ├── UIManager.cs            (Splash, Main Menu, Mission Select, HUD, Pause, Modal)
            │   ├── VirtualJoystick.cs      (Responsive Android thumbstick -> InputManager)
            │   └── MissionCardUI.cs        (Prefab binder for one MissionData card)
            └── World/
                ├── ParallaxCityLayer.cs    (Skyline/clouds/lights parallax + menu idle drift)
                ├── SirenLightPulse.cs      (Alternating #00B7FF / #FF334F emergency glow)
                ├── CameraFollow2D.cs       (SmoothDamp follow with look-ahead & X bounds)
                └── ObjectPool.cs           (Reusable pool for rain splashes & hit FX)
```

---

## 3. Unity Project Prerequisites

1. Open **Unity Hub** → Create a **2D (Built-in Render Pipeline)** project (Unity **2022.3 LTS** or **Unity 6**).
2. Copy the `Assets/ShadowForce/` folder from here into your Unity project's `Assets/`.
3. Install **TextMeshPro** (import TMP Essential Resources when prompted).
4. Optional: install **Input System** package (`InputManager.cs` automatically uses `#if ENABLE_INPUT_SYSTEM` and falls back to the legacy Input Manager if not installed).

---

## 4. Exact Scene Hierarchies & Component Setup

### Scene 1: `01_MainMenu.unity`
Add to **Build Settings** at index `0`.

```text
01_MainMenu
├── Main Camera                 (Background #080B12, Orthographic Size 5)
├── Systems                     (Empty GameObject)
│   ├── GameManager             [GameManager.cs] (mainMenuScene="01_MainMenu", cityPatrolScene="02_CityPatrol")
│   ├── InputManager            [InputManager.cs]
│   ├── SaveManager             [SaveManager.cs]
│   ├── AudioManager            [AudioManager.cs] + 3 child AudioSources (Music, Ambience, SFX)
│   └── MissionManager          [MissionManager.cs] (leave list empty to use built-in 7 defaults!)
├── CityBackground              (Empty GameObject)
│   ├── CloudsLayer             [SpriteRenderer, ParallaxCityLayer.cs: parallax=0, idleDrift=0.18]
│   ├── FarSkyline              [SpriteRenderer, ParallaxCityLayer.cs: parallax=0, idleDrift=0.08]
│   ├── RainParticles           [ParticleSystem — angled falling white streaks, low alpha]
│   ├── SirenGlowOverlay        [SpriteRenderer, SirenLightPulse.cs]
│   └── SilhouetteOfficerHero   [SpriteRenderer — black officer silhouette standing foreground]
├── Canvas                      [Canvas: Screen Space Overlay | CanvasScaler: Scale With Screen Size 1920x1080, Match 0.5]
│   ├── SplashPanel             [CanvasGroup] (logo + loading bar)
│   ├── MainMenuPanel           [CanvasGroup]
│   │   ├── TitleGroup          (SHADOW FORCE / CITY UNDER PRESSURE) -> assign to UIManager.titleTransform
│   │   └── ButtonsColumn       -> assign all 7 RectTransforms to UIManager.menuButtons[]
│   │       ├── BtnStartMission   -> UIManager.OpenMissionSelect()
│   │       ├── BtnTraining       -> UIManager.OpenTraining()
│   │       ├── BtnInvestigation  -> UIManager.OpenInvestigationInfo()
│   │       ├── BtnCityOps        -> UIManager.OpenCityOpsInfo()
│   │       ├── BtnSolutionLab    -> UIManager.OpenSolutionLabInfo()
│   │       ├── BtnProfile        -> UIManager.OpenProfileInfo()
│   │       └── BtnSettings       -> UIManager.OpenSettingsInfo()
│   ├── MissionSelectPanel      [CanvasGroup]
│   │   ├── ScrollView/Content  -> assign to UIManager.missionCardsContainer
│   │   └── BtnBack             -> UIManager.OpenMainMenu()
│   └── InfoModalPanel          [CanvasGroup] (Title TMP, Body TMP, Close -> UIManager.CloseInfoModal())
├── UIController                [UIManager.cs] (wire all CanvasGroups & MissionCard prefab)
└── EventSystem                 (StandaloneInputModule or InputSystemUIInputModule)
```

### Scene 2: `02_CityPatrol.unity`
Add to **Build Settings** at index `1`.

```text
02_CityPatrol
├── Main Camera                 [CameraFollow2D.cs] (target = Player, minX=-6, maxX=36)
├── ParallaxBackdrop
│   ├── Clouds                  [ParallaxCityLayer.cs: factor=0.1, idleDrift=0.12]
│   ├── FarSkyline              [ParallaxCityLayer.cs: factor=0.22]
│   ├── MidBuildings            [ParallaxCityLayer.cs: factor=0.45]
│   └── RainSystem              [ParticleSystem]
├── Ground                      [BoxCollider2D, Layer = "Ground"]
│   └── SidewalkTiles           (dark asphalt #101827 + subtle wet reflection highlights)
├── StreetProps
│   ├── SirenGlow               [SpriteRenderer, SirenLightPulse.cs]
│   └── FXPool                  [ObjectPool.cs] (assign rain splash prefab later)
├── Player                      (Tag = "Player")
│   ├── [Rigidbody2D]           (Gravity Scale = 3, Freeze Rotation Z = ON, Collision Detection = Continuous)
│   ├── [CapsuleCollider2D]
│   ├── [PlayerController.cs]   (groundLayer = "Ground", groundCheck = GroundCheck, visualRoot = Visuals)
│   ├── [PlayerCombatController.cs]
│   ├── [PlayerAnimationController.cs] (animator = Visuals)
│   ├── GroundCheck             (Empty child positioned at player feet)
│   └── Visuals                 (SpriteRenderer #000000 silhouette + optional Animator)
└── HUDCanvas                   [CanvasScaler 1920x1080]
    ├── HUDPanel                [CanvasGroup]
    │   ├── MissionObjectiveTMP
    │   └── BtnPause            -> UIManager.OnPauseClicked()
    ├── TouchControlsRoot       -> assign to UIManager.touchControlsRoot
    │   ├── VirtualJoystick     [VirtualJoystick.cs] (Background + Handle RectTransforms)
    │   ├── BtnJump             -> InputManager.TriggerJump()
    │   ├── BtnPunch            -> InputManager.TriggerPunch()
    │   ├── BtnKick             -> InputManager.TriggerKick()
    │   ├── BtnBlock            (EventTrigger PointerDown/Up -> InputManager.SetTouchBlock(true/false))
    │   └── BtnInteract         -> InputManager.TriggerInteract()
    └── PausePanel              [CanvasGroup] (Resume -> OnPauseClicked(), Menu -> OnReturnToMenuClicked())
```

---

## 5. Animator Parameters (`Player.controller`)

| Parameter | Type | Driven By |
| :--- | :--- | :--- |
| `Speed` | Float | `PlayerController.HorizontalSpeed` |
| `IsRunning` | Bool | `PlayerController.IsRunning` |
| `IsGrounded` | Bool | `PlayerController.IsGrounded` |
| `VerticalVelocity` | Float | `Rigidbody2D.velocity.y` |
| `IsBlocking` | Bool | `PlayerCombatController.IsBlocking` |
| `Punch`, `Kick`, `Dodge`, `Interact` | Trigger | `PlayerCombatController` events |

*(All calls in `PlayerAnimationController` are null-safe, so Phase 1 runs without errors even before clips are created.)*

---

## 6. Build Settings (Android & Windows PC)

- **Windows PC:** Platform `Windows x86_64`, Resolution `1920x1080` resizable, Fullscreen Windowed.
- **Android:** Platform `Android`, Texture Compression `ASTC`, Scripting Backend `IL2CPP`, Target `ARM64`, Landscape Left/Right orientation, Minimum API `24+`.
- **Testing Tip:** Toggle `InputManager.forceTouchControlsInEditor = true` to test the mobile virtual joystick and buttons right inside Unity Editor Play Mode.

---

## 7. Missing Assets Checklist (To Create / Source Next)

- Original black silhouette police officer sprite sheet (Idle, Walk, Run, Jump, Punch, Kick, Block, Dodge, Interact, Hurt, Victory, Defeat)
- Nighttime city parallax PNG layers (clouds, far skyline, mid buildings, street lamps)
- Mission card thumbnail illustrations (7 original scenes)
- Original audio clips (menu music, city rain ambience, distant traffic, radio chirp, UI clicks, SFX)
- `MissionCard.prefab` & 7 `MissionData` ScriptableObject assets (`Create > Shadow Force > Mission Data`)

---

## 8. Phase 1 Test Checklist

- [ ] Splash fades into Main Menu; title scales in and 7 buttons slide in sequentially.
- [ ] All 7 Mission Cards populate in **START MISSION** (with `M01_TRAFFIC` & `M02_MISSING` unlocked).
- [ ] Launching `02_CityPatrol` lets the player walk (`A/D`/Arrows), run (`Shift`), jump (`Space`) with smooth camera follow & city parallax.
- [ ] Touch joystick & mobile buttons move/jump/block/action when `forceTouchControlsInEditor` is enabled.
- [ ] `Escape` / Pause button cleanly pauses (`Time.timeScale = 0`) and animates UI without freezing.
- [ ] `shadowforce_save.json` writes cleanly in `Application.persistentDataPath`.

**Next Step:** Reply when ready for **Phase 2** (Traffic Crisis playable mission, civilian/vehicle scripts, interactables & objectives!).
