using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public float walkSpeed = 4.2f;
    public float runSpeed = 7f;
    public float rotationSpeed = 12f;
    public float jumpHeight = 1.35f;
    public float gravity = -22f;
    public Transform cameraTransform;

    private CharacterController controller;
    private Vector3 verticalVelocity;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    private void Update()
    {
        if (cameraTransform == null) return;
        Vector2 mobileInput = MobileControls.MoveInput;
        float x = Application.isMobilePlatform ? mobileInput.x : Input.GetAxisRaw("Horizontal");
        float z = Application.isMobilePlatform ? mobileInput.y : Input.GetAxisRaw("Vertical");
        Vector3 input = new Vector3(x, 0f, z).normalized;
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;
        forward.y = 0f; right.y = 0f;
        forward.Normalize(); right.Normalize();
        Vector3 move = (forward * input.z + right * input.x).normalized;
        bool running = Input.GetKey(KeyCode.LeftShift) || (Application.isMobilePlatform && MobileControls.RunHeld);
        float speed = running ? runSpeed : walkSpeed;

        if (move.sqrMagnitude > 0.01f)
        {
            Quaternion target = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.Slerp(transform.rotation, target, rotationSpeed * Time.deltaTime);
        }
        controller.Move(move * speed * Time.deltaTime);
        if (controller.isGrounded && verticalVelocity.y < 0f) verticalVelocity.y = -2f;
        bool jump = Input.GetButtonDown("Jump") || (Application.isMobilePlatform && MobileControls.ConsumeJump());
        if (controller.isGrounded && jump)
            verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        verticalVelocity.y += gravity * Time.deltaTime;
        controller.Move(verticalVelocity * Time.deltaTime);
    }
}
