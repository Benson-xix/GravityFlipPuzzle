using UnityEngine;

public class BoxObject : MonoBehaviour
{
    [SerializeField] private float flipImpulse = 4f;

    private Rigidbody2D _rb;

    void Awake() => _rb = GetComponent<Rigidbody2D>();

    void OnEnable() => EventBus.OnGravityFlip += OnFlip;
    void OnDisable() => EventBus.OnGravityFlip -= OnFlip;

    void OnFlip(bool flipped)
    {
       
        float dir = flipped ? 1f : -1f;
        _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, flipImpulse * dir);
    }
}
