using UnityEngine;

public class HandPoseController : MonoBehaviour
{
    [Header("Hand Pose Data")]
    [SerializeField] private HandPoseData _defaultHandPose;

    [Header("Bones")]
    [SerializeField] private Transform[] _bones;

    public void ApplyPose(HandPoseData poseData)
    {
        int count = Mathf.Min(_bones.Length, poseData.localRotations.Length);

        for (int i = 0; i < count; i++)
        {
            _bones[i].localRotation = poseData.localRotations[i];
        }
    }

    public void RestoreDefaultPose()
    {
        if (_defaultHandPose == null)
        {
            Debug.Log("No default pose data");
            return;
        }

        int count = Mathf.Min(_bones.Length, _defaultHandPose.localRotations.Length);

        for (int i = 0; i < count; i++)
        {
            _bones[i].localRotation = _defaultHandPose.localRotations[i];
        }
    }
}
