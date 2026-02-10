using System;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;
using UnityEngine.SceneManagement;

public class GameManagerS : MonoBehaviour
{
    //public GameObject EnemyImage = new GameObject();

    public static GameManagerS instance { get; private set; }

    public List<GameObject> Chars,usChars;
    public SaveLoad sl;
    public Transform[] charposs, enemyPoss;
    public Material SelectedMat, NoneSelectedMat, NoneSelectedMatEnemy;
    public List<float> floatValues;
    public int enemyCount;
    public int[] stats;
    public NextVagon nv;
    public SaveData sd;
    int a;
    public GameObject skillButtons,deadPanel;
    public PlayerInventory playerInventory;
    public InventoryUIManager InventoryUIManager,inventoryUi2;
    public EnemySpawnerSC spawner;
    public List<string> DeadItemList;
    public int DeadItemCount,nextMarketVagon,bosslevel;
    public ItemDatabase Database;
    
    public AudioClip enemyMageDamageSound;
    public bool ismarket;
    public AudioClip enemyArcherDamageSound;
    public AudioClip teamMageDamageSound;
    public AudioClip teamArcherDamageSound;
    public AudioClip commonWarriorDamageSound;
    public bool isBoss;
    public int bossnumber;
    public int[] lvlSectionNumber;
    public ChracterOrderSC order;
    private void Awake()
    {
        nextMarketVagon = PlayerPrefs.GetInt("marketvagon");
        if (ismarket || nextMarketVagon<=0)
        {
            nextMarketVagon = Random.Range(3, 6);
            
        }
        else
        {
            nextMarketVagon--;
        }
        PlayerPrefs.SetInt("marketvagon", nextMarketVagon);
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
      
        PlayerPrefs.SetString("save_Inv1" + 0, "");
        //kayıtlı itemleri yükler
        if (bosslevel!=100)
        {
            playerInventory.playerMoney = PlayerPrefs.GetInt("money");
        }
        
        string json = PlayerPrefs.GetString("save_dead" + sl.saveslot);
        StringListWrapper myList = JsonUtility.FromJson<StringListWrapper>(json);
        //Debug.Log(myList.itemsName);
        if (myList != null)
        {
            for (int i = 0; i < myList.itemsName.Count; i++)
            {
                playerInventory.AddItem(myList.itemsName[i], 1);
            }

        }
        else
        {
            Debug.Log("null");
        }
        if (isBoss)
        {
            bosslevel = 8;
        }
        
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }

    }
    public AudioClip commonAssassinDamageSound;
    
    public AudioSource audioSource;

    public void addRandomItem()
    {
        string id = "";
        id = playerInventory.database.allItems[Random.Range(0, playerInventory.database.allItems.Count)].itemID;
        playerInventory.AddItem(id, 1);
        Debug.Log(id);
        InventoryUIManager.UpdateUI();
        inventoryUi2.UpdateUI();

    }

    void Start()
    {
        order=GameObject.Find("Canvas (1)").GetComponent<ChracterOrderSC>();
        //Set_Queue();
        //NextChar();
    }
    //Tur ba�lang��lar�nda s�ralar� belirleme 
    public void Set_Queue()
    {
        
        floatValues.Clear();
        for (int i = 0; i < Chars.Count; i++)
        {
            if (Chars[i] == null)
            {
                Chars.RemoveAt(i);
               Debug.Log(i);
            }
        }
        for (int i = 0; i < Chars.Count; i++)
        {
            floatValues.Add((Chars[i].GetComponent<Character_Stats>().CS.Agility) * Random.Range(0.7f, 2f));
        }

        var pairedList = floatValues
            .Select((value, index) => new { Value = value, Obj = Chars[index] })
            .OrderByDescending(pair => pair.Value) // B�y�kten k����e s�ralama
            .ToList();

        // S�ralanm�� GameObject listesini olu�tur
        Chars = pairedList.Select(pair => pair.Obj).ToList();
       
        order.SetUI();
    }
    
    public void addxp(int xp)
    {
        for (int i = 0; i < usChars.Count; i++)
        {
            usChars[i].GetComponent<Character_Stats>().CS.GainXp(xp);
        }

    }
    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            NextChar();
        }
        if (!ismarket)
        {
            if (enemyCount <= 0)
            {
                sl.saveButton();
                a++;
                if (isBoss)
                {
                   
                    PlayerPrefs.SetInt("lastlevel" + sl.saveslot, lvlSectionNumber[bossnumber]);
                    SceneManager.LoadScene(lvlSectionNumber[bossnumber]);
                }
                else if (nextMarketVagon <= 1)
                {

                    SceneManager.LoadScene("MarketVagon");
                }
                else if (bosslevel <= 0)
                {
                    SceneManager.LoadScene("Level1Boss");
                    bosslevel = 8;
                    PlayerPrefs.SetInt("lvlboss", bosslevel);
                }
                else if (!ismarket)
                {
                    nv.next(true);
                }
            }
        }
        
    }

    // sıra tabanlıdaki sonraki karakter seçme
    public void NextChar()
    {
        if (Chars.Count<=0)
        {
            Set_Queue();
        }
        if (Chars[0].CompareTag("Char"))
        {
            Chars[0].GetComponent<Char_Controlller>().isactive = false;
        }
        Chars.Add(Chars[0]);
        Chars.RemoveAt(0);
     
       
        if (Chars[0].CompareTag("Enemy"))
        {
            Debug.Log(Chars[0].name);
            Chars[0].GetComponent<Enemy_Controller>().attack();
        }
        else
        {
            Chars[0].GetComponent<Char_Controlller>().isactive = true;
        }
        skillButtons.SetActive(false);

        
        for (int i = 0; i < Chars.Count; i++)
        {
            if (Chars[i].CompareTag("Enemy"))
            {
                Chars[i].GetComponent<Enemy_Controller>().EfectByTurn();
            }
            if (Chars[i].CompareTag("Char"))
            {
                Chars[i].GetComponent<Char_Controlller>().EfectByTurn();
            }
        }
        usChars.Clear();
        for (int i = 0; i < Chars.Count; i++)
        {
            if (Chars[i].CompareTag("Char"))
            {
                usChars.Add(Chars[i]);
            }
        }
        if (usChars.Count<=0)
        {
            Dead();
        }
        order.SetUI();
    }

    public void Dead()
    {
        deadPanel.SetActive(true);

    }

    public void createChar(List<CharClass> cs)
    {
        //yeni karakter olu�turma ve yerle�tirme
        for (int i = 0; i < cs.Count; i++)
        {

            if (charposs.Length>i)
            {
                GameObject chara = Instantiate(Resources.Load<GameObject>(cs[i].Type.ToString()), charposs[i]);
                chara.GetComponent<Character_Stats>().CS = cs[i];
                Chars.Add(chara);
            }
          
        }

    }
    public void CreateEnemny()
    {
        spawner.SpawnEnemies();
      
    }
    public void AfterDeadList(ItemData data)
    {
        Debug.Log(DeadItemList.Count);
        if (DeadItemCount > DeadItemList.Count )
        {
            Debug.Log("1");
            DeadItemList.Add(data.itemID);
        }
        else
        {
            Debug.Log("2");
            DeadItemList.RemoveAt(0);
            DeadItemList.Add(data.itemID);
        }

    }
    [Serializable]
    public class StringListWrapper
    {
        public List<string> itemsName;

    }
    public void RestartGame()
    {
        
         Chars.Clear();
        PlayerPrefs.SetInt("money", playerInventory.playerMoney / 10);
        StringListWrapper myList = new StringListWrapper();
        myList.itemsName = DeadItemList;
        string json = JsonUtility.ToJson(myList);
        Debug.Log("item save:" + json);
        PlayerPrefs.SetString("save_dead" + sl.saveslot, json);
        SceneManager.LoadScene(1);


    }
}
