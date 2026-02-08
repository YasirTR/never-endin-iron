using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class EnemySpawnerSC : MonoBehaviour
{
    public GameObject enemy1, enemy2, enemy3, enemy4, enemy5, enemy6, enemy7, enemy8;
    public Transform[] SpawnP;
    private float toplamGuc;
    private GameObject secilen;
    float enemypower;
    private int maxSpawn = 4;
    private int spawnlananE;
    private int rastgeleSecim;
    public GameManagerS gm;
    void Start()
    {
        gm = GameManagerS.instance;
    }

    private void Awake()
    {
        gm = GameManagerS.instance;
        SpawnEnemies();
    }


    public void SpawnEnemies()
    {
        spawnlananE = 0;
        for (int i = 0; i < gm.Chars.Count; i++)
        {


            if (gm.Chars[i].CompareTag("Char"))
            {
                toplamGuc += gm.Chars[i].GetComponent<Character_Stats>().CS.Level;
            }
        }
        float rastgele = Random.Range(0.7f, 1.5f);
        toplamGuc *= rastgele;

        float kalanGuc = toplamGuc;

        while (kalanGuc > 0 && spawnlananE < maxSpawn)
        {

            if (kalanGuc > 7.5f)
            {
                rastgeleSecim = Random.Range(5, 9);
            }
            else if (kalanGuc > 3.5f)
            {
                rastgeleSecim = Random.Range(3, 5);
            }
            else if (kalanGuc > 2f)
            {
                rastgeleSecim = Random.Range(2, 4);
            }
            else
            {
                rastgeleSecim = Random.Range(1, 3);
            }

            switch(rastgeleSecim)
            {
                case 0:

                    break;
                case 1:
                    secilen = enemy1;
                    enemypower = 1;
                    break;
                case 2:
                    secilen = enemy2;
                    enemypower = 2;
                    break;
                case 3:
                    secilen = enemy3;
                    enemypower = 3;
                    break;
                case 4:
                    secilen = enemy3;
                    enemypower = 4;
                    break;
                case 5:
                    secilen = enemy3;
                    enemypower = 5;
                    break;
                case 6:
                    secilen = enemy3;
                    enemypower = 6;
                    break;
                case 7:
                    secilen = enemy3;
                    enemypower = 7;
                    break;
                case 8:
                    secilen = enemy4;
                    enemypower = 8;
                    break;
                default:
                    secilen = enemy1;
                    enemypower = 8;
                    break;
            }                    
            if (enemypower > kalanGuc)
            {
                secilen = enemy1;
                enemypower = 1;
            }

            GameObject a = Instantiate(secilen, SpawnP[spawnlananE].position, Quaternion.Euler(0,90,0));
            gm.Chars.Add(a);
            gm.enemyCount++;
            kalanGuc -= enemypower;
            spawnlananE++;
        }
    }
}



/*
using UnityEngine;

public class EnemySpawnerSC : MonoBehaviour
{
    public int[] playerLevels;
    public GameObject enemy1, enemy2, enemy3, enemy4;
    public Transform SpawnP1, SpawnP2;
    private float toplamGuc = 0f;
    private GameObject secilen = null; 
    float enemypower = 0;
    void Start()
    {
        SpawnEnemies();
        
    }

    void SpawnEnemies()
    {
        
        
        
        for(int i = 0; i < playerLevels.Length; i++)
        { 
            float rastgele = Random.Range(0.7f, 1.5f);
            toplamGuc += playerLevels[i] * rastgele;
        }
        float kalanGuc = toplamGuc; 
        int index = 0;
        
        Vector3 startPos =SpawnP1.position;
        Vector3 endPos = SpawnP2.position;
        
        while (kalanGuc > 0)
        {
            
           

            if(kalanGuc >= 4)
            {
                secilen = enemy4; 
                enemypower = 4;
            }
            else if(kalanGuc >= 3)
            {
                secilen = enemy3; 
                enemypower = 3;
            }
            else if(kalanGuc >= 2)
            {
                secilen = enemy2; 
                enemypower = 2;
            }
            else
            {
                secilen = enemy1; 
                enemypower = 1;
            }
            
            Vector3 spawnPos = Vector3.Lerp(startPos, endPos, index * 0.2f);
            Instantiate(secilen, spawnPos, Quaternion.identity);

            kalanGuc -= enemypower;
            index++; //Spawnlanan düşmanın yanına koymak için mesafeyi arttırıyor
            
        }
    }
}
*/

/*
public class EnemySpawnerSC : MonoBehaviour
{
    public GameObject[] Enemies;
    public int minE, maxE;

    public float spawnRange = 10f;
    public float space = 2f;
    public GameObject Engel1, Engel2;
    void Start()
    {
       
        int enemyCount = Random.Range(minE, maxE + 1);

        
        for (int i = 0; i < enemyCount; i++)
        {
            int randomIndex = Random.Range(0, Enemies.Length);
            GameObject selectedEnemy = Enemies[randomIndex];

            
            Vector3 spawnPos = new Vector3(
                transform.position.x + Random.Range(-spawnRange, spawnRange),
                transform.position.y,
                transform.position.z + Random.Range(-spawnRange, spawnRange)
            );
            
            Instantiate(selectedEnemy, spawnPos, Quaternion.identity);
        }
        
    }
},
*/
