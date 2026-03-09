using UnityEngine;

[CreateAssetMenu(menuName = "VR/Hand Pose Data")]
public class HandPoseData : ScriptableObject
{
    public Vector3[] localPositions;
    public Quaternion[] localRotations;
}
