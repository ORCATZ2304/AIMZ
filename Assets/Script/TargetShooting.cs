using System;
using Unity.VisualScripting;
using UnityEngine;

public class TargetShooting : MonoBehaviour
{
    public static Action OnTargetMissed;

    [SerializeField] Camera cam;
    [SerializeField] AudioManager audioManager;

    void Update()
    {
        if (Timer.GameEnded || GameManager.GamePaused)
            return;

        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f));
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                Target target = hit.collider.gameObject.GetComponent<Target>();

                if (target != null)
                {
                    audioManager.playSFX(audioManager.pop);
                    target.Hit();
                }
                else
                {
                    OnTargetMissed?.Invoke();
                }
            }
            else
            {
                OnTargetMissed?.Invoke();
            }
        }
    }
}
