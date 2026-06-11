using TMPro;
using UnityEngine;

public class Score : MonoBehaviour
{
    [SerializeField] TMP_Text text;
    public static int ScoreValue { get; private set; }

    void Awake()
    {
        ScoreValue = 0;
    }

    void OnEnable()
    {
        Target.OnTargetHit -= OnTargetHit;
        Target.OnTargetHit += OnTargetHit;
    }

    void OnDisable()
    {
        Target.OnTargetHit -= OnTargetHit;
    }

    void OnTargetHit()
    {
        ScoreValue++;
        text.text = $"Score: {ScoreValue}";
    }
}
