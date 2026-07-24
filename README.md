# Jump Chain 🐸
### Production-Ready 3D Mobile Platformer — Unity 6 LTS

> A polished casual puzzle platformer built across 4 development phases,
> ready for Google Play Store and App Store submission.

---

## Quick Start in Unity

### 1. Open the project
```
Unity Hub → Add → select this folder → Open with Unity 6 LTS
```

### 2. Run setup wizards in order
```
JumpChain → Run Full Setup         (Phase 1 — base project)
JumpChain → Run Phase 2 Setup      (obstacles, VFX, animation)
JumpChain → Run Phase 3 Setup      (shop, skins, achievements)
JumpChain → Run Phase 4 Setup      (ads, analytics, build config)
```

### 3. Open SplashScreen scene → Press ▶ Play

---

## Project Stats

| Metric | Value |
|--------|-------|
| Total C# Scripts | 170+ |
| Phases | 4 |
| Obstacle Types | 15 |
| Player Skins | 15 |
| Worlds | 10 |
| Levels (designed) | 10 (scalable to 1000+) |
| Target FPS | 60 |
| Platforms | Android, iOS |

---

## Architecture Overview

```
Assets/Scripts/
├── Ads/                 AdsManager, AdsConfig, RewardedAdButton
├── Achievements/        AchievementManager, AchievementData, AchievementUI
├── Analytics/           AnalyticsManager (Firebase), CrashReporter (Crashlytics)
├── Camera/              CameraController, CameraControllerV2 (trauma shake)
├── DailyReward/         DailyRewardManager (30-day), DailyRewardUI
├── Environment/         AnimatedGrass, TreeSway, FlyingBird, Butterfly, River, Fog
├── Gameplay/
│   ├── Obstacles/       14 obstacle types (blade, laser, hammer, portal...)
│   ├── CoinPickupV2     Glowing coins with float text
│   ├── GemPickup        Premium crystal gems
│   ├── GameBalanceConfig SO — single source of truth for all balance values
│   ├── DailyEventManager Rotating time-limited events
│   └── ContinueAfterDeathSystem  Rewarded ad revival
├── Levels/              LevelData SO, LevelController, SceneList, Bootstraps
├── LuckySpin/           LuckySpinManager (weighted), LuckySpinUI (animated wheel)
├── Managers/            GameManager, SaveManager (encrypted), AudioManager, VFXManager...
├── Missions/            MissionManager (daily+weekly), MissionUI
├── Platform/            PlayGamesManager (GPGS), LeaderboardManager, NotificationManager
├── Player/              PlayerController, PlayerAnimatorV2, DoubleJump, PlayerTrail
├── Shop/                ShopManager, ShopUI (3D preview), SkinApplier, 4 data SOs
├── UI/                  24 UI components — HUD, menus, loading, profile, victory
├── Utilities/           EasingFunctions, MemoryManager, PhysicsOptimizer,
│                        AsyncSceneLoader, BuildConfig, GameJuiceManager...
└── WorldMap/            WorldMapController, WorldMapNode
```

---

## Manager Dependency Graph

```
SaveManager ←── PlayerProgressManager
     ↑               ↑
 ShopManager     GameManager ──→ AchievementManager
     ↑               ↑               ↑
 GemManager     LevelManager    MissionManager
     ↑               ↑
 DailyReward    AdsManager ──→ AnalyticsManager
 LuckySpin           ↑
                PlayGamesManager ──→ LeaderboardManager
```

---

## Phase Summary

### Phase 1 — Core Game
- Frog character with auto-run, jump, lane change
- 10 playable levels (Forest World)
- 7 scene pipeline (Splash → MainMenu → LevelSelect → Gameplay → Victory/GameOver)
- Audio, VFX, Camera, UI foundation
- PlayerPrefs persistence

### Phase 2 — Obstacles & Polish  
- 15 obstacle types (rotating blades, lasers, fire, portals, ice, mud, wind...)
- Double jump, player trail, speed modifier
- CameraControllerV2 (Perlin trauma shake, victory orbit, death slow-mo)
- Phase 2 VFX (15 particle types), Phase 2 materials
- CoinPickupV2 (glow + emission), GemPickup (crystal)
- CoinManager + GemManager with events
- Animated environment (grass, trees, birds, butterflies, river, sun rays, fog)

