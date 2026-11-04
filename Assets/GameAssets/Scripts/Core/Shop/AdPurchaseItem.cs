using TMPro;
using UnityEngine;

/// <summary>Displays one purchasable gem amount and its price.</summary>
public class AdPurchaseItem : MonoBehaviour
{
    [Tooltip("Number of gems included in this purchase.")]
    [SerializeField] private int AmountOfGems = 0;

    [Tooltip("Text displaying the gem amount.")]
    [SerializeField] private TMP_Text gemsAmountText;

    private GemsPurchaseManager gemsPurchaseManager;

    /// <summary>Initializes the displayed price and purchase manager.</summary>
    private void Start()
    {
        gemsAmountText.text = $"{AmountOfGems} Gems";
        gemsPurchaseManager = GameManager.Instance.GetGemsPurchaseManager();
    }

    /// <summary>Requests the configured gem purchase.</summary>
    public void PurchaseGems()
    {
        gemsPurchaseManager.WatchAdForGems(AmountOfGems);
    }
}
