using System;
using UnityEngine;

public class TryCounter : MonoBehaviour
{
    public static event Action<int> OnTryCountChanged;

    [SerializeField] private int _tryCount = 0;

    public int TryCount
    {
        get
        {
            return _tryCount;
        }
        private set
        {
            OnTryCountChanged?.Invoke(value);
            _tryCount = value;
        }
    }

    private void OnEnable()
    {
        ReturnBallToSlot.OnBallInReturnZone += IncrementTryCount;
    }

    private void OnDisable()
    {
        ReturnBallToSlot.OnBallInReturnZone -= IncrementTryCount;
    }

    private void IncrementTryCount()
    {
        TryCount++;
 
        CheckTryCount();
    }

    private void CheckTryCount()
    {
        if (TryCount >= 2)
        {
            SetTryCountToZero();
        }
    }

    private void SetTryCountToZero()
    {
        TryCount = 0;
    }
}

