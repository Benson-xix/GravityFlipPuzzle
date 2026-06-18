using System.Collections;
using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    [SerializeField] private float speed = 2f;
    [SerializeField] private float stunTime = 2f;
    [SerializeField] private float chaseSpeed = 4f;
    [SerializeField] private float detectionRange = 2f;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private bool patrolVertically = false;
    [SerializeField] private float verticalRange = 3f;

    private Rigidbody2D _rb;
    private float _direction = 1f;
    private bool _stunned = false;
    private Vector3 _startPosition;
    private GameObject _player;
    private bool _chasingPlayer = false;

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _startPosition = transform.position;
        _player = GameObject.FindWithTag("Player");
    }

    void OnEnable() => EventBus.OnGravityFlip += OnFlip;
    void OnDisable() => EventBus.OnGravityFlip -= OnFlip;

    void OnFlip(bool flipped)
    {
        StopAllCoroutines();
        StartCoroutine(StunCoroutine());
    }

    private IEnumerator StunCoroutine()
    {
        _stunned = true;
        _rb.linearVelocity = Vector2.zero;
        yield return new WaitForSeconds(stunTime);
        _stunned = false;
    }

    void FixedUpdate()
    {
        if (_stunned) return;

       
        if (_player != null)
        {
            float distanceToPlayer = Vector2.Distance(transform.position, _player.transform.position);
            _chasingPlayer = distanceToPlayer <= detectionRange;
        }

        if (_chasingPlayer && _player != null)
        {
            ChasePlayer();
        }
        else
        {
            Patrol();
        }
    }

    private void ChasePlayer()
    {
        Vector2 directionToPlayer = (_player.transform.position - transform.position).normalized;

        if (patrolVertically)
        {
            _rb.linearVelocity = new Vector2(0, directionToPlayer.y * chaseSpeed);
        }
        else
        {

            _rb.linearVelocity = new Vector2(directionToPlayer.x * chaseSpeed, directionToPlayer.y * chaseSpeed);

           
            Vector3 s = transform.localScale;
            s.x = directionToPlayer.x > 0 ? 1f : -1f;
            transform.localScale = s;
            _direction = s.x;
        }
    }

    private void Patrol()
    {
        if (patrolVertically)
        {
            float distanceFromStart = transform.position.y - _startPosition.y;
            if (Mathf.Abs(distanceFromStart) >= verticalRange)
            {
                _direction *= -1f;
            }
            _rb.linearVelocity = new Vector2(0, _direction * speed);
        }
        else
        {
            _rb.linearVelocity = new Vector2(_direction * speed, _rb.linearVelocity.y);

          
            RaycastHit2D wallHit = Physics2D.Raycast(
                transform.position + Vector3.right * _direction * 0.5f,
                Vector2.right * _direction,
                0.3f,
                groundLayer);

            if (wallHit.collider != null)
            {
                _direction *= -1f;
                Vector3 s = transform.localScale;
                s.x = _direction;
                transform.localScale = s;
            }
        }
    }
}
