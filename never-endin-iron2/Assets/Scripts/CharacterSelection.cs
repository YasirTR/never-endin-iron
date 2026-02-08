using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CharacterSelection : MonoBehaviour
{
    public TextMeshProUGUI agility, health, type, damage, arrows, stamina, mana;
    public GameObject arrowObj, staminaObj, manaObj, startButton;
    private GameManagerS gManager;
    private GameObject selectedChar;

    [Serializable]
    public class StringListWrapper
    {
        public List<string> itemsName;

    }
    private void Start()
    {
        gManager = GameManagerS.instance;
        startButton.SetActive(false);
    }

    void Update()
    {
        //tıklanan karakterdeki Character_Stats scriptinden istatistiklerini alır ve panele yazdırır
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                if (hit.collider.CompareTag("Char"))
                {
                    selectedChar = hit.collider.gameObject;
                    CharClass chrStats = selectedChar.GetComponent<Character_Stats>().CS;
                    agility.text = chrStats.Agility.ToString("F0");
                    health.text = chrStats.Health.ToString("F0");
                    damage.text = chrStats.Damage.ToString("F0");
                    if (chrStats.Type == 1)
                    {
                        arrowObj.SetActive(false);
                        staminaObj.SetActive(true);
                        manaObj.SetActive(false);
                        stamina.text = chrStats.Stamina.ToString("F0");
                        type.text = "Savaşçı";
                    }
                    else if (chrStats.Type == 2)
                    {
                        arrowObj.SetActive(false);
                        staminaObj.SetActive(false);
                        manaObj.SetActive(true);
                        mana.text = chrStats.Mana.ToString("F0");
                        type.text = "Büyücü";
                    }
                    else if (chrStats.Type == 3)
                    {
                        arrowObj.SetActive(true);
                        staminaObj.SetActive(false);
                        manaObj.SetActive(false);
                        arrows.text = chrStats.Arrows.ToString("F0");
                        type.text = "Okçu";
                    }
                    else if (chrStats.Type == 4)
                    {
                        arrowObj.SetActive(false);
                        staminaObj.SetActive(false);
                        manaObj.SetActive(false);
                        type.text = "Suikastçi";
                    }
                    startButton.SetActive(true);
                    selectedChar = hit.collider.gameObject;
                }
            }
        }
    }
    
    public void StartButton()
    {
        PlayerPrefs.SetInt("first", 0);
        Debug.Log("charselected:" + selectedChar.gameObject.name);
        PlayerPrefs.SetString("firstchar", selectedChar.gameObject.name);
        SceneManager.LoadScene(1);
        //gManager.Chars.Add(selectedChar);
        //SceneManager.LoadScene("Yasirsahne");
    }
}
