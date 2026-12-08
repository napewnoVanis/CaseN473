using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ChangeSaveSlot : MonoBehaviour
{
    [SerializeField] SaveSlot saveSlot;
    TextMeshProUGUI text;
    UI ui;
    void Start()
    {
        ui = GameObject.FindObjectOfType<UI>();
        text = GetComponentInChildren<TextMeshProUGUI>();
    }
    public void Change()
    {
        ui.ChangeSlot(saveSlot, text);
    }
}
