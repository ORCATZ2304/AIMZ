using TMPro;
using UnityEngine;

public class Accuracy : MonoBehaviour
{
    [SerializeField] TMP_Text accuracyText;

    void OnEnable()
    {
        Timer.OnGameEnded += CalculateAccuracy;
    }

    void OnDisable()
    {
        Timer.OnGameEnded -= CalculateAccuracy;
    }

    void CalculateAccuracy()
    {
        float accuracy = (float)Score.ScoreValue / (float)(Score.ScoreValue + Miss.MissValue);
        accuracy *= 100f;
        accuracyText.text = $"Accuracy : {accuracy.ToString("0")}%";
    }
}
