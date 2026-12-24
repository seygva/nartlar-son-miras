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

        if (focused != null && Input.GetKeyDown(KeyCode.E))
            focused.Interact(gameObject);
    }

    private void OnGUI()
    {
        if (focused == null) return;
        GUI.Box(new Rect(Screen.width * 0.5f - 145, Screen.height - 92, 290, 38), "[E] " + focused.Prompt);
        if (QuestManager.Instance != null)
            GUI.Label(new Rect(18, 18, 520, 52), QuestManager.Instance.CurrentMessage);
    }
}
