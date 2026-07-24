using UnityEngine;

/// <summary>
/// Trigger zone at the end of each level.
/// Tag this GameObject as "Finish".
/// </summary>
[RequireComponent(typeof(Collider))]
public class FinishLine : MonoBehaviour
{
    [SerializeField] private ParticleSystem _celebrationBurst;

    private void Awake()
    {
        GetComponent<Collider>().isTrigger = true;
        gameObject.tag = "Finish";
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            _celebrationBurst?.Play();
    }
}
