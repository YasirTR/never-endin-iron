using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NextVagon : MonoBehaviour
{
    public List<GameObject> enemys;
    public List<GameObject> selectedEnemy;
    public GameManagerS gm;
    public Image panel;
    public float wTime,alpha;

    void Start()
    {
      
        if (gm == null)
        {
            gm = GameManagerS.instance;
            Debug.Log("null");
        }
        gm.sl.loadButton();

        panel.color = Color.black;
        alpha = 255;
        next(false);
    }

    IEnumerator wait(bool isActive)
    {

        while (panel.color.a <= .98)
        {
            alpha += Time.deltaTime * 300;
            panel.color = new Color32(0, 0, 0, (byte)alpha);
            yield return null;
        }
        panel.color = Color.black;
        gm.bosslevel--;
        gm.sl.saveButton();
        gm.Set_Queue();
        gm.NextChar();
        if (!gm.isBoss)
        {
            gm.CreateEnemny();
        }
        gm.order.SetUI();
        yield return new WaitForSeconds(wTime);


        while (panel.color.a >= 0f)
        {
            alpha -= Time.deltaTime * 125;
            if (alpha < 0)
            {
                panel.color = new Color32(0, 0, 0, 0);
                break;
            }
            else
            {
                panel.color = new Color32(0, 0, 0, (byte)alpha);

            }

            yield return null;
        }
        panel.color = new Color32(0, 0, 0, 0);
      
    }
    public void next(bool isActive)
    {
        StartCoroutine(wait(isActive));
        
    }

    
    // Update is called once per frame
    void Update()
    {
        
    }
}
