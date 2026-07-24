using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Handles full-screen fade transitions between scenes.
/// Attach to a persistent Canvas with a black Image overlay.
/// </summary>
public class UITransitionManager : MonoBehaviour
{
    public static UITransitionManager Instance { get; private set; }

    [SerializeField] private Image _fadePanel;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (_fadePanel != null)
        {
            var c = _fadePanel.color;
            c.a = 0f;
            _fadePanel.color = c;
            _fadePanel.gameObject.SetActive(false);
        }
    }

    public void FadeOut(float duration) => StartCoroutine(Fade(0f, 1f, duration));
    public void FadeIn(float  duration) => StartCoroutine(Fade(1f, 0f, duration));

    private IEnumerator Fade(float from, float to, float duration)
    {
        if (_fadePanel == null) yield break;
        _fadePanel.gameObject.SetActive(true);
        float t = 0f;
        Color c = _fadePanel.color;

        while (t < duration)
        {
            c.a = Mathf.Lerp(from, to, t / duration);
            _fadePanel.color = c;
            t += Time.unscaledDeltaTime;
            yield return null;
        }

        c.a = to;
        _fadePanel.color = c;

        if (Mathf.Approximately(to, 0f))
            _fadePanel.gameObject.SetActive(false);
    }
}
