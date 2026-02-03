using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TextCore.Text;

public class SaveLoad :MonoBehaviour
{
    public GameManagerS gm;
    public int saveslot;
    public List<CharClass> charaDatas= new List<CharClass>();

    [Serializable]
    public class StringListWrapper
    {
        public List<string> itemsName;
        
    }

    public void saveButton()
    {
        SaveCharacters();
        saveInventory();
    }
    public void loadButton()
    {
        LoadCharacters();
        LoadInventory();
    }

    public void goFight()
    {
        SceneManager.LoadScene(PlayerPrefs.GetInt("lastlevel" + saveslot));
        saveButton();
    }
    private void Start()
    {
        saveslot = PlayerPrefs.GetInt("saveslot");
        gm = GameManagerS.instance;
    }
    public void saveInventory()
    {

       StringListWrapper myList = new StringListWrapper();
        myList.itemsName = new List<string>();

        for (int i = 0; i<gm.playerInventory.items.Count ; i++)
        {
            myList.itemsName.Add(gm.playerInventory.items[i].item.itemID);

        }

        string json = JsonUtility.ToJson(myList);
        //Debug.Log("item save:" +json);
        PlayerPrefs.SetString("save_Inv" + saveslot, json);
       // PlayerPrefs.Save();

    }

    public void LoadInventory()
    {
        //string key = PlayerPrefs.GetString("save_Inv" + saveslot);
        string json = PlayerPrefs.GetString("save_Inv" + saveslot);
        StringListWrapper myList = JsonUtility.FromJson<StringListWrapper>(json);
        //Debug.Log("yüklendi"+json);

        if (myList!=null)
        {
            for (int i = 0; i < myList.itemsName.Count; i++)
            {
                gm.playerInventory.AddItem(myList.itemsName[i], 1);
            }

        }
        else
        {
            Debug.Log("null");
        }

    }
    
    public void SaveCharacters()
    {
        SaveData data = new SaveData();

        charaDatas.Clear();
        foreach (GameObject charObj in gm.Chars)
        {
            // 3. NULL KONTROLÜ (Boş objeleri atla)
            if (charObj != null && charObj.CompareTag("Char"))
            {

                Character_Stats stats = charObj.GetComponent<Character_Stats>();               
                if (stats != null && stats.CS != null)
                {
                    charaDatas.Add(stats.CS);
                }
            }
        }
         
        data.characters = charaDatas;
        string json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString("save_" + saveslot, json);
        PlayerPrefs.SetInt("isSlotActive" + saveslot, 1);
        PlayerPrefs.SetInt("lastlevel"+saveslot, SceneManager.GetActiveScene().buildIndex);
        PlayerPrefs.SetInt("lvlboss", gm.bosslevel);
        PlayerPrefs.SetInt("money", gm.playerInventory.playerMoney);
    }


    //  Yükleme fonksiyonu
    public void LoadCharacters()
    {
        
        if (PlayerPrefs.GetInt("first")==0)
        {
            gm.bosslevel = 8;
            PlayerPrefs.SetInt("lvlboss", 8);
            PlayerPrefs.SetInt("first", 1);
            List<CharClass> charClasses = new List<CharClass>();            
            charClasses.Add(Resources.Load<GameObject>(PlayerPrefs.GetString("firstchar")).
                GetComponent<Character_Stats>().CS);
            gm.createChar(charClasses);
            saveButton();
        }
        else
        {           
            string json = PlayerPrefs.GetString("save_" + saveslot);
            if (string.IsNullOrEmpty(json))
            {
                return;
            }
            SaveData data = JsonUtility.FromJson<SaveData>(json);
            charaDatas = data.characters;          
            gm.createChar(charaDatas);
            gm.bosslevel = PlayerPrefs.GetInt("lvlboss");
            gm.playerInventory.playerMoney = PlayerPrefs.GetInt("money");
        }
   
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
