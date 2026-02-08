using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class NextVagon : MonoBehaviour
{
    public List<GameObject> enemys;
    public List<GameObject> selectedEnemy;
    public GameManagerS gm;
    void Start()
    {
      
        if (gm == null)
        {
            gm = GameManagerS.instance;
            Debug.Log("null");
        }
        gm.sl.loadButton();
        next(0);
    }

 
    public void next(int power)
    {
        gm.bosslevel--;
        gm.sl.saveButton();
        gm.Set_Queue();
        gm.NextChar();        
        if (!gm.isBoss)
        {            
            gm.CreateEnemny();
        }
        gm.order.SetUI();
    }

    
    // Update is called once per frame
    void Update()
    {
        
    }
}
