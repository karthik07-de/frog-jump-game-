using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Applies the currently equipped skin and accessories to the frog prefab at runtime.
/// Attach to the Frog root GameObject.
/// Reacts to ShopManager.OnItemEquipped and applies changes immediately.
/// </summary>
public class SkinApplier : MonoBehaviour
{
    // ──────────────────────────────────────────────
    //  Inspector
    // ──────────────────────────────────────────────
    [Header("Renderers")]
    [SerializeField] private SkinnedMeshRenderer[] _bodyRenderers;

    [Header("Accessory Bones")]
    [SerializeField] private Transform _headBone;
    [SerializeField] private Transform _glassesBone;
    [SerializeField] private Transform _backBone;

    [Header("Skin Particles Root")]
    [SerializeField] private Transform _particlesRoot;

    [Header("Unlock Burst")]
    [SerializeField] private ParticleSystem _unlockBurstPS;

    // ──────────────────────────────────────────────
    //  State
    // ──────────────────────────────────────────────
    private readonly Dictionary<AccessorySlot, GameObject> _equippedAccessories
        = new Dictionary<AccessorySlot, GameObject>();

    private ParticleSystem _skinIdlePS;

    // ──────────────────────────────────────────────
    //  Lifecycle
    // ──────────────────────────────────────────────
    private void Start()
    {
        ApplyAll();
        ShopManager.OnItemEquipped.AddListener(OnEquipped);
    }

    private void OnDestroy()
    {
        ShopManager.OnItemEquipped.RemoveListener(OnEquipped);
    }

    private void OnEquipped(string itemId) => ApplyAll();

    // ──────────────────────────────────────────────
    //  Apply everything
    // ──────────────────────────────────────────────
    public void ApplyAll()
    {
        var shop = ShopManager.Instance;
        if (shop == null) return;

        ApplySkin(shop.GetEquippedSkin());
        ApplyAccessory(shop.GetEquippedHat(),     AccessorySlot.Hat,     _headBone);
        ApplyAccessory(shop.GetEquippedGlasses(), AccessorySlot.Glasses, _glassesBone);
        ApplyAccessory(shop.GetEquippedBack(),    AccessorySlot.Back,    _backBone);
    }

    // ──────────────────────────────────────────────
    //  Skin
    // ──────────────────────────────────────────────
    private void ApplySkin(SkinData skin)
    {
        if (skin == null) return;

        // Apply materials
        if (skin.Materials != null && _bodyRenderers != null)
        {
            foreach (var r in _bodyRenderers)
            {
                if (r == null) continue;
                r.materials = skin.Materials;
            }
        }

        // Animator override
        var anim = GetComponent<Animator>();
        if (anim != null && skin.AnimOverride != null)
            anim.runtimeAnimatorController = skin.AnimOverride;

        // Skin idle particles
        if (_skinIdlePS != null) Destroy(_skinIdlePS.gameObject);
        if (skin.IdleParticlePrefab != null && _particlesRoot != null)
        {
            var go = Instantiate(skin.IdleParticlePrefab, _particlesRoot);
            _skinIdlePS = go.GetComponent<ParticleSystem>();
        }
    }

    // ──────────────────────────────────────────────
    //  Accessories
    // ──────────────────────────────────────────────
    private void ApplyAccessory(AccessoryData acc, AccessorySlot slot, Transform bone)
    {
        // Remove existing
        if (_equippedAccessories.TryGetValue(slot, out var existing))
        {
            if (existing != null) Destroy(existing);
            _equippedAccessories.Remove(slot);
        }

        if (acc == null || acc.Prefab == null || bone == null) return;

        var go = Instantiate(acc.Prefab, bone);
        go.transform.localPosition = acc.LocalOffset;
        go.transform.localRotation = acc.LocalRotation;
        go.transform.localScale    = acc.LocalScale;
        _equippedAccessories[slot] = go;

        // Add idle sway if needed
        if (acc.HasIdleAnim)
        {
            var sway = go.AddComponent<AccessorySway>();
            sway.Init(acc.IdleSwayAngle, acc.IdleSwaySpeed);
        }
    }

    // ──────────────────────────────────────────────
    //  Unlock burst animation
    // ──────────────────────────────────────────────
    public void PlayUnlockBurst()
    {
        _unlockBurstPS?.Play();
    }
}

// ──────────────────────────────────────────────────────────────
//  Accessory Sway helper (in-file, lightweight)
// ──────────────────────────────────────────────────────────────
public class AccessorySway : MonoBehaviour
{
    private float _angle, _speed, _phase;

    public void Init(float angle, float speed)
    {
        _angle = angle;
        _speed = speed;
        _phase = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
    }

    private void Update()
    {
        float a = Mathf.Sin(Time.time * _speed + _phase) * _angle;
        transform.localRotation = Quaternion.Euler(a, 0f, a * 0.3f);
    }
}
