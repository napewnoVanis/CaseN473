using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class LoadInMenu : MonoBehaviour
{
    [SerializeField] SaveSlot slot;
    public void Load()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible= false;
        if(Pause.OnPause())Pause.Resume();
        SaveLoad.Load(slot);
    }
    public SaveSlot GetSlot()
    {
        return slot;
    }
}
