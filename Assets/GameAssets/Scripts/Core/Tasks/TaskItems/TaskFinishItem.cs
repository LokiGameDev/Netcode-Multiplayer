using TMPro;
using UnityEngine;

public class TaskFinishItem : MonoBehaviour, ITaskFinishItem
{
    [SerializeField] private string FinshItemName;
    [SerializeField] private TMP_Text itemNameText;

    public string itemName { get { return FinshItemName;} }

    private void OnEnable()
    {
        if(itemNameText!=null) itemNameText.text = itemName;
    } 

    public void ItemTaken()
    {
        gameObject.SetActive(false);
    }
}
