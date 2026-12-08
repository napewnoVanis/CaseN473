using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoSave : MonoBehaviour
{
    private void OnTriggerEnter(Collider other) {
        if(other.tag=="Player")
        {
            Save();
        }
    }
    public void Save()
    {
        SaveLoad.Save(SaveSlot.AutoSave);
    }
}
