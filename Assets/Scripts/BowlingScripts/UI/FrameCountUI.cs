using TMPro;
using UnityEngine;

public class FrameCountUI : MonoBehaviour
{
    [SerializeField] private FramesCounter _frameCounter;

    private TextMeshProUGUI _frameCount;

    private void Awake()
    {
        _frameCount = GetComponent<TextMeshProUGUI>();
    }

    private void OnEnable()
    {
        FramesCounter.OnFramesCountChanged += SetFrameCount;
    }

    private void OnDisable()
    {
        FramesCounter.OnFramesCountChanged -= SetFrameCount;
    }

    private void SetFrameCount()
    {
        _frameCount.text = _frameCounter.FramesCount.ToString();
    }
}
