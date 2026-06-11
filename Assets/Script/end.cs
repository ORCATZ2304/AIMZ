using UnityEngine;

public class end : MonoBehaviour
{
    [SerializeField] CanvasGroup canvasGroup;

    void OnEnable()
    {
        Timer.OnGameEnded += OnGameEnded;
    }

    void OnDisable()
    {
        Timer.OnGameEnded -= OnGameEnded;
    }

    void OnGameEnded()
    {
        canvasGroup.alpha = 1f;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
}
