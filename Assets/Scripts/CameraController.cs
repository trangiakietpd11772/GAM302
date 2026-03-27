using UnityEngine;
using UnityEngine.InputSystem;

using Unity.Cinemachine;

public class CameraController : MonoBehaviour
{
    public PlayerInput playerInput; // gán PlayerInput của local player
    public CinemachineVirtualCamera virtualCam;
    public float sensitivityX = 1f;
    public float sensitivityY = 1f;

    private CinemachineComposer composer;

    void Start()
    {
        composer = virtualCam.GetCinemachineComponent<CinemachineComposer>();
    }

    void LateUpdate()
    {
        if (playerInput == null || composer == null) return;

        Vector2 lookInput = playerInput.actions["Look"].ReadValue<Vector2>();

        // Xoay ngang camera
        virtualCam.transform.Rotate(Vector3.up, lookInput.x * sensitivityX, Space.World);

        // Xoay dọc camera (giới hạn góc)
        float newAngle = Mathf.Clamp(composer.m_TrackedObjectOffset.y - lookInput.y * sensitivityY, -2f, 3f);
        composer.m_TrackedObjectOffset.y = newAngle;
    }
}