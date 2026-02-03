using UnityEngine;
using System.Collections.Generic;

//partiyi, kuşanma ve market mantığını yönetir
public class PartyManager : MonoBehaviour
{
    public static PartyManager Instance { get; private set; }

    [Header("Veri Tabanları")]
    public ItemDatabase itemDatabase; 

    [Header("Parti Listesi")]
    public List<Character_Stats> playerPartyList = new List<Character_Stats>(); 
    
    [Header("Aktif Karakter")]
    public Character_Stats currentlySelectedCharacter;

    [Header("Referanslar")]
    [HideInInspector]
    public PlayerInventory playerInventory;
    
    public event System.Action<Character_Stats> OnCharacterSelected;
    public event System.Action OnEquipmentChanged;


    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;

        }
        
        playerInventory = GetComponent<PlayerInventory>();
    }
    
    
    public bool BuyItem(ShopItemInstance shopInstance)
    {
        if (shopInstance == null || shopInstance.item == null) return false;
        
        if (shopInstance.stock <= 0)
        {
            Debug.Log(shopInstance.item.itemName + " tükendi.");
            return false;
        }
        
        if (playerInventory.RemoveMoney(shopInstance.randomizedPrice))
        {
            playerInventory.AddItem(shopInstance.item.itemID, 1);
            
            shopInstance.stock--; 
            
            Debug.Log(shopInstance.item.itemName + " satın alındı.");
            return true;
        }
        else
        {
            Debug.Log(shopInstance.item.itemName + " satın alınamadı. Yetersiz bakiye.");
            return false;
        }
    }

    public void SellItem(InventorySlot slotToSell)
    {
        if (slotToSell == null || slotToSell.item == null) return;

        int sellPrice = Mathf.RoundToInt(slotToSell.item.price * 0.8f);
        if (sellPrice <= 0) sellPrice = 1;

        playerInventory.RemoveItem(slotToSell.item, 1);
        playerInventory.AddMoney(sellPrice);
    }
    
    public void SetPartyList(List<Character_Stats> allPlayerCharacters)
    {
        playerPartyList = allPlayerCharacters;
    }

    public void SelectCharacter(Character_Stats character)
    {
        currentlySelectedCharacter = character;
        OnCharacterSelected?.Invoke(character);
    }
    
    public Character_Stats GetCurrentCharacter()
    {
        return currentlySelectedCharacter;
    }

    public void EquipItem(ItemData itemToEquip)
    {
        if (currentlySelectedCharacter == null) return;
        CharClass activeChar = currentlySelectedCharacter.CS;
        if (activeChar == null) return;
        if (itemToEquip.requiredClassType != 0 && itemToEquip.requiredClassType != activeChar.Type) return;

        ItemData oldItem = null; 
        switch (itemToEquip.equipmentSlotType)
        {
            case EquipmentSlotType.Sword:
                if (activeChar.Type != 1) return; 
                oldItem = activeChar.swordSlot;
                activeChar.swordSlot = itemToEquip;
                break;
            case EquipmentSlotType.Shield:
                if (activeChar.Type != 1) return;
                oldItem = activeChar.shieldSlot;
                activeChar.shieldSlot = itemToEquip;
                break;
            case EquipmentSlotType.Staff:
                if (activeChar.Type != 2) return;
                oldItem = activeChar.staffSlot;
                activeChar.staffSlot = itemToEquip;
                break;
            case EquipmentSlotType.Bow:
                if (activeChar.Type != 3) return;
                oldItem = activeChar.bowSlot;
                activeChar.bowSlot = itemToEquip;
                break;
            case EquipmentSlotType.Arrow:
                if (activeChar.Type != 3) return;
                oldItem = activeChar.arrowSlot;
                activeChar.arrowSlot = itemToEquip;
                break;
            case EquipmentSlotType.Dagger:
                if (activeChar.Type != 4) return;
                oldItem = activeChar.daggerSlot;
                activeChar.daggerSlot = itemToEquip;
                break;
        }
        
        playerInventory.RemoveItem(itemToEquip, 1);
        if (oldItem != null)
        {
            playerInventory.AddItem(oldItem.itemID, 1);
        }
        
        OnEquipmentChanged?.Invoke();
    }
}