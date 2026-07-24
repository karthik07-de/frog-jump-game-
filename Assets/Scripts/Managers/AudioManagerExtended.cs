using UnityEngine;

/// <summary>
/// Phase 2 audio extension. Adds all Phase 2 SFX clips to the existing AudioManager
/// via a companion component on the same GameObject. No modifications to AudioManager.cs.
/// 
/// Usage: Add this component alongside AudioManager on the PersistentManagers prefab.
/// Call AudioManagerExtended.Instance.Play*(…) for Phase 2 sounds.
/// </summary>
public class AudioManagerExtended : MonoBehaviour
{
    public static AudioManagerExtended Instance { get; private set; }

    // ──────────────────────────────────────────────
    //  Phase 2 SFX Clips
    // ──────────────────────────────────────────────
    [Header("Obstacle SFX")]
    [SerializeField] private AudioClip _laserChargeSfx;
    [SerializeField] private AudioClip _laserFireSfx;
    [SerializeField] private AudioClip _explosionSfx;
    [SerializeField] private AudioClip _fireCrackle;
    [SerializeField] private AudioClip _waterSplash;
    [SerializeField] private AudioClip _windGust;
    [SerializeField] private AudioClip _hammerSwing;
    [SerializeField] private AudioClip _bridgeCreak;
    [SerializeField] private AudioClip _bridgeCollapse;
    [SerializeField] private AudioClip _iceBreak;
    [SerializeField] private AudioClip _mudSquelch;
    [SerializeField] private AudioClip _portalHum;
    [SerializeField] private AudioClip _portalTeleport;
    [SerializeField] private AudioClip _springBoing;
    [SerializeField] private AudioClip _bladeWhoosh;

    [Header("Collectible SFX")]
    [SerializeField] private AudioClip _gemCollectSfx;
    [SerializeField] private AudioClip _doubleJumpSfx;
    [SerializeField] private AudioClip _hitObstacleSfx;

    [Header("Player SFX")]
    [SerializeField] private AudioClip _runFootstep;
    [SerializeField] private AudioClip _landHeavy;

    [Header("Ambient")]
    [SerializeField] private AudioClip _birdsSfx;
    [SerializeField] private AudioClip _riverAmbient;
    [SerializeField] private AudioClip _windAmbient;

    [Header("Ambient Sources")]
    [SerializeField] private AudioSource _ambientSource2;   // second ambient layer
    [SerializeField] private AudioSource _loopSource;       // short looping SFX (fire etc.)

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // ──────────────────────────────────────────────
    //  Obstacle SFX
    // ──────────────────────────────────────────────
    public void PlayLaserCharge()    => AudioManager.Instance?.PlaySfx(_laserChargeSfx);
    public void PlayLaserFire()      => AudioManager.Instance?.PlaySfx(_laserFireSfx, 0.9f);
    public void PlayExplosion()      => AudioManager.Instance?.PlaySfx(_explosionSfx);
    public void PlayFireCrackle()    => AudioManager.Instance?.PlaySfx(_fireCrackle, 0.6f);
    public void PlayWaterSplash()    => AudioManager.Instance?.PlaySfx(_waterSplash);
    public void PlayWindGust()       => AudioManager.Instance?.PlaySfx(_windGust, 0.5f);
    public void PlayHammerSwing()    => AudioManager.Instance?.PlaySfx(_hammerSwing);
    public void PlayBridgeCreak()    => AudioManager.Instance?.PlaySfx(_bridgeCreak, 0.4f);
    public void PlayBridgeCollapse() => AudioManager.Instance?.PlaySfx(_bridgeCollapse);
    public void PlayIceBreak()       => AudioManager.Instance?.PlaySfx(_iceBreak);
    public void PlayMudSquelch()     => AudioManager.Instance?.PlaySfx(_mudSquelch);
    public void PlayPortalHum()      => AudioManager.Instance?.PlaySfx(_portalHum, 0.5f);
    public void PlayPortalTeleport() => AudioManager.Instance?.PlaySfx(_portalTeleport);
    public void PlaySpringBoing()    => AudioManager.Instance?.PlaySfx(_springBoing);
    public void PlayBladeWhoosh()    => AudioManager.Instance?.PlaySfx(_bladeWhoosh, 0.6f);

    // ──────────────────────────────────────────────
    //  Collectible / Player SFX
    // ──────────────────────────────────────────────
    public void PlayGemCollect()     => AudioManager.Instance?.PlaySfx(_gemCollectSfx);
    public void PlayDoubleJump()     => AudioManager.Instance?.PlaySfx(_doubleJumpSfx);
    public void PlayHitObstacle()    => AudioManager.Instance?.PlaySfx(_hitObstacleSfx);
    public void PlayRunFootstep()    => AudioManager.Instance?.PlaySfx(_runFootstep, 0.4f);
    public void PlayLandHeavy()      => AudioManager.Instance?.PlaySfx(_landHeavy);

    // ──────────────────────────────────────────────
    //  Ambient layers
    // ──────────────────────────────────────────────
    public void PlayBirdsAmbient()
    {
        PlayAmbient(_ambientSource2, _birdsSfx, 0.25f);
    }

    public void PlayRiverAmbient()
    {
        PlayAmbient(_ambientSource2, _riverAmbient, 0.35f);
    }

    public void PlayWindAmbient()
    {
        PlayAmbient(_loopSource, _windAmbient, 0.2f);
    }

    private void PlayAmbient(AudioSource src, AudioClip clip, float vol)
    {
        if (src == null || clip == null) return;
        src.clip   = clip;
        src.loop   = true;
        src.volume = vol * (PlayerProgressManager.Instance?.SfxVolume ?? 1f);
        if (!src.isPlaying) src.Play();
    }
}
