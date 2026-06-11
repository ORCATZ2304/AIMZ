using Unity.VisualScripting;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] Transform cameraholder;
    [SerializeField] GameManager gameManager;

    float verticalLookRotation;

    void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Update()
    {
        if (Timer.GameEnded || GameManager.GamePaused)
            return;

        transform.Rotate(Vector3.up * Input.GetAxisRaw("Mouse X") * gameManager.returnMouseSense());

        verticalLookRotation -= Input.GetAxisRaw("Mouse Y") * gameManager.returnMouseSense();
        verticalLookRotation = Mathf.Clamp(verticalLookRotation, -90f, 90f);
        cameraholder.localEulerAngles = new Vector3(verticalLookRotation, 0, 0);
    }
}
