# Jump Chain – Phase 3 Setup Guide

## One-Click Setup
```
JumpChain → Run Phase 3 Setup
```

---

## New Systems Overview

| System | Key Script | Manager | UI Script |
|--------|-----------|---------|-----------|
| Save System | `SaveManager.cs` | `SaveManager` | — |
| Shop | `ShopManager.cs` | `ShopManager` | `ShopUI.cs` |
| Skins | `SkinApplier.cs` | `ShopManager` | `ShopUI.cs` |
| Achievements | `AchievementManager.cs` | `AchievementManager` | `AchievementUI.cs` |
| Daily Reward | `DailyRewardManager.cs` | `DailyRewardManager` | `DailyRewardUI.cs` |
| Lucky Spin | `LuckySpinManager.cs` | `LuckySpinManager` | `LuckySpinUI.cs` |
| Missions | `MissionManager.cs` | `MissionManager` | `MissionUI.cs` |
| Worlds | `WorldData.cs` (SO) | `ShopManager` | `WorldMapController.cs` |
| Settings | — | — | `SettingsUIV2.cs` |
| Main Menu V3 | — | — | `MainMenuUIV3.cs` |

---

## PersistentManagers Prefab – Phase 3 Additions

```
[PersistentManagers]
  ├─ SaveManager                    ← NEW (replaces PlayerPrefs scattered calls)
  ├─ ShopManager                    ← NEW (assign all ShopItemData[] in Inspector)
  ├─ AchievementManager             ← NEW (assign AchievementData[] in Inspector)
  ├─ DailyRewardManager             ← NEW (rewards auto-generated, or assign in Inspector)
  ├─ LuckySpinManager               ← NEW (rewards auto-generated)
  ├─ MissionManager                 ← NEW (assign MissionData pool)
  ├─ MobilePerformanceManagerExtension ← NEW (Quality profiles + URP asset)
  ├─ GameManager (Phase 1)
  ├─ LevelManager (Phase 1)
  ├─ PlayerProgressManager (Phase 1)
  ├─ AudioManager (Phase 1)
  ├─ AudioManagerExtended (Phase 2)
  ├─ VFXManager (Phase 1)
  ├─ VFXManagerExtended (Phase 2)
  ├─ GemManager (Phase 2)
  ├─ CoinManager (Phase 2)
  ├─ ObjectPoolManager (Phase 1)
  ├─ UITransitionManager (Phase 1)
  ├─ MobilePerformanceManager (Phase 2)
  └─ FloatingTextSpawner (Phase 2)
```

---

## Frog Prefab – Phase 3 Additions

```
[Frog]
  ├─ SkinApplier                    ← NEW
  │   ├─ _bodyRenderers[] → assign SkinnedMeshRenderer(s)
  │   ├─ _headBone        → Head bone Transform
  │   ├─ _glassesBone     → Glasses attachment bone
  │   ├─ _backBone        → Back/spine bone
  │   └─ _particlesRoot   → Empty child for skin particles
  └─ (all Phase 1+2 components)
```

---

## ScriptableObject Creation

### Shop Items
```
Assets > Create > JumpChain > Shop > Shop Item
```
Fill: ItemId, DisplayName, Description, Icon, Category, Currency, Price

### Skin Data
```
Assets > Create > JumpChain > Shop > Skin Data
```
Fill: SkinId, DisplayName, Materials[], AnimOverride, PreviewPrefab

### Accessory Data
```
Assets > Create > JumpChain > Shop > Accessory Data
```
Fill: AccessoryId, Slot (Hat/Glasses/Back), Prefab, AttachBoneName

### World Data
```
Assets > Create > JumpChain > World Data
```
Fill: WorldId, DisplayName, LevelCount=100, UnlockPrice, BackgroundMusic

### Achievement Data
```
Assets > Create > JumpChain > Achievement Data
```
Fill: AchievementId, Type, TargetValue, RewardAmount

### Mission Data
```
Assets > Create > JumpChain > Mission Data
```
Fill: MissionId, Type, TargetValue, Cycle (Daily/Weekly), RewardAmount

---

## Main Menu V3 Setup

Replace `MainMenuUI` component on MainMenu scene with `MainMenuUIV3`.

Assign in Inspector:
- `_shopUI`         → ShopUI GameObject
- `_achievementUI`  → AchievementUI GameObject
- `_dailyRewardUI`  → DailyRewardUI GameObject
- `_luckySpinUI`    → LuckySpinUI GameObject
- `_missionUI`      → MissionUI GameObject
- `_settingsUI`     → SettingsUIV2 GameObject

---

## 15 Skin IDs (for ShopItemData.ItemId)

| ID | Name | Price | Free? |
|----|------|-------|-------|
| skin_classic  | Classic Frog  | 0    | ✓ |
| skin_ninja    | Ninja Frog    | 100  | — |
| skin_pirate   | Pirate Frog   | 150  | — |
| skin_robot    | Robot Frog    | 200  | — |
| skin_samurai  | Samurai Frog  | 200  | — |
| skin_king     | King Frog     | 300  | — |
| skin_wizard   | Wizard Frog   | 300  | — |
| skin_alien    | Alien Frog    | 400  | — |
| skin_golden   | Golden Frog   | 500  | — |
| skin_crystal  | Crystal Frog  | 600  | — |
| skin_cyber    | Cyber Frog    | 500  | — |
| skin_fire     | Fire Frog     | 400  | — |
| skin_ice      | Ice Frog      | 400  | — |
| skin_jungle   | Jungle Frog   | 300  | — |
| skin_space    | Space Frog    | 700  | — |

---

## 10 World IDs

| ID | Name | Unlock Price |
|----|------|-------------|
| world_forest    | Forest        | FREE |
| world_snow      | Snow          | 600 🪙 |
| world_desert    | Desert        | 700 🪙 |
| world_candy     | Candy Land    | 800 🪙 |
| world_volcano   | Volcano       | 900 🪙 |
| world_space     | Space         | 1000 🪙 |
| world_underwater| Underwater    | 1100 🪙 |
| world_sky       | Sky Islands   | 1200 🪙 |
| world_robot     | Robot Factory | 1300 🪙 |
| world_jungle    | Jungle Temple | 1400 🪙 |

---

## SaveManager File Location

```
Application.persistentDataPath/jumpchain_save.json
```

Auto-saved on:
- Application pause
- Application quit
- Level complete
- Purchase/claim events

---

## Shop Category → Script Mapping

| Category | Items |
|----------|-------|
| Characters | SkinData (15 skins) |
| Accessories | AccessoryData (11 items) |
| Effects | ShopItemData (trails, victory FX) |
| Worlds | WorldData (10 worlds) |
| Premium | Coin packs, Gem packs |

---

## UI Scenes Required

| Scene | New UI Panels |
|-------|--------------|
| MainMenu | ShopUI, AchievementUI, DailyRewardUI, LuckySpinUI, MissionUI, SettingsUIV2 |
| WorldMap | WorldMapController |
| Gameplay | (unchanged — uses GameplayHUDV2 from Phase 2) |
