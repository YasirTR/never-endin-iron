using System.Collections.Generic;
using UnityEngine;


//envanterdeki eşyaları ve oyuncunun parasını yönetir
public class PlayerInventory : MonoBehaviour
{
    [Header("Veritabanı")]
    [SerializeField] public ItemDatabase database;
    
    [Header("Envanter Verisi")]
    public List<InventorySlot> items = new List<InventorySlot>();
    
    [Header("Para Birimi")]
    public int playerMoney = 1000;
    
    
    public event System.Action<int> OnMoneyChanged; 
    public event System.Action OnInventoryChanged;


    void Start()
    {
        OnMoneyChanged?.Invoke(playerMoney);
    }
    
    public void AddMoney(int amount)
    {
        playerMoney += amount;
        OnMoneyChanged?.Invoke(playerMoney);
    }

    public bool RemoveMoney(int amount)
    {
        if (playerMoney >= amount)
        {
            playerMoney -= amount;
            OnMoneyChanged?.Invoke(playerMoney);
            Debug.Log("Para harcandı. Yeni Bakiye: " + playerMoney);
            return true;
        }
        
        Debug.Log("Yetersiz bakiye! İşlem başarısız.");
        return false;
    }
    
    public void AddItem(string itemID, int amountToAdd)
    {
       
        ItemData itemToAdd = database.GetItemByID(itemID);
        if (itemToAdd == null) 
        {
            Debug.LogError(itemID + " ID'li eşya veritabanında bulunamadı!");
            return;
        }

        if (itemToAdd.isStackable)
        {
            foreach (InventorySlot slot in items)
            {
                if (slot.item.itemID == itemID)
                {
                    slot.AddAmount(amountToAdd);
                    OnInventoryChanged?.Invoke(); 
                    return; 
                }
            }
        }
        
        InventorySlot newSlot = new InventorySlot(itemToAdd, amountToAdd);
        items.Add(newSlot);
        OnInventoryChanged?.Invoke();
    }

    public void RemoveItem(ItemData itemToRemove, int amountToRemove)
    {
        InventorySlot slotToRemove = null;
        foreach (InventorySlot slot in items)
        {
            if (slot.item == itemToRemove)
            {
                slot.amount -= amountToRemove;
                if (slot.amount <= 0)
                {
                    slotToRemove = slot;
                }
                break; 
            }
        }
        if (slotToRemove != null)
        {
            items.Remove(slotToRemove);
        }
        OnInventoryChanged?.Invoke();
    }
}