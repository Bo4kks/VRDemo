using UnityEditor;
using UnityEngine;

public class HandPoseAuthoring : MonoBehaviour
{
    [Header("Pose Data")]
    [SerializeField] private HandPoseData _poseData;
    [SerializeField] HandPoseData _defaultPoseData;

    [Header("Bones")]
    [SerializeField] private Transform[] _bones;


    [ContextMenu("Save Pose")]
    public void SavePose()
    {
        _poseData.localPositions = new Vector3[_bones.Length];
        _poseData.localRotations = new Quaternion[_bones.Length];

        for (int i = 0; i < _bones.Length; i++)
        {
            _poseData.localPositions[i] = _bones[i].localPosition;
            _poseData.localRotations[i] = _bones[i].localRotation;
        }
            
#if UNITY_EDITOR
        EditorUtility.SetDirty(_poseData);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
#endif

        Debug.Log("Pose Saved and written to disk");
    }

    [ContextMenu("Set Pose To Default")]
    public void RestoreDefaultPose()
    {
        if (_defaultPoseData == null)
        {
            Debug.Log("No default pose data");
            return;
        }

        int count = Mathf.Min(_bones.Length, _defaultPoseData.localRotations.Length);

        for (int i = 0; i < count; i++)
        {
            _bones[i].localRotation = _defaultPoseData.localRotations[i];
        }
    }
}
