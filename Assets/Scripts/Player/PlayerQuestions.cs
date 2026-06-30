using UnityEngine;

public class PlayerQuestions : MonoBehaviour {
    public void Start()
    {
        if (QuestManager.Instance != null)
            QuestManager.Instance.SetPlayer(gameObject);
    }
}