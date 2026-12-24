using UnityEngine;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance { get; private set; }
    public enum QuestState { NotStarted, Active, ClueFound, Completed }
    public QuestState State { get; private set; } = QuestState.NotStarted;

    private string message = "Köy büyüğüyle konuş.";
    public string CurrentMessage => message;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void StartQuest()
    {
        if (State != QuestState.NotStarted) return;
        State = QuestState.Active;
        message = "Orman patikasını takip et ve eski taş işaretini araştır.";
        Debug.Log(message);
    }

    public bool CanFindClue() => State == QuestState.Active;

    public void FindClue()
    {
        if (State != QuestState.Active) return;
        State = QuestState.ClueFound;
        message = "Taş işaretin üzerindeki sembolü buldun. Köye dön ve köy büyüğüyle konuş.";
        Debug.Log(message);
    }

    public void CompleteQuest()
    {
        if (State != QuestState.ClueFound) return;
        State = QuestState.Completed;
        message = "Görev tamamlandı: İzlerin Ardında. İlk sırrın izini sürdün.";
        Debug.Log(message);
    }
}
