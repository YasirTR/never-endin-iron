using UnityEngine;
using UnityEngine.UI;
using TMPro;

//karakter Marketindeki bir karakter slotunu yönetir.
public class CharacterShopSlot_UI : MonoBehaviour
{
    [Header("UI Bağlantıları")]
    [SerializeField] private TextMeshProUGUI characterNameText;
    [SerializeField] private TextMeshProUGUI priceText;
    [SerializeField] private TextMeshProUGUI levelText; // İsteğe bağlı
    [SerializeField] private Image characterIcon; // İsteğe bağlı
    [SerializeField] private Button buyButton;

    private GameObject characterPrefab;
    private int purchasePrice;
    private bool isSold = false;

   
    public void Setup(GameObject prefab, int price)
    {
        characterPrefab = prefab;
        purchasePrice = price;

        // DÜZELTME: GetComponent -> GetComponentInChildren
        Character_Stats stats = prefab.GetComponentInChildren<Character_Stats>();

        if (stats != null && stats.CS != null)
        {
            CharClass charData = stats.CS;
            characterNameText.text = charData.Name;
            if (levelText != null) 
                levelText.text = "Lv. " + charData.Level.ToString();
        }
        else
        {
            characterNameText.text = "Hatalı Veri";
            Debug.LogError("Bu prefab'da Character_Stats veya CharClass bulunamadı: " + prefab.name);
        }

        priceText.text = price.ToString() + " G";

        buyButton.onClick.RemoveAllListeners();
        buyButton.onClick.AddListener(OnBuyButtonClicked);
    }

   
    private void OnBuyButtonClicked()
    {
        if (isSold) return;
        // Hata kaydına göre bu satır 59. satır.
        CharacterShopManager.Instance.BuyCharacter(this, characterPrefab, purchasePrice);
    }

   
    public void SetSold()
    {
        isSold = true;
        priceText.text = "Alındı";
        buyButton.interactable = false;
    }

    
    public CharClass GetPrefabCharClass()
    {
        Character_Stats stats = characterPrefab.GetComponentInChildren<Character_Stats>();
        if (stats != null)
        {
            return stats.CS;
        }
        return null;
    }
}