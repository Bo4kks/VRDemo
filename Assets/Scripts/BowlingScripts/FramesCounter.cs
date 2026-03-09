using System;
using System.Diagnostics;
using UnityEngine;

public class FramesCounter : MonoBehaviour
{
    public static event Action OnFramesCountChanged;
    public static event Action OnFrameOver;

    [SerializeField] private int _framesCount = 0;

    public int FramesCount
    {
        get
        {
            return _framesCount;
        }
        private set
        {
            _framesCount = value;
            OnFramesCountChanged?.Invoke();
        }
    }

    private void OnEnable()
    {
        TryCounter.OnTryCountChanged += IncrementFramesCount;
    }

    private void OnDisable()
    {
        TryCounter.OnTryCountChanged -= IncrementFramesCount;
    }

    private void IncrementFramesCount(int count)
    {
        if (count == 2)
        {
            FramesCount++;
            OnFrameOver?.Invoke();
        }
    }
}
