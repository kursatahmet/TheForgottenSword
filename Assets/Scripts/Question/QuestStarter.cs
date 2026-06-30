using UnityEngine;

public class QuestStarter : MonoBehaviour
{
    [SerializeField] private QuestSO quest;
    [SerializeField] private bool startOnAwake;

    private void Start()
    {
        if (startOnAwake) StartQuest();
    }

    public void StartQuest()
    {
        if (QuestManager.Instance == null) return;
        QuestManager.Instance.StartQuest(quest);
    }
}
