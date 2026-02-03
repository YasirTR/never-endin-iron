using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ItemDatabase", menuName = "Inventory/Item Database")]
public class ItemDatabase : ScriptableObject
{
    public List<ItemData> allItems;
    private Dictionary<string, ItemData> itemDictionary;
    
    [ContextMenu("Initialize Dictionary")]
    public void InitializeDatabase()
    {
        itemDictionary = new Dictionary<string, ItemData>();
        foreach (ItemData item in allItems)
        {
            if (!itemDictionary.ContainsKey(item.itemID))
            {
                itemDictionary.Add(item.itemID, item);
            }
            else
            {
                Debug.LogWarning($"ItemDatabase ID: {item.itemID}");
            }
        }
        Debug.Log("Item Database başlatıldı.");
    }
    
    public ItemData GetItemByID(string id)
    {
        if (itemDictionary == null)
        {
            InitializeDatabase();
        }

        if (itemDictionary.TryGetValue(id, out ItemData item))
        {
            return item;
        }

        Debug.LogError($"'{id}' ID'li eşya veritabanında bulunamadı!");
        return null;
    }
}
