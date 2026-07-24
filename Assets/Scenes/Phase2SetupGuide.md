# Jump Chain – Phase 2 Setup Guide

## Quick Start

```
Menu Bar → JumpChain → Run Phase 2 Setup
```

This runs all Phase 2 editor utilities in one shot.

---

## What Phase 2 Adds

### New Scripts (59 files total in Phase 2)

| Category | Script | Purpose |
|----------|--------|---------|
| **Obstacles** | `RotatingBlade` | Spinning blade with blade trail + audio |
| | `FireTrap` | On/off fire cycle, deadly when burning |
| | `SwingingHammer` | Pendulum hammer via sine wave |
| | `CollapsingBridge` | Shakes → collapses → resets |
| | `LaserBeam` | Idle → Charge → Fire state machine, LineRenderer |
| | `SpringPad` | High launch + compression animation |
| | `TeleportPortal` | Portal pair – teleports player with VFX |
| | `IcePlatform` | Sliding physics + crack visual |
| | `StickyMud` | Slows player, squelch audio |
| | `WindZone` | Rigidbody force push + wind particles |
| | `GravityZone` | Local gravity override (low/high/zero/reversed) |
| | `WaterPool` | Deadly water with wave animation |
| | `RollingRock` | Patrol-based rolling boulder |
| | `SpikeRow` | Retractable spikes state machine |
| **Player** | `PlayerAnimatorV2` | Full-featured animator (13 states) |
| | `DoubleJump` | Mid-air second jump component |
| | `PlayerTrail` | Speed trail + jump trail particles |
| | `PlayerSpeedModifier` | Applied by mud/ice to modify speed |
| **Camera** | `CameraControllerV2` | Perlin shake, victory orbit, death slow-mo, FOV pulse |
| **Collectibles** | `CoinPickupV2` | Glow, sparkle, +1 float text, arc collect anim |
| | `GemPickup` | Blue crystal gem with layered emission |
| | `CoinManager` | Pool manager for coins (line/arc spawn) |
| | `GemManager` | Gem wallet + events |
| **UI** | `GameplayHUDV2` | Full Phase 2 HUD: gem counter, animated panels |
| | `GemCounterUI` | Standalone gem display widget |
| | `AnimatedProgressBar` | Smooth gradient bar with milestone pulses |
| | `FloatingTextSpawner` | Pooled world-space "+1" floating text |
| | `FloatingTextItem` | Individual float-up text animation |
| **Environment** | `AnimatedGrass` | Per-blade sway with wind zone response |
| | `TreeSway` | Natural random tree sway |
| | `FlyingBird` | Pooled bird with wing flap + auto-reset |
| | `Butterfly` | Wandering flutter behavior |
| | `RiverAnimation` | Flowing water texture scroll + ripple VFX |
| | `SunRayEffect` | Animated additive-blend sun shafts |
| | `FogController` | Dynamic scene fog with zone transitions |
| | `EnvironmentAnimator` | Scene-level bird + butterfly spawner |
| **Managers** | `AudioManagerExtended` | 20+ Phase 2 SFX, ambient layering |
| | `VFXManagerExtended` | 17 Phase 2 VFX types, looping support |
| **Utilities** | `MobilePerformanceManager` | Auto FPS-based quality downgrade |
| | `MobileQualityProfile` (SO) | High/Med/Low quality settings |
| | `LODGroupBuilder` | Auto-builds LOD groups from _LOD0/1/2 suffixes |
| | `TextureOptimizer` | ASTC/ETC2 mobile texture compression |
| | `OcclusionCullingHelper` | Marks static objects for bake |
| | `GPUInstancingHelper` | Enables instancing on all materials |
| | `MaterialLibraryV2` | Creates 13 Phase 2 URP materials |
| | `VFXPrefabSetupV2` | Creates 15 Phase 2 particle prefabs |
| | `FrogAnimatorSetupV2` | Creates full 13-state animator controller |
| | `Phase2SetupWizard` | One-click Phase 2 setup |

---

## Frog Prefab – Phase 2 Changes

Remove `PlayerAnimator`, add these components:

```
[Frog] (tag: Player)
  ├─ PlayerController          (Phase 1 – keep)
  ├─ PlayerAnimatorV2          (Phase 2 – replaces PlayerAnimator)
  ├─ DoubleJump                (Phase 2 – add new)
  ├─ PlayerTrail               (Phase 2 – add new)
  ├─ PlayerSpeedModifier       (Phase 2 – auto-added by mud/ice)
  ├─ InputHandler              (Phase 1 – keep)
  ├─ Rigidbody
  ├─ CapsuleCollider
  ├─ FrogModel
  │   └─ Animator → FrogAnimatorControllerV2
  ├─ TrailRenderer → PlayerTrail._speedTrail
  ├─ GroundCheck
  └─ JumpTrailParticles → PlayerTrail._jumpTrailPS
```

---

## Camera – Phase 2 Changes

Replace `CameraController` with `CameraControllerV2`.
Same `Shake()` API — all Phase 2 obstacle scripts already call it.

New features:
- **Trauma shake** (Perlin noise, cinematic feel)
- **Victory cam** (pull back + smooth orbit)
- **Death cam** (slow-motion zoom)
- **FOV pulse** on sprint

---

## PersistentManagers Prefab – Phase 2 Additions

Add these components:

