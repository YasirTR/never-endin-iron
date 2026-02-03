using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemPanelScript : MonoBehaviour
{
    public TextMeshProUGUI itemNameText, itemDescriptionText, priceText;
    public Image icon;

    private ItemData item;
    private int marketPrice;

    public void SetValues(ItemData itemToDisplay, int marketValue)
    {
        item = itemToDisplay;
        marketPrice = marketValue;
        itemNameText.text = item.itemName;
        itemDescriptionText.text = item.description;
        priceText.text = marketValue.ToString("F0");
        icon.sprite = item.icon;
    }

}
