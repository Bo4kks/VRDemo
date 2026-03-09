using System;
using UnityEngine;

public class ReturnBallToSlot : MonoBehaviour
{
    public static event Action OnBallInReturnZone;

    [SerializeField] private TryCounter _tryCounter;

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<BowlingBall>() != null)
        {
            other.GetComponent<BowlingBall>().ReturnToSlot();
            OnBallInReturnZone?.Invoke();
        }
    }
}

