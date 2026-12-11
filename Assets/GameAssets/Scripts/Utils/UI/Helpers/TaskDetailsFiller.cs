using TMPro;
using UnityEngine;

public class TaskDetailsFiller : MonoBehaviour
{
    [SerializeField] private TMP_Text taskCountText;
    private void OnEnable()
    {
        if(taskCountText!=null)
        {
            taskCountText.text = "Tasks: " + TaskManager.Instance.currentTaskCount.Value;
        }
    }
}
