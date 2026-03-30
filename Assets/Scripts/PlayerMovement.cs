using Fusion;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : NetworkBehaviour
{
    public CharacterController controller;
    public Animator animator;
    [SerializeField] private float speed = 5f;
    [SerializeField] private float rotationSpeed = 3f;

    private InputAction _moveAction;

    [Networked] public float AnimatorSpeed { get; set; }
    [Networked] public Quaternion NetworkedRotation { get; set; }

    public override void Spawned()
    {
        if (HasInputAuthority)
        {
            var playerInput = GetComponent<PlayerInput>();
            // Tìm Action Move (Phải khớp tên trong Input Action Asset)
            _moveAction = playerInput.actions.FindAction("Move");

            // Đảm bảo chuột hiện lên như bạn muốn
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    public override void FixedUpdateNetwork()
    {
        if (HasInputAuthority)
        {
            Vector2 input = _moveAction != null ? _moveAction.ReadValue<Vector2>() : Vector2.zero;
            Vector3 moveDir = Vector3.zero;

            // 1. Tính toán hướng di chuyển dựa trên Camera (Nếu có)
            if (Camera.main != null)
            {
                Vector3 camF = Camera.main.transform.forward;
                Vector3 camR = Camera.main.transform.right;
                camF.y = 0; camR.y = 0;
                moveDir = (camF.normalized * input.y + camR.normalized * input.x).normalized;
            }
            else
            {
                // Nếu không có Camera, di chuyển theo trục thế giới (World Space)
                moveDir = new Vector3(input.x, 0, input.y).normalized;
            }

            // 2. LOGIC XOAY: Nếu có di chuyển (Joystick/WASD), thì xoay theo hướng đó
            if (moveDir.sqrMagnitude > 0.01f)
            {
                NetworkedRotation = Quaternion.LookRotation(moveDir);
            }

            // Di chuyển vật lý
            float gravity = controller.isGrounded ? -1f : -9.81f;
            controller.Move((moveDir * speed + Vector3.up * gravity) * Runner.DeltaTime);

            // Cập nhật vận tốc cho Animation
            AnimatorSpeed = new Vector2(controller.velocity.x, controller.velocity.z).magnitude;
        }

        // ĐỒNG BỘ XOAY: Áp dụng cho cả bản thân và người chơi khác
        if (NetworkedRotation != default)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, NetworkedRotation, Runner.DeltaTime * rotationSpeed);
        }
    }

    public override void Render()
    {
        if (animator != null) animator.SetFloat("Speed", AnimatorSpeed);
    }
            
}
