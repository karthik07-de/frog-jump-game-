using System.Collections;
using UnityEngine;

/// <summary>
/// Applied by hazards (mud, ice, etc.) to temporarily modify the player's forward speed.
/// Communicates with PlayerController via a public multiplier property.
/// PlayerController reads SpeedMultiplier each FixedUpdate.
/// </summary>
public class PlayerSpeedModifier : MonoBehaviour
{
    public float SpeedMultiplier { get; private set; } = 1f;

    private Coroutine _restoreRoutine;

    public void Apply(float multiplier)
    {
        if (_restoreRoutine != null) StopCoroutine(_restoreRoutine);
        SpeedMultiplier = multiplier;
    }

    public void Remove(float recoverDuration)
    {
        if (_restoreRoutine != null) StopCoroutine(_restoreRoutine);
        _restoreRoutine = StartCoroutine(Restore(recoverDuration));
    }

    private IEnumerator Restore(float duration)
    {
        float start   = SpeedMultiplier;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            SpeedMultiplier = Mathf.Lerp(start, 1f, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        SpeedMultiplier = 1f;
    }
}
