using System;
using UnityEngine;

public class ButtonSoundDontDestroy: MonoBehaviour
{
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }
}
