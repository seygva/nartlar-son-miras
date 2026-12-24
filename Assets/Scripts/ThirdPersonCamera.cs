using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    public Transform target;
    public Transform cameraTransform;
    public Vector3 targetOffset = new Vector3(0f, 1.55f, 0f);
    public float distance = 4.8f;
    public float sensitivity = 2.2f;
    public float minPitch = -25f;
    public float maxPitch = 65f;
    public float smoothSpeed = 14f;
    private float yaw;
    private float pitch = 18f;
    private int lookFingerId = -1;
    public float touchSensitivity = 0.16f;

    private void Start()
    {
        if (cameraTransform == null && Camera.main != null) cameraTransform = Camera.main.transform;
        if (target != null) yaw = target.eulerAngles.y;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void HandleTouchLook()
    {
        if (Input.touchCount == 0) { lookFingerId = -1; return; }

        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);
            if (lookFingerId == -1 && touch.phase == TouchPhase.Began &&
                touch.position.x > Screen.width * 0.52f &&
                touch.position.y > Screen.height * 0.32f)
                lookFingerId = touch.fingerId;

            if (touch.fingerId != lookFingerId) continue;
            if (touch.phase == TouchPhase.Moved)
            {
                yaw += touch.deltaPosition.x * touchSensitivity;
                pitch -= touch.deltaPosition.y * touchSensitivity;
                pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
            }
            if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                lookFingerId = -1;
        }
    }

    private void LateUpdate()
    {
        if (target == null || cameraTransform == null) return;
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            bool wasLocked = Cursor.lockState == CursorLockMode.Locked;
            Cursor.lockState = wasLocked ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = wasLocked;
        }
        if (Application.isMobilePlatform)
        {
            HandleTouchLook();
        }
        else if (Cursor.lockState == CursorLockMode.Locked)
        {
            yaw += Input.GetAxis("Mouse X") * sensitivity * 3f;
            pitch -= Input.GetAxis("Mouse Y") * sensitivity * 3f;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 focus = target.position + targetOffset;
        Vector3 desired = focus - rotation * Vector3.forward * distance;
        cameraTransform.position = Vector3.Lerp(cameraTransform.position, desired, smoothSpeed * Time.deltaTime);
        cameraTransform.rotation = Quaternion.Slerp(cameraTransform.rotation, rotation, smoothSpeed * Time.deltaTime);
    }
}
