using UnityEngine;

public class WorldClue : Interactable
{
    private bool found;
    private void Awake() { prompt = "Taş işaretini incele"; }

    public override void Interact(GameObject actor)
    {
        if (found) return;
        if (QuestManager.Instance == null || !QuestManager.Instance.CanFindClue())
        {
            Debug.Log("Önce köy büyüğünden görevi öğrenmelisin.");
            return;
        }
        found = true;
        prompt = "İşaret incelendi";
        QuestManager.Instance.FindClue();
        var renderer = GetComponent<Renderer>();
        if (renderer != null) renderer.material.color = new Color(0.25f, 0.85f, 1f);
    }
}
