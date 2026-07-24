using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Manages all audio playback. Uses an object-pooled AudioSource system
/// so we never allocate at runtime.
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Sources")]
    [SerializeField] private AudioSource _musicSource;
    [SerializeField] private AudioSource _ambientSource;
    [SerializeField] private int         _sfxPoolSize = 8;

    [Header("Music Clips")]
    [SerializeField] private AudioClip _mainMenuMusic;
    [SerializeField] private AudioClip _gameplayMusic;

    [Header("SFX Clips")]
    [SerializeField] private AudioClip _jumpSfx;
    [SerializeField] private AudioClip _coinSfx;
    [SerializeField] private AudioClip _victorySfx;
    [SerializeField] private AudioClip _failureSfx;
    [SerializeField] private AudioClip _buttonClickSfx;
    [SerializeField] private AudioClip _landSfx;

    [Header("Ambient Clips")]
    [SerializeField] private AudioClip _forestAmbient;

    // ──────────────────────────────────────────────
    //  Pool
    // ──────────────────────────────────────────────
    private readonly Queue<AudioSource> _sfxPool = new Queue<AudioSource>();

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        BuildPool();
    }

    private void Start()
    {
        if (PlayerProgressManager.Instance != null)
        {
            ApplyMusicVolume(PlayerProgressManager.Instance.MusicVolume);
            ApplySfxVolume(PlayerProgressManager.Instance.SfxVolume);
        }
    }

    // ──────────────────────────────────────────────
    //  Pool helpers
    // ──────────────────────────────────────────────
    private void BuildPool()
    {
        for (int i = 0; i < _sfxPoolSize; i++)
        {
            var go = new GameObject($"SFX_Source_{i}");
            go.transform.SetParent(transform);
            var src = go.AddComponent<AudioSource>();
            src.playOnAwake = false;
            _sfxPool.Enqueue(src);
        }
    }

    private AudioSource GetPooledSource()
    {
        // Cycle: put back then take
        var src = _sfxPool.Dequeue();
        _sfxPool.Enqueue(src);
        return src;
    }

    // ──────────────────────────────────────────────
    //  Public API – SFX
    // ──────────────────────────────────────────────
    public void PlayJump()       => PlaySfx(_jumpSfx);
    public void PlayCoin()       => PlaySfx(_coinSfx);
    public void PlayVictory()    => PlaySfx(_victorySfx);
    public void PlayFailure()    => PlaySfx(_failureSfx);
    public void PlayButtonClick()=> PlaySfx(_buttonClickSfx);
    public void PlayLand()       => PlaySfx(_landSfx);

    public void PlaySfx(AudioClip clip, float volumeScale = 1f)
    {
        if (clip == null) return;
        var src = GetPooledSource();
        src.clip        = clip;
        src.volume      = volumeScale * (PlayerProgressManager.Instance?.SfxVolume ?? 1f);
        src.pitch       = Random.Range(0.95f, 1.05f); // slight pitch variation for variety
        src.Play();
    }

    // ──────────────────────────────────────────────
    //  Public API – Music
    // ──────────────────────────────────────────────
    public void PlayMainMenuMusic()  => CrossfadeMusic(_mainMenuMusic);
    public void PlayGameplayMusic()  => CrossfadeMusic(_gameplayMusic);
    public void PlayForestAmbient()
    {
        if (_ambientSource == null || _forestAmbient == null) return;
        _ambientSource.clip   = _forestAmbient;
        _ambientSource.loop   = true;
        _ambientSource.volume = 0.3f;
        _ambientSource.Play();
    }

    private Coroutine _crossfadeRoutine;
    public void CrossfadeMusic(AudioClip newClip, float duration = 1f)
    {
        if (_crossfadeRoutine != null) StopCoroutine(_crossfadeRoutine);
        _crossfadeRoutine = StartCoroutine(CrossfadeRoutine(newClip, duration));
    }

    private IEnumerator CrossfadeRoutine(AudioClip newClip, float duration)
    {
        float targetVol = PlayerProgressManager.Instance?.MusicVolume ?? 0.7f;
        float t = 0f;

        // Fade out
        float startVol = _musicSource.volume;
        while (t < duration * 0.5f)
        {
            _musicSource.volume = Mathf.Lerp(startVol, 0f, t / (duration * 0.5f));
            t += Time.unscaledDeltaTime;
            yield return null;
        }

        _musicSource.clip  = newClip;
        _musicSource.loop  = true;
        _musicSource.Play();

        t = 0f;
        // Fade in
        while (t < duration * 0.5f)
        {
            _musicSource.volume = Mathf.Lerp(0f, targetVol, t / (duration * 0.5f));
            t += Time.unscaledDeltaTime;
            yield return null;
        }

        _musicSource.volume = targetVol;
    }

    // ──────────────────────────────────────────────
    //  Volume helpers
    // ──────────────────────────────────────────────
    public void ApplyMusicVolume(float v) => _musicSource.volume = v;
    public void ApplySfxVolume(float v)
    {
        // Applied per-clip play – stored in PlayerProgressManager
    }
}
