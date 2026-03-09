using UnityEngine;
using UnityEngine.Android;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRGrabInteractable))]
public class GrabMovementStabilizer : MonoBehaviour
{
    private XRGrabInteractable _grabInteractable;

    private void Awake()
    {
        _grabInteractable = GetComponent<XRGrabInteractable>();
    }

    private void OnEnable()
    {
        _grabInteractable.selectEntered.AddListener(OnGrab);
        _grabInteractable.selectExited.AddListener(OnRelease);
    }

    private void OnDisable()
    {
        _grabInteractable.selectEntered.RemoveListener(OnGrab);
        _grabInteractable.selectExited.RemoveListener(OnRelease);
    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        _grabInteractable.movementType = XRBaseInteractable.MovementType.Instantaneous;
    }

    private void OnRelease(SelectExitEventArgs args)
    {
        if (!args.isCanceled)
        {
            _grabInteractable.movementType = XRBaseInteractable.MovementType.VelocityTracking;
        }
    }
}

