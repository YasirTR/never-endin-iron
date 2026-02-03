using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Linq;


public class PartyButtonManager : MonoBehaviour
{
    [Header("UI Bağlantıları")]
    [SerializeField]
    [Tooltip("İçine butonların oluşturulacağı 'Vertical Layout Group'lu panel")]
    private Transform buttonContainer;

    [SerializeField]
    [Tooltip("Çoğaltılacak olan karakter seçim butonu prefab'ı")]
    private GameObject characterButtonPrefab;
    
    private PartyManager partyManager;

    void Start()
    {
        partyManager = PartyManager.Instance;
        if (partyManager == null)
        {
            Debug.LogError("PartyButtonManager çalışamadı: Sahnede PartyManager yok.", this);
            return;
        }
        
        if (characterButtonPrefab == null || buttonContainer == null)
        {
            Debug.LogError("PartyButtonManager: 'Button Container' veya 'Character Button Prefab' atanmamış!", this);
            return;
        }
        
        GameObject[] charGameObjects = GameObject.FindGameObjectsWithTag("Char");
        
        List<Character_Stats> foundCharacters = charGameObjects
                                                .Select(go => go.GetComponent<Character_Stats>()) 
                                                .Where(cs => cs != null) // Script'i olmayanları ele
                                                .ToList();
        
        if (foundCharacters.Count == 0)
        {
            Debug.LogWarning("PartyButtonManager: Sahnede 'Char' etiketli karakter bulunamadı. Karakterler henüz oluşmamış olabilir.", this);
        }
        
        partyManager.SetPartyList(foundCharacters);
        
        GenerateButtons();
    }
    
    public void GenerateButtons()
    {
        foreach (Transform child in buttonContainer)
        {
            Destroy(child.gameObject);
        }
        
        var partyList = partyManager.playerPartyList;
        
        foreach (Character_Stats character in partyList)
        {
            GameObject newButton = Instantiate(characterButtonPrefab, buttonContainer);

            
            TextMeshProUGUI buttonText = newButton.GetComponentInChildren<TextMeshProUGUI>();
            Button buttonComponent = newButton.GetComponent<Button>();

            if (buttonText != null)
            {
                buttonText.text = character.gameObject.name.Replace("(Clone)", "");
            }
            
            if (buttonComponent != null)
            {
                buttonComponent.onClick.AddListener(() => 
                {
                    partyManager.SelectCharacter(character);
                });
            }
        }
    }
}
