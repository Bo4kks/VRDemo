using System;
using UnityEngine;

public class BowlingPoints : MonoBehaviour
{
    public static event Action OnPointsChanged;

    [SerializeField] private int _points;

    public int Points
    {
        get
        {
            return _points;
        }
        private set
        {
            _points = value;
            OnPointsChanged?.Invoke();
        }
    }

    private void OnEnable()
    {
        Skittle.OnSkittleFall += AddPoint;
    }

    private void OnDisable()
    {
        Skittle.OnSkittleFall -= AddPoint;
    }

    private void AddPoint()
    {
        Points++;
    }
}