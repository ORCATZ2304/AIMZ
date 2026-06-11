using TMPro;
using UnityEngine;

public class Miss : MonoBehaviour
{
    [SerializeField] TMP_Text text;
    public static int MissValue { get; private set; }

    void Awake()
    {
        MissValue = 0;
    }

    void OnEnable()
    {
        TargetShooting.OnTargetMissed -= OnTargetMissed;
        TargetShooting.OnTargetMissed += OnTargetMissed;
    }

    void OnDisable()
    {
        TargetShooting.OnTargetMissed -= OnTargetMissed;
    }

    void OnTargetMissed()
    {
        MissValue++;
        text.text = $"Miss: {MissValue}";
    }
}
