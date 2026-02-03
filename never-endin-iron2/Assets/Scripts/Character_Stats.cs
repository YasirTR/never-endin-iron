using System;
using UnityEngine;

public class Character_Stats : MonoBehaviour
{
    public CharClass CS;

    private void Start()
    {
        CS.InitializeBaseStats();
        CS.RecalculateStats();
    }
    
    public void PlayDamageSound(bool isEnemy) 
    {
        GameManagerS gm = GameManagerS.instance;
        AudioClip clipToPlay = null;

       
        if (gm == null || gm.audioSource == null) 
        {
            return;
        }
    
        
        switch (CS.Type)
        {
            case 1: 
                clipToPlay = gm.commonWarriorDamageSound;
                break;
            
            case 4: 
                clipToPlay = gm.commonAssassinDamageSound;
                break;
            
            case 2:
               
                clipToPlay = isEnemy ? gm.enemyMageDamageSound : gm.teamMageDamageSound;
                break;
            
            case 3:
                
                clipToPlay = isEnemy ? gm.enemyArcherDamageSound : gm.teamArcherDamageSound;
                break;
        
            default: 
                return;
        }

        if (clipToPlay != null)
        {
            gm.audioSource.PlayOneShot(clipToPlay);
        }
    }
}
