using System.Collections;
using System.Collections.Generic;
using UnityEditor;
//using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SearchService;
using UnityEngine.SceneManagement;
using System;

public class NextLevel : MonoBehaviour
{
    int level = 0;
    private void OnTriggerEnter(Collider other) 
    {
        if(other.tag=="Player")
        {
            Inventory.LastSave = Inventory.Save();
            level = SceneManager.GetActiveScene().buildIndex;
            if(level==10)
            {
                Invoke("End", 1.5f);
            }
            else SceneManager.LoadScene(level+1);
        }
    }
    void End()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible= true;
        Inventory.Clear();
        Inventory.LastSave = null;
        SceneManager.LoadScene(0);
    }
}
