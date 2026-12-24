using UnityEngine;

// Prototip için harici paket gerektirmeyen basit dokunmatik kontroller.
public class MobileControls : MonoBehaviour
{
    public static Vector2 MoveInput { get; private set; }
    public static bool RunHeld { get; private set; }
    private static bool attackPressed;
    private static bool interactPressed;
    private static bool jumpPressed;

    public static bool ConsumeAttack() { bool value = attackPressed; attackPressed = false; return value; }
    public static bool ConsumeInteract() { bool value = interactPressed; interactPressed = false; return value; }
    public static bool ConsumeJump() { bool value = jumpPressed; jumpPressed = false; return value; }

    private void OnGUI()
    {
        if (!Application.isMobilePlatform) return;

        float s = Mathf.Clamp(Screen.width * 0.14f, 64f, 108f);
        float margin = 18f;
        float left = margin;
        float bottom = Screen.height - margin - s;

        bool up = GUI.RepeatButton(new Rect(left + s, bottom - s - 8, s, s), "▲");
        bool down = GUI.RepeatButton(new Rect(left + s, bottom + s + 8, s, s), "▼");
        bool leftHeld = GUI.RepeatButton(new Rect(left, bottom, s, s), "◀");
        bool rightHeld = GUI.RepeatButton(new Rect(left + s * 2, bottom, s, s), "▶");
        MoveInput = new Vector2((rightHeld ? 1 : 0) - (leftHeld ? 1 : 0),
                                (up ? 1 : 0) - (down ? 1 : 0)).normalized;

        float actionX = Screen.width - margin - s * 2.2f;
        float actionY = Screen.height - margin - s;
        RunHeld = GUI.RepeatButton(new Rect(actionX, actionY - s - 12, s, s), "KOŞ");
        if (GUI.Button(new Rect(actionX + s + 10, actionY - s - 12, s, s), "VUR"))
            attackPressed = true;
        if (GUI.Button(new Rect(actionX + s + 10, actionY, s, s), "ETKİLEŞ"))
            interactPressed = true;
        if (GUI.Button(new Rect(actionX, actionY, s, s), "ZIPLA"))
            jumpPressed = true;
    }
}
