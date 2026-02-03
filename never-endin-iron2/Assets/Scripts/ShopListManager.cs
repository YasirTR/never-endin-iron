using UnityEngine;
using System.Collections.Generic;
using System.Linq;

//Mağazanın o anki rastgele envanterini tutan ve gösteren sınıf
public class ShopItemInstance
{
    public ItemData item;
    public int randomizedPrice;
    public int stock;

    public ShopItemInstance(ItemData baseItem)
    {
        this.item = baseItem;
        this.stock = 1;
        
        float basePrice = baseItem.price;
        float percentageChange = Random.Range(-0.075f, 0.10f); 
        this.randomizedPrice = Mathf.RoundToInt(basePrice + (basePrice * percentageChange));
        
        if (this.randomizedPrice <= 0)
        {
            this.randomizedPrice = 1;
        }
    }
}


public class ShopListManager : MonoBehaviour
{
    [Header("Bağlantılar")]
    [SerializeField] private ItemDatabase itemDatabase;
    [SerializeField] private GameObject buySlotPrefab;
    [SerializeField] private Transform slotsParent;

    [Header("Market Ayarları")]
    [SerializeField] private int minItems = 8;
    [SerializeField] private int maxItems = 12;
    
    private static List<ShopItemInstance> currentShopInventory;
    
    void Start()
    {
        if (itemDatabase == null && PartyManager.Instance != null)
        {
            itemDatabase = PartyManager.Instance.itemDatabase;
        }
        
        itemDatabase.InitializeDatabase(); 
        
        if (currentShopInventory == null)
        {
            GenerateRandomInventory();
        }
        
        DisplayShopList();
    }
    
    void GenerateRandomInventory()
    {
        currentShopInventory = new List<ShopItemInstance>();
        
        List<ItemData> buyableItems = itemDatabase.allItems
            .Where(item => item.price > 0)
            .OrderBy(x => Random.value)
            .ToList();
        
        int itemCount = Random.Range(minItems, maxItems + 1);
        
        for (int i = 0; i < itemCount; i++)
        {
            if (i >= buyableItems.Count) break;
            
            ShopItemInstance newShopItem = new ShopItemInstance(buyableItems[i]);
            currentShopInventory.Add(newShopItem);
        }
    }
    
    void DisplayShopList()
    {
        foreach (Transform child in slotsParent)
        {
            Destroy(child.gameObject);
        }
        
        foreach (ShopItemInstance shopInstance in currentShopInventory)
        {
            GameObject newSlot = Instantiate(buySlotPrefab, slotsParent);
            BuySlot_UI slotScript = newSlot.GetComponent<BuySlot_UI>();
            if (slotScript != null)
            {
                slotScript.Setup(shopInstance);
            }
        }
    }
}