using UnityEngine;
using UnityEngine.UI;
using TMPro;


// Mağazanın "Satın Al" listesindeki tek bir slotu yönetir
public class BuySlot_UI : MonoBehaviour
{
    [Header("UI Elemanları")]
    [SerializeField] private Image itemIcon;
    [SerializeField] private TextMeshProUGUI itemNameText;
    [SerializeField] private TextMeshProUGUI itemPriceText;
    [SerializeField] private Button buyButton;

    
    private ShopItemInstance currentInstance;

    
    //Bu slotu rastgele oluşturulmuş market verisiyle doldurur
    public void Setup(ShopItemInstance shopInstance)
    {
        currentInstance = shopInstance;
        ItemData item = currentInstance.item;
        
        if (itemIcon != null)
        {
            itemIcon.sprite = item.icon;
            itemIcon.enabled = (item.icon != null);
        }
        if (itemNameText != null) 
            itemNameText.text = item.itemName;
        
        if (buyButton != null)
        {
            buyButton.onClick.RemoveAllListeners();
            buyButton.onClick.AddListener(OnBuyButtonClicked);
        }
        
        
        CheckStockState();
    }
    
    // satın al butonuna tıklandığında
    private void OnBuyButtonClicked()
    {
        
        if (currentInstance != null && currentInstance.stock > 0)
        {
            bool purchaseSuccessful = PartyManager.Instance.BuyItem(currentInstance);
            
            if (purchaseSuccessful)
            {
                CheckStockState();
            }
        }
    }
    
    //slotun stok durumunu kontrol eder ve ui'ı günceller
    private void CheckStockState()
    {
        // Kural 3: Stok kontrolü
        if (currentInstance.stock <= 0)
        {
            // Eşya tükendiyse
            if (buyButton != null)
                buyButton.interactable = false;
            
            if (itemPriceText != null)
                itemPriceText.text = "Tükendi";
        }
        else
        {
            if (buyButton != null)
                buyButton.interactable = true;
            
            if (itemPriceText != null)
                itemPriceText.text = currentInstance.randomizedPrice.ToString() + " G";
        }
    }
}