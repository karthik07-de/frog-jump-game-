using UnityEngine;

/// <summary>
/// Jump pad – launches the frog with a configurable force when stepped on.
/// </summary>
public class JumpPad : MonoBehaviour
{
    [SerializeField] private float _launchForce    = 15f;
    [SerializeField] private float _cooldown       = 0.5f;

    private float        _lastLaunchTime = -999f;
    private Animator     _animator;

    private static readonly int TRIG_BOUNCE = Animator.StringToHash("Bounce");

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    public void Launch(PlayerController player)
    {
        if (Time.time - _lastLaunchTime < _cooldown) return;
        _lastLaunchTime = Time.time;

        player.ApplyJumpForce(_launchForce);
        _animator?.SetTrigger(TRIG_BOUNCE);
        VFXManager.Instance?.Play(VFXManager.VFXType.JumpDust, transform.position);
    }
}
