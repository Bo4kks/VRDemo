using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;

public class Skittle : MonoBehaviour
{
    public static event Action OnSkittleFall;

    [Header("Skittle Components")]
    [SerializeField] private MeshRenderer _skittleMesh;

    [Header("Skittle Settings")]
    [SerializeField] private bool _isActive = true;

    [Header("Skittle Reset Point")]
    [SerializeField] private Transform _resetPoint;

    [Header("Dootween Settings")]
    [SerializeField] private float _spawnHeight;
    [SerializeField] private float _spawnDuration;

    private Rigidbody _rigidBody;

    private SphereCollider _sphereCollider;

    private const string _bowlingFloorString = "BowlingFloor";

    private float _returnRoutineDelay = 1f;

    public bool IsActive
    {
        get
        {
            return _isActive;
        }
        private set
        {
            _isActive = value;
        }
    }

    private void Awake()
    {
        _rigidBody = GetComponent<Rigidbody>();
        _sphereCollider = GetComponent<SphereCollider>();
    }

    private void OnEnable()
    {
        FramesCounter.OnFrameOver += StartReturnSkittleRoutine;
    }

    private void OnDisable()
    {
        FramesCounter.OnFrameOver -= StartReturnSkittleRoutine;
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(_bowlingFloorString))
        {
            DeactivateSkittleMesh();
            OnSkittleFall?.Invoke();
        }
    }

    private void DeactivateSkittleMesh()
    {
        _sphereCollider.enabled = false;
        _skittleMesh.enabled = false;
        IsActive = false;
    }

    private void ActivateSkittleMesh()
    {
        _skittleMesh.enabled = true;
        IsActive = true;
    }

    private void StartReturnSkittleRoutine() => StartCoroutine(ReturnSkittleRoutine());

    private void ReturnSkittle()
    {
        if (IsActive)
        {
            return;
        }

        ActivateSkittleMesh();

        _rigidBody.linearVelocity = Vector3.zero;
        _rigidBody.angularVelocity = Vector3.zero;
        _rigidBody.isKinematic = true;

        Vector3 startPos = _resetPoint.position + Vector3.up * _spawnHeight;

        transform.position = startPos;
        transform.rotation = _resetPoint.rotation;

        transform.DOMove(_resetPoint.position, _spawnDuration)
            .SetEase(Ease.OutBounce)
            .OnComplete(() =>
            {
                _rigidBody.isKinematic = false;
            });

        _sphereCollider.enabled = true;
    }

    private IEnumerator ReturnSkittleRoutine()
    {
        yield return new WaitForSeconds(_returnRoutineDelay);
        ReturnSkittle();
    }

    [ContextMenu("ReturnSkittle")]
    private void ReturnSkittleContextMenu()
    {
        ReturnSkittle();
    }
}
