# Jump Chain – Phase 4 Setup Guide
## Final Optimization & Play Store Ready

---

## Quick Start
```
JumpChain → Run Phase 4 Setup
```

---

## Complete Script Inventory (Phase 4 — 25 new files)

| Script | Location | Purpose |
|--------|----------|---------|
| `AdsConfig.cs` | Ads/ | SO with all ad unit IDs + frequency rules |
| `AdsManager.cs` | Ads/ | GMA SDK wrapper — banner, interstitial, rewarded, app open |
| `RewardedAdButton.cs` | Ads/ | Drop-on Button component for rewarded ads |
| `AnalyticsManager.cs` | Analytics/ | Firebase Analytics wrapper, auto-hooks game events |
| `CrashReporter.cs` | Analytics/ | Firebase Crashlytics, breadcrumbs, low memory |
| `PlayGamesManager.cs` | Platform/ | GPGS sign-in, achievements, leaderboards, cloud save |
| `PlayGamesConfig.cs` | Platform/ | SO with all GPGS IDs from Play Console |
| `LeaderboardManager.cs` | Platform/ | Score submission, local fallback, sign-in sync |
| `NotificationManager.cs` | Platform/ | Push notifications (daily, spin, comeback, weekend) |
| `SaveSecurityManager.cs` | Managers/ | AES-128 + HMAC-SHA256 save encryption |
| `SaveManagerSecureExtension.cs` | Managers/ | Hooks SaveManager to transparently encrypt/decrypt |
| `GameBalanceConfig.cs` | Gameplay/ | SO — all balance values (economy, physics, difficulty) |
| `ContinueAfterDeathSystem.cs` | Gameplay/ | Rewarded ad continue, countdown timer, player revival |
| `DailyEventManager.cs` | Gameplay/ | Rotating events (Double Coins, Speed Day, etc.) |
| `GameJuiceManager.cs` | Utilities/ | Screen flash, hit stop, chromatic aberration, vignette, slow-mo |
| `MemoryManager.cs` | Utilities/ | Memory pressure monitoring, proactive trim |
| `ParticleBudgetManager.cs` | Utilities/ | Priority-based particle culling per quality tier |
| `AsyncSceneLoader.cs` | Utilities/ | Async scene loading with LoadingScreen integration |
| `PhysicsOptimizer.cs` | Utilities/ | Runtime physics settings for 60FPS mobile |
| `SpriteAtlasBuilder.cs` | Utilities/ | Editor — creates ASTC/ETC2 sprite atlases |
| `BuildConfig.cs` | Utilities/ | Editor — Android AAB/APK + iOS build pipeline |
| `Phase4SetupWizard.cs` | Utilities/ | One-click Phase 4 setup |
| `PersistentManagersBootstrapV4.cs` | Levels/ | Phase 4 manager bootstrap |
| `GameOverUIV2.cs` | UI/ | Phase 4 game over with slide-in animation + continue button |
| `VictoryUIV2.cs` | UI/ | Slow-mo finish, staggered stars, double-coins ad |
| `LoadingScreenUI.cs` | UI/ | Animated loading screen with tips + progress |
| `PlayerProfileUI.cs` | UI/ | GPGS profile, XP, stats, achievements |

---

## SDK Installation

### 1. Google Mobile Ads (GMA)
```
Window → Package Manager → + → Add package from git URL:
https://github.com/googleads/googleads-mobile-unity.git?path=source/plugin/Assets/GoogleMobileAds#v9.2.0
```
Then add `ADMOB` to Project Settings → Player → Scripting Define Symbols.

### 2. Firebase (Analytics + Crashlytics)
```
Download: https://firebase.google.com/docs/unity/setup
Import FirebaseAnalytics.unitypackage + FirebaseCrashlytics.unitypackage
```
Place `google-services.json` (Android) in `Assets/`.
Place `GoogleService-Info.plist` (iOS) in `Assets/`.
Add `FIREBASE` to Scripting Define Symbols.

### 3. Play Games Plugin v11
```
Download: https://github.com/playgameservices/play-games-plugin-for-unity/releases
Import current-build.zip
Run: Google → Play Games → Setup → Android Setup
```
Add `PLAYGAMES` to Scripting Define Symbols.

