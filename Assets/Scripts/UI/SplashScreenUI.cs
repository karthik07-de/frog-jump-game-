using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Splash screen – shows logo for a brief duration then transitions to Main Menu.
/// </summary>
public class SplashScreenUI : MonoBehaviour
{
    [SerializeField] private CanvasGroup _logoGroup;
    [SerializeField] private float       _holdDuration  = 1.5f;
    [SerializeField] private float       _fadeDuration  = 0.8f;

    private void Start() => StartCoroutine(SplashSequence());

    private IEnumerator SplashSequence()
    {
        // Fade in
        yield return StartCoroutine(Fade(_logoGroup, 0f, 1f, _fadeDuration));

        // Hold
        yield return new WaitForSeconds(_holdDuration);

        // Fade out
        yield return StartCoroutine(Fade(_logoGroup, 1f, 0f, _fadeDuration));

        // Go to main menu
        LevelManager.Instance?.LoadMainMenu();
    }

    private IEnumerator Fade(CanvasGroup cg, float from, float to, float dur)
    {
        if (cg == null) yield break;
        float t = 0f;
        while (t < dur)
        {
            cg.alpha = Mathf.Lerp(from, to, t / dur);
            t += Time.deltaTime;
            yield return null;
        }
        cg.alpha = to;
    }
}
