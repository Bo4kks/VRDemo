using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class GrabbableHandPose : MonoBehaviour
{
    [Header("Hand Pose Data")]
    [SerializeField] private HandPoseData _leftHandPose;
    [SerializeField] private HandPoseData _rightHandPose;

    [Header("Hand Controllers")]
    [SerializeField] private HandPoseController _leftHandController;
    [SerializeField] private HandPoseController _rightHandController;

    private XRGrabInteractable grabInteractable;

    private void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
    }

    private void OnEnable()
    {
        grabInteractable.selectEntered.AddListener(OnGrab);
        grabInteractable.selectExited.AddListener(OnRelease);
    }

    private void OnDisable()
    {
        grabInteractable.selectEntered.RemoveListener(OnGrab);
        grabInteractable.selectExited.RemoveListener(OnRelease);
    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        var interactor = args.interactorObject;

        if (interactor is XRBaseInteractor baseInteractor)
        {
            if (baseInteractor.handedness == InteractorHandedness.Left)
            {
                if (_leftHandController != null && _leftHandPose != null)
                {
                    _leftHandController.ApplyPose(_leftHandPose);
                }
            }
            else if (baseInteractor.handedness == InteractorHandedness.Right)
            {
                if (_rightHandController != null && _rightHandPose != null)
                {
                    _rightHandController.ApplyPose(_rightHandPose);
                }
            }
        }
    }

    private void OnRelease(SelectExitEventArgs args)
    {
        var interactor = args.interactorObject;

        if (interactor is XRBaseInteractor baseInteractor)
        {
            if (baseInteractor.handedness == InteractorHandedness.Left)
            {
                if (_leftHandController != null)
                {
                    _leftHandController.RestoreDefaultPose();
                }
            }
            else if (baseInteractor.handedness == InteractorHandedness.Right)
            {
                if (_rightHandController != null)
                {
                    _rightHandController.RestoreDefaultPose();
                }
            }
        }
    }
}
