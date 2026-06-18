using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

public class GravityFlipController : MonoBehaviour
{
    [Header("Flip Settings")]
    [SerializeField] private float flipCooldown = 0.4f;
    [SerializeField] private float shakeForce = 0.5f;

    private bool _isFlipped = false;
    private float _nextFlipTime = 0f;
    private CinemachineImpulseSource _impulse;

    void Awake()
    {
        _impulse = GetComponent<CinemachineImpulseSource>();
    }

    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame && Time.time >= _nextFlipTime)
        {
            PerformFlip();
        }
    }

    private void PerformFlip()
    {
        _isFlipped = !_isFlipped;
        _nextFlipTime = Time.time + flipCooldown;

        Physics2D.gravity = new Vector2(0, _isFlipped ? 20f : -20f);

        _impulse?.GenerateImpulse(shakeForce);

        EventBus.GravityFlip(_isFlipped);
    }
}
