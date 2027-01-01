using Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class RotationCamera : MonoBehaviour
{
    private Transform cameraTarget;
    public CinemachineVirtualCamera virtualCamera;

    public float sensibilidad = 0.2f;

    private float rotacionX = 0f;
    private float rotacionY = 0f;
    public Rigidbody Player;

    void Start()
    {

        Cursor.lockState = CursorLockMode.Locked;

        cameraTarget = GetComponent<Transform>();
    }

    void FixedUpdate()
    {
        // Rotación del cuerpo a través de la física
        Player.MoveRotation(Quaternion.Euler(0f, rotacionY, 0f));
    }

    void LateUpdate()
    {
        RotarCamara();
        cameraTarget.rotation = Quaternion.Euler(rotacionX, rotacionY, 0f);


    }

    void RotarCamara()
    {
        if (Mouse.current == null) return;

        Vector2 deltaMouse = Mouse.current.delta.ReadValue();

        rotacionY += deltaMouse.x * sensibilidad;
        rotacionX -= deltaMouse.y * sensibilidad;
        rotacionX = Mathf.Clamp(rotacionX, -40f, 70f);

        Player.rotation = Quaternion.Euler(0f, rotacionY, 0f);
        cameraTarget.rotation = Quaternion.Euler(rotacionX, rotacionY, 0f);

    }

}