### 4. Mobile Notifications
```
Window → Package Manager → search "Mobile Notifications" → Install
```
Add `UNITY_NOTIFICATIONS` to Scripting Define Symbols.

### 5. Addressables
```
Window → Package Manager → search "Addressables" → Install
```
Add `ADDRESSABLES` to Scripting Define Symbols.
Mark level scenes and prefabs as Addressable in the Inspector.

---

## Scripting Define Symbols (Project Settings → Player)

| Symbol | When to add |
|--------|-------------|
| `ADMOB` | After GMA package import |
| `FIREBASE` | After Firebase package import |
| `PLAYGAMES` | After Play Games plugin import |
| `UNITY_NOTIFICATIONS` | After Mobile Notifications import |
| `ADDRESSABLES` | After Addressables import |

---

## PersistentManagers Prefab — Complete Phase 4 List

Add all these components to the PersistentManagers GameObject:

**Phase 1 (keep)**
- GameManager, LevelManager, PlayerProgressManager
- AudioManager, VFXManager, ObjectPoolManager, UITransitionManager

**Phase 2 (keep)**
- AudioManagerExtended, VFXManagerExtended
- GemManager, CoinManager, MobilePerformanceManager

**Phase 3 (keep)**
- SaveManager, ShopManager, AchievementManager
- DailyRewardManager, LuckySpinManager, MissionManager

**Phase 4 (add)**
- `PersistentManagersBootstrapV4`
- `SaveManagerSecureExtension`
- `AdsManager` (assign AdsConfig SO)
- `AnalyticsManager`
- `CrashReporter`
- `PlayGamesManager` (assign PlayGamesConfig SO)
- `LeaderboardManager` (assign PlayGamesConfig SO)
- `NotificationManager`
- `DailyEventManager`
- `GameJuiceManager` (assign URP Volume + flash Image)
- `MemoryManager`
- `ParticleBudgetManager`
- `AsyncSceneLoader`
- `PhysicsOptimizer`
- `LoadingScreenUI` (assign canvas panel)

---

## Gameplay Scene — Phase 4 Additions

```
[GameplayScene]
  ├─ ContinueAfterDeathSystem  ← NEW
  │   ├─ _panel (CanvasGroup)
  │   ├─ _countdownText
  │   ├─ _watchAdButton (RewardedAdButton)
  │   └─ _skipButton
  │
  ├─ VictoryUIV2               ← replaces VictoryUI
  │   ├─ _stars[3] (Image)
  │   ├─ _doubleCoinsAdButton  ← RewardedAdButton
  │   └─ _confettiPS
  │
  └─ GameOverUIV2              ← replaces GameOverUI
      ├─ _panelRect
      ├─ _continueAdButton     ← RewardedAdButton
      └─ _failurePS
```

---

## Ad Integration Flow

```
Cold Launch
  └─ AdsManager.ShowAppOpen()

Main Menu shown
  └─ AdsManager.ShowBanner()

Level starts
  └─ AdsManager.HideBanner()

Level complete (every 4th)
  └─ AdsManager.RegisterLevelComplete() → ShowInterstitial()

Game Over
  └─ ContinueAfterDeathSystem shows countdown
      Player watches ad → RewardedAdContext.ContinueAfterDeath
      → player revived

Victory screen
  └─ RewardedAdButton (DoubleCoins)
      Player watches ad → RewardedAdContext.DoubleCoins
      → coins doubled
```

---

## Game Balance Config (GameBalanceConfig SO)

Located: `Assets/Resources/GameBalanceConfig.asset`
Access anywhere: `GameBalanceConfig.Instance.ForwardSpeed`

| Field | Default | Description |
|-------|---------|-------------|
| ForwardSpeed | 5.0 | Player base speed |
| MaxForwardSpeed | 12.0 | Speed cap |
| SpeedIncrementPer10Levels | 0.3 | Speed ramp |
| JumpForce | 8.0 | Jump impulse |
| InterstitialEveryNLevels | 4 | Ad frequency |
| CoinPickupValue | 1 | Coins per pickup |
| LevelCompleteBaseReward | 10 | Level reward base |
| MaxAdContinuesPerSession | 1 | Continue limit |

