using TMPro;
using UnityEngine;

public class TaskDetailsFiller : MonoBehaviour
{
    [SerializeField] private TMP_Text taskCountText;
    [SerializeField] private TMP_Text monsterCountText;
    private void OnEnable()
    {
        if(taskCountText!=null)
        {
            taskCountText.text = "Tasks: " + TaskManager.Instance.currentTaskCount.Value;
        }

        if(monsterCountText!=null)
        {
            monsterCountText.text = "Monsters: " + MonsterManager.Instance.monsterCountNetworked.Value;
        }
    }
}
