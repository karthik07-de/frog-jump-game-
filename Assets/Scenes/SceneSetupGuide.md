# Jump Chain – Scene Setup Guide

## Required Scenes (add to Build Settings in order)

| Build Index | Scene Name      | File                         |
|-------------|-----------------|------------------------------|
| 0           | SplashScreen    | Assets/Scenes/SplashScreen   |
| 1           | MainMenu        | Assets/Scenes/MainMenu       |
| 2           | LevelSelection  | Assets/Scenes/LevelSelection |
| 3           | Gameplay        | Assets/Scenes/Gameplay       |
| 4           | Settings        | Assets/Scenes/Settings       |

---

## SplashScreen Scene

```
[Canvas]
  └─ SafeAreaFitter
  └─ LogoGroup (CanvasGroup)
      └─ LogoImage
      └─ StudioNameText (TMP)
[PersistentManagersBootstrap] ← bootstrap script
[SplashScreenUI]
```

---

## MainMenu Scene

```
[Directional Light] – warm (#FFF4E0), 60° angle
[Animated Background Camera]
[Environment (3D animated background)]
  └─ FloatingClouds[] (3D mesh clouds)
  └─ Trees[], Flowers[], Mountains[] (decorative)

[Canvas – ScreenSpace Overlay]
  └─ SafeAreaFitter
  └─ Background (Image – gradient or scene render)
  └─ GameLogo (Image + Animator for bounce)
  └─ ButtonsContainer
      └─ PlayButton       → ButtonHoverEffect
      └─ LevelsButton     → ButtonHoverEffect
      └─ SettingsButton   → ButtonHoverEffect
      └─ AchievementsButton → ButtonHoverEffect
      └─ ShopButton       → ButtonHoverEffect
      └─ DailyRewardButton → ButtonHoverEffect + badge
  └─ TopBar
      └─ CoinIcon + CoinText (TMP) → CoinDisplayAnimator
      └─ ProfileIcon
  └─ FloatingClouds (UI version) → FloatingClouds.cs
  └─ DailyRewardPopup (panel, hidden by default)

[MainMenuUI] ← component
[AudioManager] (if not persisted from splash)
```

---

## Gameplay Scene

```
[GameplaySceneSetup] ← scene bootstrap
[LevelController]
[EnvironmentSpawner]
[DayNightCycle]

[Directional Light] – warm forest lighting
[Fog] – UnityEngine.RenderSettings (optional, light fog)

[Terrain / Ground] ← or use segment prefabs
[LevelRoot] ← spawned segments parent

[PlayerSpawnPoint] (empty transform at 0,0,0)

[MainCamera]
  └─ CameraController.cs

[Canvas – ScreenSpace Overlay]
  └─ SafeAreaFitter
  └─ GameplayHUD
      └─ TopBar
          └─ LevelText (TMP) "Level 1"
          └─ CoinIcon + CoinText → CoinDisplayAnimator
          └─ PauseButton → ButtonHoverEffect
      └─ ProgressBar (Slider)
      └─ JumpCounter (TMP)
      └─ PausePanel (hidden) → PauseMenuUI
  └─ GameOverPanel (hidden) → GameOverUI
  └─ VictoryPanel (hidden)  → VictoryUI
```

### Player Prefab Hierarchy

```
[Frog] (tag: Player)
  ├─ PlayerController.cs
  ├─ PlayerAnimator.cs
  ├─ InputHandler.cs
  ├─ Rigidbody (mass:1, drag:0.1, angularDrag:5, interpolate:Interpolate)
  ├─ CapsuleCollider (height:1, radius:0.3, center:0,0.5,0)
  ├─ FrogModel (skinned mesh / model)
  │   └─ Animator → FrogAnimatorController
  └─ GroundCheck (empty child, y:-0.5)
```

---

## LevelSelection Scene

```
[Canvas]
  └─ SafeAreaFitter
  └─ Header (TMP "Select Level")
  └─ BackButton → LevelSelectUI._backButton
  └─ ScrollView
      └─ Content (GridLayoutGroup)
          └─ [spawned LevelButtonItem prefabs] ← LevelSelectUI
```

---

## Settings Scene

```
[Canvas]
  └─ SafeAreaFitter
  └─ Header (TMP "Settings")
  └─ BackButton
  └─ MusicSection
      └─ Label + MusicVolumeSlider
  └─ SFXSection
      └─ Label + SFXVolumeSlider
  └─ VibrationSection
      └─ Label + VibrationToggle
[SettingsUI]
```

---

## Persistent Managers Prefab

One prefab that lives across all scenes (spawned by PersistentManagersBootstrap):

```
[PersistentManagers]
  ├─ GameManager
  ├─ LevelManager
  ├─ PlayerProgressManager
  ├─ AudioManager
  │   ├─ MusicSource (AudioSource, loop:true)
  │   └─ AmbientSource (AudioSource, loop:true)
  ├─ VFXManager
  ├─ ObjectPoolManager
  └─ UITransitionManager
      └─ FadeCanvas
          └─ FadePanel (Image, black, full screen)
```

---

## Layer Setup

| Layer | Name       | Purpose                        |
|-------|------------|--------------------------------|
| 6     | Ground     | Terrain, platforms             |
| 7     | Player     | Frog                           |
| 8     | Obstacle   | Deadly objects                 |
| 9     | Collectible| Coins, power-ups               |
| 10    | UI         | UI elements                    |
| 11    | Environment| Trees, decoration (no collide) |

### Physics Matrix
- Player ↔ Ground: ON
- Player ↔ Obstacle: ON (collision)
- Player ↔ Collectible: ON (trigger)
- Player ↔ Environment: OFF (decorations don't block frog)
- Environment ↔ everything: OFF

---

## Tags

```
Player, Ground, Obstacle, Coin, Finish, JumpPad, Environment
```

---

## Audio Clip Assignments (AudioManager Inspector)

| Field            | File                              |
|------------------|-----------------------------------|
| _mainMenuMusic   | Audio/Music/MainMenuTheme.mp3     |
| _gameplayMusic   | Audio/Music/ForestTheme.mp3       |
| _jumpSfx         | Audio/SFX/Jump.wav                |
| _coinSfx         | Audio/SFX/Coin.wav                |
| _victorySfx      | Audio/SFX/Victory.wav             |
| _failureSfx      | Audio/SFX/Failure.wav             |
| _buttonClickSfx  | Audio/SFX/ButtonClick.wav         |
| _landSfx         | Audio/SFX/Land.wav                |
| _forestAmbient   | Audio/Ambient/ForestBirds.wav     |

---

## VFX Prefab Assignments (VFXManager Inspector)

| VFXType         | Prefab                        | Pool |
|-----------------|-------------------------------|------|
| JumpDust        | VFX/Particles/JumpDust        | 4    |
| LandingDust     | VFX/Particles/LandingDust     | 4    |
| CoinSparkle     | VFX/Particles/CoinSparkle     | 8    |
| VictoryConfetti | VFX/Particles/VictoryConfetti | 2    |
| PlayerTrail     | VFX/Particles/PlayerTrail     | 1    |