---

## Build Pipeline

### Android Release (.aab) for Play Store
```
JumpChain → Build → Android Release (.aab)
```
Output: `Builds/Android/Release/JumpChain_v1.0.0.aab`

Requirements before building:
1. AdsConfig.IsTestMode = **false**
2. Android Keystore configured in Player Settings
3. `google-services.json` in `Assets/`
4. All Scripting Define Symbols set
5. Bundle version code incremented

### iOS Release
```
JumpChain → Build → iOS Release
```
Then open the generated Xcode project and archive from Xcode.

### Quick debug APK
```
JumpChain → Build → Android APK (Debug)
```

---

## Analytics Events Tracked

| Event | When | Parameters |
|-------|------|-----------|
| `session_start` | App open | — |
| `session_end` | App close | duration_seconds |
| `level_start` | Level begins | level, world |
| `level_complete` | Level finished | level, coins, jumps, time, stars |
| `level_fail` | Player dies | level, cause |
| `purchase` | Shop buy | item, currency, price |
| `ad_watched` | Rewarded ad | context |
| `daily_login` | Daily login | streak |
| `spin_result` | Lucky spin | reward |
| `gpgs_sign_in` | GPGS auth | — |
| `achievement_unlocked` | Achievement | id |
| `daily_event_active` | Event starts | event |
| `memory_trim` | Memory pressure | level |
| `player_continued` | Continue ad | times |

---

## Save Security

Local save file is AES-128 encrypted with a device-unique key.
Key derived from: `SystemInfo.deviceUniqueIdentifier + game salt`
Integrity check: HMAC-SHA256 tag appended to payload.

**File locations:**
- Plain JSON (for migration): `persistentDataPath/jumpchain_save.json`
- Encrypted: `persistentDataPath/jumpchain_save_secure.bin`
- Cloud: GPGS Saved Games API (`jumpchain_cloud.json`)

**Conflict resolution:**
Cloud wins if `TotalLevelsComplete` is higher than local.
Settings (volume, language) always use local values.

---

## Testing Checklist (before Play Store submission)

### Functionality
- [ ] Game starts, splash shows, main menu loads
- [ ] All 10 levels playable without crashes
- [ ] Coins + gems collected and saved correctly
- [ ] Shop: buy skin, equip, persists after restart
- [ ] Daily reward claims correctly, resets next day
- [ ] Lucky spin plays animation, grants reward
- [ ] Achievements unlock and can be claimed
- [ ] Missions complete and reward correctly
- [ ] Settings save and persist
- [ ] Delete save data works

### Ads (with AdsConfig.IsTestMode = true)
- [ ] Banner shows on main menu
- [ ] Banner hides during gameplay
- [ ] Interstitial shows after 4 levels
- [ ] Rewarded ad plays for double coins
- [ ] Continue-after-death ad works
- [ ] App open ad shows on first launch

### Performance
- [ ] 60 FPS on mid-range device (Samsung A53 / iPhone 11)
- [ ] No frame drops on coin collection
- [ ] No stutter on scene transitions
- [ ] Memory usage stays below 250 MB
- [ ] Battery: no runaway CPU loops

### Platform
- [ ] GPGS sign-in works
- [ ] Score submits to leaderboard
- [ ] Achievements sync to Play Console
- [ ] Cloud save works (sign out, sign in on different device)
- [ ] Push notifications delivered

### Build
- [ ] AAB builds without errors
- [ ] AAB uploads to Play Console internal track
- [ ] Passes Android vitals checks
- [ ] No missing permissions in manifest

---

## Play Store Submission Checklist

1. **AdsConfig.IsTestMode** = `false`
2. Bundle version code incremented (`PlayerSettings.Android.bundleVersionCode`)
3. `google-services.json` present and valid
4. Keystore configured and password stored safely
5. All SDK Define Symbols set
6. Privacy Policy URL set in Player Settings
7. App icon set (512×512 + adaptive icon)
8. Feature graphic prepared (1024×500)
9. Screenshots prepared (phone + tablet)
10. Short description (80 chars) written
11. Full description written
12. Content rating questionnaire completed in Play Console
13. Target audience set
14. Data safety form completed
