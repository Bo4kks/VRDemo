using UnityEngine;

public class BowlingBall : MonoBehaviour
{
    [Header("Ball Slot")]
    [SerializeField] private Transform _ballSlotTransform;

    private Rigidbody _rigidbody;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    public void ReturnToSlot()
    {
        _rigidbody.linearVelocity = Vector3.zero;
        transform.position = _ballSlotTransform.position;
    }
}
