using UnityEngine;
using System.Collections.Generic;

// Karakter Marketini yönetir.
public class CharacterShopManager : MonoBehaviour
{
    public static CharacterShopManager Instance { get; private set; }

    [System.Serializable]
    public class CharacterShopEntry
    {
        public GameObject characterPrefab;
        public int price;
    }

    [Header("Market Ayarları")]
    [Tooltip("Mağazaya GALEBİLECEK 4 karakter prefabı ve fiyatları")]
    public List<CharacterShopEntry> characterPool;

    [Header("Bağlantılar")]
    [Tooltip("Sizin 'CharacterPanel' prefab'ınız")]
    [SerializeField] private GameObject characterSlotPrefab;
    [Tooltip("Slotların içine oluşturulacağı panel (örn: Content)")]
    [SerializeField] private Transform slotsParent;

    private List<CharacterShopEntry> currentMarketList = new List<CharacterShopEntry>();
    private List<CharacterShopSlot_UI> createdSlots = new List<CharacterShopSlot_UI>();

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
    }
    
    void OnEnable()
    {
        GenerateRandomShopList();
        DisplayShopList();
    }
    
    void GenerateRandomShopList()
    {
        currentMarketList.Clear();
        if (characterPool == null || characterPool.Count == 0)
        {
            Debug.LogError("Karakter Havuzu (Character Pool) boş!");
            return;
        }

        // rastgele 2 karakter seç
        for (int i = 0; i < 2; i++)
        {
            int randomIndex = Random.Range(0, characterPool.Count);
            currentMarketList.Add(characterPool[randomIndex]);
        }
    }
    
    //seçilen 2 karakteri ekranda gösterir
    void DisplayShopList()
    {
        foreach (Transform child in slotsParent)
        {
            Destroy(child.gameObject);
        }
        createdSlots.Clear();

        foreach (var entry in currentMarketList)
        {
            GameObject newSlot = Instantiate(characterSlotPrefab, slotsParent);
            CharacterShopSlot_UI slotScript = newSlot.GetComponent<CharacterShopSlot_UI>();
            
            if (slotScript != null)
            {
                slotScript.Setup(entry.characterPrefab, entry.price);
                createdSlots.Add(slotScript);
            }
        }
        
        CheckSoldStatus();
    }

    
    //oyuncunun sahip olduğu karakterleri satın alındı olarak işaretler
    void CheckSoldStatus()
    {
        SaveLoad sl = GameManagerS.instance.sl;
        if (sl == null || sl.charaDatas == null) return;

        foreach (var slot in createdSlots)
        {
            CharClass slotCharData = slot.GetPrefabCharClass();
            if (slotCharData == null) continue;

            foreach (CharClass ownedChar in sl.charaDatas)
            {
                if (ownedChar.Name == slotCharData.Name)
                {
                    slot.SetSold();
                    break;
                }
            }
        }
    }
    
    public void BuyCharacter(CharacterShopSlot_UI slot, GameObject charPrefab, int price)
    {
        PlayerInventory inv = PartyManager.Instance.playerInventory;
        SaveLoad sl = GameManagerS.instance.sl;
        GameManagerS gm = GameManagerS.instance;
        PartyButtonManager buttonManager = FindObjectOfType<PartyButtonManager>();
        
        if (sl.charaDatas.Count >= 4)
        {
            Debug.Log("Parti dolu (Maks 4)! Yeni karakter alamazsınız.");
            return;
        }
        
        if (!inv.RemoveMoney(price))
        {
            Debug.Log("Yetersiz Bakiye!");
            return;
        }
        
        CharClass prefabData = charPrefab.GetComponentInChildren<Character_Stats>().CS;
        CharClass newCharData = new CharClass();
        JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(prefabData), newCharData);
        newCharData.InitializeBaseStats();
        
        sl.saveButton();
        
        int newCharIndex = sl.charaDatas.Count - 1;
        Transform spawnPos = gm.charposs[newCharIndex % gm.charposs.Length];
        
        GameObject newCharObject = Instantiate(charPrefab, spawnPos);
        
        newCharObject.GetComponentInChildren<Character_Stats>().CS = newCharData;
        newCharObject.name = newCharData.Name;
        gm.Chars.Add(newCharObject);
        PartyManager.Instance.playerPartyList.Add(newCharObject.GetComponentInChildren<Character_Stats>());

        // 7. UI Güncelle
        if (buttonManager != null)
        {
            buttonManager.GenerateButtons();
        }

        CheckSoldStatus();
    }
}