```
[PersistentManagers]
  ├─ GameManager
  ├─ LevelManager
  ├─ PlayerProgressManager
  ├─ AudioManager
  ├─ AudioManagerExtended      ← NEW: assign all SFX clips in Inspector
  │   ├─ AmbientSource2 (AudioSource)
  │   └─ LoopSource (AudioSource)
  ├─ VFXManager
  ├─ VFXManagerExtended        ← NEW: assign all VFX prefabs in Inspector
  ├─ GemManager                ← NEW
  ├─ CoinManager               ← NEW: assign CoinPickupV2 prefab
  ├─ ObjectPoolManager
  ├─ UITransitionManager
  ├─ MobilePerformanceManager  ← NEW: assign 3 quality profiles
  └─ FloatingTextSpawner       ← NEW: assign FloatingTextItem prefab
```

---

## VFXManagerExtended Inspector Assignment

| P2VFX Enum | Prefab | Pool Size |
|------------|--------|-----------|
| GemSparkle | VFX/Particles/GemSparkle | 6 |
| FireLoop | VFX/Particles/FireLoop | 6 |
| WaterSplash | VFX/Particles/WaterSplash | 6 |
| LaserSparks | VFX/Particles/LaserSparks | 4 |
| Explosion | VFX/Particles/Explosion | 6 |
| MagicPortal | VFX/Particles/MagicPortal | 4 |
| PortalTravel | VFX/Particles/PortalTravel | 4 |
| CloudDust | VFX/Particles/CloudDust | 6 |
| IceCrack | VFX/Particles/IceCrack | 4 |
| MudSlide | VFX/Particles/MudSlide | 4 |
| GravityPulse | VFX/Particles/GravityPulse | 4 |
| WindStream | VFX/Particles/WindStream | 4 |
| DoubleJumpTrail | VFX/Particles/DoubleJumpTrail | 4 |
| BladeTrail | VFX/Particles/BladeTrail | 4 |
| BridgeSplinter | VFX/Particles/BridgeSplinter | 4 |

---

## AudioManagerExtended Inspector Assignment

| Field | Audio File |
|-------|-----------|
| _laserChargeSfx | Audio/SFX/Obstacles/LaserCharge.wav |
| _laserFireSfx | Audio/SFX/Obstacles/LaserFire.wav |
| _explosionSfx | Audio/SFX/Obstacles/Explosion.wav |
| _fireCrackle | Audio/SFX/Obstacles/Fire.wav |
| _waterSplash | Audio/SFX/Obstacles/WaterSplash.wav |
| _windGust | Audio/SFX/Obstacles/Wind.wav |
| _hammerSwing | Audio/SFX/Obstacles/HammerSwing.wav |
| _bridgeCreak | Audio/SFX/Obstacles/BridgeCreak.wav |
| _bridgeCollapse | Audio/SFX/Obstacles/BridgeCollapse.wav |
| _iceBreak | Audio/SFX/Obstacles/IceBreak.wav |
| _mudSquelch | Audio/SFX/Obstacles/Mud.wav |
| _portalHum | Audio/SFX/Obstacles/PortalHum.wav |
| _portalTeleport | Audio/SFX/Obstacles/Portal.wav |
| _springBoing | Audio/SFX/Obstacles/Spring.wav |
| _bladeWhoosh | Audio/SFX/Obstacles/Blade.wav |
| _gemCollectSfx | Audio/SFX/Player/GemCollect.wav |
| _doubleJumpSfx | Audio/SFX/Player/DoubleJump.wav |
| _hitObstacleSfx | Audio/SFX/Player/HitObstacle.wav |
| _runFootstep | Audio/SFX/Player/Footstep.wav |
| _landHeavy | Audio/SFX/Player/LandHeavy.wav |
| _birdsSfx | Audio/Ambient/Birds.wav |
| _riverAmbient | Audio/Ambient/River.wav |
| _windAmbient | Audio/Ambient/Wind.wav |

---

## New Tags Required

```
Gem  (add in Project Settings → Tags & Layers)
```

---

## Mobile Quality Profiles – Recommended Settings

| Profile | RenderScale | Shadows | ShadowDist | Particles |
|---------|-------------|---------|------------|-----------|
| High    | 1.0         | 1       | 25m        | 256       |
| Medium  | 0.85        | 1       | 15m        | 128       |
| Low     | 0.7         | 0       | 0m         | 64        |

---

## Obstacle Prefab Quick Reference

| Obstacle | Script | Tag | Key Settings |
|----------|--------|-----|--------------|
| Rotating Blade | `RotatingBlade` | Obstacle | SpinSpeed, Axis |
| Fire Trap | `FireTrap` | — | OnDuration, OffDuration |
| Swinging Hammer | `SwingingHammer` | Obstacle | SwingAngle, Pivot |
| Collapsing Bridge | `CollapsingBridge` | — | Planks list, ShakeDelay |
| Laser Beam | `LaserBeam` | — | EmitterTip, ReceiverTip |
| Spring Pad | `SpringPad` | JumpPad | LaunchForce (22f) |
| Teleport Portal | `TeleportPortal` | — | LinkedPortal, ExitPoint |
| Ice Platform | `IcePlatform` | Ground | SlideFriction (0.05) |
| Sticky Mud | `StickyMud` | — | SpeedMultiplier (0.4) |
| Wind Zone | `WindZone` | — | WindDirection, Strength |
| Gravity Zone | `GravityZone` | — | Mode enum |
| Water Pool | `WaterPool` | — | IsDeadly = true |
| Rolling Rock | `RollingRock` | Obstacle | Speed, PatrolDistance |
| Spike Row | `SpikeRow` | — | Spikes[], HiddenDuration |
