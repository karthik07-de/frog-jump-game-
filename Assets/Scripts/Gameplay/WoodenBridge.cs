using UnityEngine;

/// <summary>
/// Wooden bridge segment. Planks sway slightly when the player runs over them.
/// </summary>
public class WoodenBridge : MonoBehaviour
{
    [SerializeField] private Transform[] _planks;
    [SerializeField] private float       _swayAmplitude = 2f;   // degrees
    [SerializeField] private float       _swayFrequency = 1.5f;

    private float[] _offsets;

    private void Start()
    {
        _offsets = new float[_planks?.Length ?? 0];
        for (int i = 0; i < _offsets.Length; i++)
            _offsets[i] = Random.Range(0f, Mathf.PI * 2f);
    }

    private void Update()
    {
        if (_planks == null) return;
        for (int i = 0; i < _planks.Length; i++)
        {
            if (_planks[i] == null) continue;
            float angle = Mathf.Sin(Time.time * _swayFrequency + _offsets[i])
                          * _swayAmplitude;
            _planks[i].localRotation = Quaternion.Euler(angle, 0f, 0f);
        }
    }
}
