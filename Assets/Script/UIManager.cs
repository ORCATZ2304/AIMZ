using UnityEngine;
using TMPro;
using Unity.VisualScripting;

public class UIManager : MonoBehaviour
{
    [SerializeField]private TMP_Text scoreResult;
    [SerializeField]private TMP_Text missResult;
    void OnEnable()
    {
        Timer.OnGameEnded += SetupPanel;
    }

    void OnDisable()
    {
        Timer.OnGameEnded -= SetupPanel;
    }

    public void SetupPanel()
    {
        scoreResult.text = $"Score : {Score.ScoreValue.ToString()}";
        missResult.text = $"Miss : {Miss.MissValue.ToString()}";
    }
}
