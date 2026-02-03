using UnityEngine;
using UnityEngine.UI;
using TMPro;


//marketin satış listesindeki tek bir slotu yönetir
public class SellSlot_UI : MonoBehaviour
{
    [Header("UI Elemanları")]
    [SerializeField] private Image itemIcon;
    [SerializeField] private TextMeshProUGUI amountText;
    [SerializeField] private Button sellButton;
    [SerializeField] private TextMeshProUGUI itemNameText;
    [SerializeField] private TextMeshProUGUI itemSellPriceText;

    private InventorySlot currentSlotData;

    public void Setup(InventorySlot slotData, PlayerInventory inv)
    {
        currentSlotData = slotData;
        ItemData item = currentSlotData.item;

        if (itemIcon != null)
        {
            itemIcon.sprite = item.icon;
            itemIcon.enabled = (item.icon != null);
        }
        if (itemNameText != null)
            itemNameText.text = item.itemName;

        if (amountText != null)
        {
            if (item.isStackable && currentSlotData.amount > 1)
            {
                amountText.text = "x" + currentSlotData.amount.ToString();
                amountText.enabled = true;
            }
            else
                amountText.enabled = false;
        }
        
        int sellPrice = Mathf.RoundToInt(item.price * 0.8f);
        if (sellPrice <= 0) sellPrice = 1;
        
        if (itemSellPriceText != null)
            itemSellPriceText.text = sellPrice.ToString() + " G";

        if (sellButton != null)
        {
            sellButton.onClick.RemoveAllListeners();
            sellButton.onClick.AddListener(OnSellButtonClicked);
        }
    }

    public void SetupForInv(InventorySlot slotData, PlayerInventory inv)
    {
        currentSlotData = slotData;
        ItemData item = currentSlotData.item;

        if (itemIcon != null)
        {
            itemIcon.sprite = item.icon;
            itemIcon.enabled = (item.icon != null);
        }
        if (itemNameText != null)
            itemNameText.text = item.itemName;

        if (amountText != null)
        {
            if (item.isStackable && currentSlotData.amount > 1)
            {
                amountText.text = "x" + currentSlotData.amount.ToString();
                amountText.enabled = true;
            }
            else
                amountText.enabled = false;
        }

        if (sellButton != null)
        {
            sellButton.onClick.RemoveAllListeners();
            sellButton.onClick.AddListener(openEquipPanel);
        }
    }
    public void SetupForDeadPanel(InventorySlot slotData, PlayerInventory inv)
    {
        currentSlotData = slotData;
        ItemData item = currentSlotData.item;

        if (itemIcon != null)
        {
            itemIcon.sprite = item.icon;
            itemIcon.enabled = (item.icon != null);
        }
        if (itemNameText != null)
            itemNameText.text = item.itemName;

        if (amountText != null)
        {
            if (item.isStackable && currentSlotData.amount > 1)
            {
                amountText.text = "x" + currentSlotData.amount.ToString();
                amountText.enabled = true;
            }
            else
                amountText.enabled = false;
        }

        if (sellButton != null)
        {
            sellButton.onClick.RemoveAllListeners();
            sellButton.onClick.AddListener(SelectItem);            
        }
    }

    public void openEquipPanel()
    {
        SetupForInv(currentSlotData, null);
    }
    public void SelectItem()
    {
        GameManagerS.instance.AfterDeadList(currentSlotData.item);
    }

    private void OnSellButtonClicked()
    {
        PartyManager.Instance.SellItem(currentSlotData);
    }
}