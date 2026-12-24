using UnityEngine;

public class QuestNPC : Interactable
{
    private void Reset() { prompt = "Köy büyüğüyle konuş"; }

    public override void Interact(GameObject actor)
    {
        if (QuestManager.Instance == null) return;
        if (QuestManager.Instance.State == QuestManager.QuestState.NotStarted)
            QuestManager.Instance.StartQuest();
        else if (QuestManager.Instance.State == QuestManager.QuestState.ClueFound)
            QuestManager.Instance.CompleteQuest();
        else
            Debug.Log(QuestManager.Instance.CurrentMessage);
    }
}
