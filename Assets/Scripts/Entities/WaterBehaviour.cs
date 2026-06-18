using System.Collections;
using UnityEngine;

public class WaterBehaviour : MonoBehaviour
{
    [SerializeField] private float distanceToFloor = 3f;
    [SerializeField] private float moveDuration = 0.4f;
    [SerializeField] private float playerDrag = 4f;
    [SerializeField] private float playerAngularDrag = 5f;

    private Vector3 _startPos;

    void Awake() => _startPos = transform.localPosition;

    void OnEnable() => EventBus.OnGravityFlip += OnFlip;
    void OnDisable() => EventBus.OnGravityFlip -= OnFlip;


    void OnFlip(bool flipped)
    {
        StopAllCoroutines();
        StartCoroutine(MoveToNewFloor(flipped));
    }

    private IEnumerator MoveToNewFloor(bool flipped)
    {
        Vector3 target = new Vector3(
            transform.position.x,
            transform.position.y + (flipped ? distanceToFloor : -distanceToFloor),
            transform.position.z);

        float elapsed = 0f;
        Vector3 start = transform.position;

        while (elapsed < moveDuration)
        {
            elapsed += Time.deltaTime;
            transform.position = Vector3.Lerp(start, target, elapsed / moveDuration);
            yield return null;
        }
        transform.position = target;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        var rb = other.GetComponent<Rigidbody2D>();
        if (rb)
        {
            rb.linearDamping = playerDrag;
            rb.angularDamping = playerAngularDrag;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        var rb = other.GetComponent<Rigidbody2D>();
        if (rb)
        {
            rb.linearDamping = 0f;
            rb.angularDamping = 0f;
        }
    }

}
