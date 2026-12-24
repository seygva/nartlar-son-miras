using UnityEngine;

public class PlayerInteractor : MonoBehaviour
{
    public Transform view;
    public float distance = 3.2f;
    private Interactable focused;

    private void Awake()
    {
        if (view == null && Camera.main != null) view = Camera.main.transform;
    }

    private void Update()
    {
        focused = null;
        if (view != null && Physics.Raycast(view.position, view.forward, out RaycastHit hit, distance))
            focused = hit.collider.GetComponentInParent<Interactable>();

        bool interact = Input.GetKeyDown(KeyCode.E) ||
                        (Application.isMobilePlatform && MobileControls.ConsumeInteract());
        if (focused != null && interact) focused.Interact(gameObject);
    }

    private void OnGUI()
    {
        if (QuestManager.Instance != null)
            GUI.Box(new Rect(12, 12, Mathf.Min(430, Screen.width - 24), 62), "GÖREV\n" + QuestManager.Instance.CurrentMessage);
        if (focused != null)
            GUI.Box(new Rect(Screen.width * 0.5f - 145, Screen.height - 92, 290, 38), "[E] " + focused.Prompt);
    }
}
