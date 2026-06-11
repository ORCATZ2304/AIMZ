using System;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject pause;
    [SerializeField] CanvasGroup canvasGroup;
    [SerializeField]  Slider sliderSens;

    [Header("Setting")]
    [SerializeField] float mouseSens = 1;

    public static bool GamePaused{ get; private set; }

    private void Start()
    {
        setSens();
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            if (Timer.GameEnded) return;
            pause.SetActive(!pause.activeSelf);
            if(pause.activeSelf)
            {
                Time.timeScale = 0f;

                canvasGroup.alpha = 1f;
                canvasGroup.interactable = true;
                canvasGroup.blocksRaycasts = true;

                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
                GamePaused = true;
            }
            else
            {
                Time.timeScale = 1.0f;

                canvasGroup.alpha = 0f;
                canvasGroup.interactable = false;
                canvasGroup.blocksRaycasts = false;

                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.Locked;
                GamePaused = false;
            }
        }
    }

    public float returnMouseSense()
    {
        return mouseSens;
    }

    public void setSens()
    {
        mouseSens = sliderSens.value;
    }
}
