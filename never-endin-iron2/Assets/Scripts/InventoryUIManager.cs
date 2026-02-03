using System.Collections.Generic;
using UnityEngine;


public enum InventoryFilter
{
    All,            
    EquipmentOnly,  
    PotionsOnly     
}


public class InventoryUIManager : MonoBehaviour
{
    [Header("Panel Ayarları")]
    [Tooltip("Bu panel hangi eşyaları filtreleyip göstermeli?")]
    public InventoryFilter filter = InventoryFilter.All;

    [Header("Bağlantılar")]
    [SerializeField] private PlayerInventory playerInventory;
    [SerializeField] private GameObject slotPrefab;
    [SerializeField] private Transform slotsParent;
    public bool isNotMarket,isDeadpanelActive;

    private List<GameObject> createdSlots = new List<GameObject>();

    void Start()
    {
        if(playerInventory == null)
            playerInventory = FindObjectOfType<PlayerInventory>();
        
        playerInventory.OnInventoryChanged += UpdateUI;
        
        if (PartyManager.Instance != null)
        {
            PartyManager.Instance.OnCharacterSelected += RefreshAllSlotButtons;
        }

        UpdateUI();
    }

    private void OnDestroy()
    {
        if (playerInventory != null)
            playerInventory.OnInventoryChanged -= UpdateUI;
            
        if (PartyManager.Instance != null)
            PartyManager.Instance.OnCharacterSelected -= RefreshAllSlotButtons;
    }

    public void UpdateUI()
    {
        foreach (GameObject slot in createdSlots)
        {
            Destroy(slot);
        }
        createdSlots.Clear(); 

        List<InventorySlot> itemsToDisplay = new List<InventorySlot>(playerInventory.items);

        foreach (InventorySlot itemSlotData in itemsToDisplay)
        {
            if (itemSlotData == null || itemSlotData.item == null) continue;
            
            bool shouldDisplay = false;
            switch (filter)
            {
                case InventoryFilter.All:
                    shouldDisplay = true;
                    break;
                case InventoryFilter.EquipmentOnly:
                    shouldDisplay = (itemSlotData.item.itemType == ItemType.Equipment);
                    break;
                case InventoryFilter.PotionsOnly:
                    shouldDisplay = (itemSlotData.item.itemType == ItemType.Potion);
                    break;
            }
            
            if (!shouldDisplay) continue;

            GameObject newSlot = Instantiate(slotPrefab, slotsParent);
            createdSlots.Add(newSlot);

            // Script'i bul ve Setup'ı çağır
            var sellScript = newSlot.GetComponent<SellSlot_UI>();


            if (isDeadpanelActive)
            {
                
                sellScript.SetupForDeadPanel(itemSlotData, playerInventory);
            }
            else
            {
                if (sellScript != null)
                {
                    if (!isNotMarket)
                    {
                        sellScript.Setup(itemSlotData, playerInventory);
                    }
                    else
                    {
                        sellScript.SetupForInv(itemSlotData, playerInventory);
                    }

                }
                else
                {
                    var equipScript = newSlot.GetComponent<InventorySlot_UI>();
                    if (equipScript != null)
                    {
                        
                        if (!isNotMarket)
                        {
                            equipScript.Setup(itemSlotData, playerInventory);
                        }
                    }
                }
            }
            
        }
    }
    
    public void RefreshAllSlotButtons(Character_Stats newCharacter)
    {
        if (filter != InventoryFilter.EquipmentOnly) return; 

        foreach (GameObject slot in createdSlots)
        {
            var equipScript = slot.GetComponent<InventorySlot_UI>();
            if (equipScript != null)
            {
                equipScript.RefreshButtonState();
            }
        }
    }
}