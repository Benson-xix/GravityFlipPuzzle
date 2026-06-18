using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private LayerMask groundLayer;


    private Rigidbody2D _rb;
    private bool _isFlipped = false;

    void Awake() => _rb = GetComponent<Rigidbody2D>();

    void OnEnable() => EventBus.OnGravityFlip += OnFlip;
    void OnDisable() => EventBus.OnGravityFlip -= OnFlip;

    void OnFlip(bool flipped) => _isFlipped = flipped;

    void Update()
    {
        float h = 0f;
        float v = 0f;

     
        if (Keyboard.current.aKey.isPressed) h = -1f;
        if (Keyboard.current.dKey.isPressed) h = 1f;

     
        if (Keyboard.current.wKey.isPressed) v = 1f;
        if (Keyboard.current.sKey.isPressed) v = -1f;

        _rb.linearVelocity = new Vector2(h * moveSpeed, v * moveSpeed);

        if (Keyboard.current.upArrowKey.wasPressedThisFrame && IsGrounded())
        {
            float dir = _isFlipped ? -1f : 1f;
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, jumpForce * dir);
        }
    }

    private bool IsGrounded()
    {
      
        Vector2 rayDir = _isFlipped ? Vector2.up : Vector2.down;
        RaycastHit2D hit = Physics2D.Raycast(
            transform.position, rayDir, 0.6f, groundLayer);
        return hit.collider != null;
    }

 
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Hazard") || other.CompareTag("Enemy"))
            EventBus.PlayerDeath();

        if (other.CompareTag("Goal"))
            EventBus.LevelComplete();

        if (other.CompareTag("Checkpoint"))
            EventBus.CheckpointReached(transform.position);
    }
}
