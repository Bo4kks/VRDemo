using TMPro;
using UnityEngine;

public class BowllingPointsUI : MonoBehaviour
{
    [SerializeField] private BowlingPoints _bowlingPoints;

    private TextMeshProUGUI _pointsCount;

    private void Awake()
    {
        _pointsCount = GetComponent<TextMeshProUGUI>();
    }

    private void OnEnable()
    {
        BowlingPoints.OnPointsChanged += SetPoints;
    }

    private void OnDisable()
    {
        BowlingPoints.OnPointsChanged -= SetPoints;
    }

    private void SetPoints() => _pointsCount.text = _bowlingPoints.Points.ToString();
}