### Phase 3 — Meta Game
- Shop system (5 categories, 3D preview, buy/equip)
- 15 frog skins with material swap + animator override
- 11 accessories (hats, glasses, back items) with bone attachment
- Achievement system (15 achievements, GPGS sync)
- 30-day reward calendar with legendary Day 30 reward
- Lucky spin wheel (10 prizes, weighted, smooth deceleration)
- Daily + Weekly missions
- 10 worlds (Forest → Jungle Temple)
- World map with animated nodes
- Encrypted save system (AES-128 + HMAC-SHA256)
- Settings V2 (quality, language, notifications, cloud sync)
- Player Profile (XP, stats, GPGS)
- Glassmorphism UI panels, particle backgrounds

### Phase 4 — Production Ready
- Google Mobile Ads integration (banner, interstitial, rewarded, app open)
- Game balance config ScriptableObject
- Continue-after-death (rewarded ad revival)
- Firebase Analytics (20+ events auto-tracked)
- Firebase Crashlytics (crashes, breadcrumbs, low-memory)
- Google Play Games Services (sign-in, achievements, leaderboards, cloud save)
- Push notifications (daily, spin, comeback, weekend)
- Game Juice (screen flash, hit stop, chromatic aberration, vignette, slow-mo)
- Memory Manager (pressure monitoring, proactive trim)
- Particle Budget Manager (priority culling per quality tier)
- Physics Optimizer (timestep, broadphase, layer matrix)
- Async Scene Loader with loading screen integration
- Sprite Atlas builder (ASTC/ETC2)
- Build Config wizard (Android AAB + iOS with IL2CPP, ARM64, minify)
- Pre-build safety checks (test mode, google-services.json)

---

## Scripting Define Symbols

Add to **Project Settings → Player → Scripting Define Symbols** after installing each SDK:

| Symbol | SDK |
|--------|-----|
| `ADMOB` | Google Mobile Ads |
| `FIREBASE` | Firebase Unity SDK |
| `PLAYGAMES` | Play Games Plugin v11+ |
| `UNITY_NOTIFICATIONS` | Unity Mobile Notifications |
| `ADDRESSABLES` | Unity Addressables |

---

## Building for Release

### Android (.aab)
```
JumpChain → Build → Android Release (.aab)
```
Output: `Builds/Android/Release/JumpChain_v1.0.0.aab`

### iOS
```
JumpChain → Build → iOS Release
```
Then archive from Xcode.

**Before any release build:**
1. `AdsConfig.IsTestMode = false`
2. Increment bundle version code
3. Configure keystore

---

## Scene List (Build Settings order)

| Index | Scene |
|-------|-------|
| 0 | SplashScreen |
| 1 | MainMenu |
| 2 | LevelSelection |
| 3 | Gameplay |
| 4 | Settings |
| 5 | WorldMap |

---

## Setup Guides

| Phase | Guide |
|-------|-------|
| Phase 1 | `Assets/Scenes/SceneSetupGuide.md` |
| Phase 2 | `Assets/Scenes/Phase2SetupGuide.md` (in code doc) |
| Phase 3 | `Assets/Scenes/Phase3SetupGuide.md` |
| Phase 4 | `Assets/Scenes/Phase4SetupGuide.md` |

---

## Tech Stack

| Technology | Usage |
|-----------|-------|
| Unity 6 LTS | Engine |
| Universal Render Pipeline (URP) | Rendering |
| C# 10 | Scripting |
| TextMeshPro | All UI text |
| Google Mobile Ads SDK | Monetisation |
| Firebase Analytics | Event tracking |
| Firebase Crashlytics | Crash reporting |
| Play Games Services v11 | Platform features |
| Unity Mobile Notifications | Push notifications |
| Unity Addressables | Asset streaming |
| AES-128 / HMAC-SHA256 | Save encryption |

---

## Extending to 1000+ Levels

1. Create LevelData SOs: `Assets > Create > JumpChain > Level Data`
2. Place in `Assets/Resources/LevelData/`
3. LevelManager auto-loads all from that folder, sorted by LevelNumber
4. No code changes needed — pure data-driven

---

## Code Standards

- **SOLID principles** throughout
- **ScriptableObjects** for all configuration data
- **Event-driven** — managers communicate via UnityEvent/C# events, never direct coupling
- **Object pooling** for coins, gems, VFX, obstacles
- **#if guards** — all SDK calls compile without the SDK installed
- **No magic numbers** — everything in GameBalanceConfig or inspector fields
- **Null-safe** — all cross-manager calls use `?.` operator
- **DontDestroyOnLoad** managers initialised once via bootstrap

---

*Built with Unity 6 LTS | URP | C# | TextMeshPro*
