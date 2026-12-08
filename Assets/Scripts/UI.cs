using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public class UI : MonoBehaviour
{
    [SerializeField] TMP_InputField saveInputField;
    private string[] savenames = new string[4];
    
    TextMeshProUGUI text;
    SaveSlot saveSlot = SaveSlot.Null;
    GameObject pause;
    public bool paused=false;
    void Start()
    {
        Inventory.Start();
        Pause.Start();
        pause = GameObject.Find("Pause");
        pause.SetActive(false);
        SaveLoad.GeneralLoad();
        if(Inventory.LastSave != null)Inventory.Load(Inventory.LastSave);
        Inventory.LastSave = null;
    }

    void Update()
    {
        if (Input.GetKeyDown(Binds.Inventory) && !Pause.OnPause() && !Inventory.IsOpen())
        {
            Inventory.Open();
        }
        else if (Input.GetKeyDown(Binds.Inventory) && Inventory.IsOpen())
        {
            Inventory.Close();
        }
        else if(Input.GetKeyDown(Binds.Pause) && !Pause.OnPause())
        {
            Pause.PauseGame();
        }
        else if(Input.GetKeyDown(Binds.QuickSave) && !Pause.OnPause())
        {
            SaveLoad.Save(SaveSlot.QuickSave);
        }
        else if(Input.GetKeyDown(Binds.QuickLoad) && !Pause.OnPause())
        {
            SaveLoad.Load(SaveSlot.QuickSave);
        }
    }
    
    public string[] GetNames()
    {
        return (string[])savenames.Clone();
    }
    //Buttons
    public void Resume()
    {
        Pause.Resume();
    }
    public void Menu()
    {
        Pause.Resume();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible= true;
        Inventory.Clear();
        SceneManager.LoadScene(0);
    }
    public void SaveInSlot()
    {
        if (saveSlot == SaveSlot.Null)
            return;

        SaveLoad.Save(saveSlot);

        int index = saveSlot switch
        {
            SaveSlot.One => 0,
            SaveSlot.Two => 1,
            SaveSlot.Three => 2,
            SaveSlot.Four => 3,
            _ => -1
        };

        if (index == -1)
            return;

        string enteredName = saveInputField.text.Trim();
        string defaultName = SaveLoad.GetDefaultSaveName(index);
        
        if (enteredName == defaultName)
            savenames[index] = "";
        else
            savenames[index] = enteredName;

        text.text = string.IsNullOrEmpty(savenames[index])
            ? defaultName
            : savenames[index];

        SaveLoad.GeneralSave();
    }
    public void ChangeSlot(SaveSlot slot, TextMeshProUGUI text)
    {
        saveSlot = slot;
        saveInputField.text = text.text;
        this.text = text;
    }
    public void ClearSlot()
    {
        saveSlot = SaveSlot.Null;
    }
    public void LoadSlot()
    {
        if(saveSlot!=SaveSlot.Null)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible= false;
            SaveLoad.Load(saveSlot);
        }
    }
    public void GeneralLoad()
    {
        SaveLoad.GeneralLoad();
    }
    public void SetNames(string[] names)
    {
        savenames = new string[4];

        if (names == null)
            return;

        for (int i = 0; i < names.Length && i < savenames.Length; i++)
        {
            savenames[i] = names[i];
        }
    }
}
