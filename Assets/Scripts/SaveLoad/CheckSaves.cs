using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class CheckSaves : MonoBehaviour
{
    [SerializeField]List<UnityEngine.UI.Button> buttons = new List<UnityEngine.UI.Button>();
    [SerializeField]List<UnityEngine.UI.Button> savebuttons = new List<UnityEngine.UI.Button>();
    public void Check()
    {
            for (int i = 0; i < buttons.Count; i++)
            {   
                if (buttons[i].gameObject.GetComponent<LoadInMenu>())
                {
                    SaveSlot slot = buttons[i].gameObject.GetComponent<LoadInMenu>().GetSlot();
                    if(slot == SaveSlot.QuickSave && !File.Exists(Application.streamingAssetsPath + "/Saves" + "/quicksave.json")) buttons[i].interactable = false;
                    else if (slot == SaveSlot.AutoSave && !File.Exists(Application.streamingAssetsPath + "/Saves/autosave.json")) buttons[i].interactable = false;
                    else if(slot != SaveSlot.QuickSave && slot != SaveSlot.AutoSave &&!File.Exists(Application.streamingAssetsPath + "/Saves/save" + (i+1) + ".json")) buttons[i].interactable = false;
                }
                else if(!File.Exists(Application.streamingAssetsPath + "/Saves/save" + (i+1) + ".json")) buttons[i].interactable = false;
            }
    }
    public void OnAll()
    {
        foreach(var b in buttons)
        {
            b.interactable = true;
        }
    }
    public List<UnityEngine.UI.Button> GetButtons()
    {
        List<UnityEngine.UI.Button> res = new List<UnityEngine.UI.Button>();
        for(int i = 0; i<4;i++)
        {
            res.Add(buttons[i]);
            res.Add(savebuttons[i]);
        }
        return res;
    }
}
