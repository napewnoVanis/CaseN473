using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.Localization.Settings;

public class InstructionUI : MonoBehaviour
{
    VideoPlayer videoplayer;
    TextMeshProUGUI textui, title;
    Instruction obj;
    UnityEngine.UI.Button button;
    void Start() 
    {
        title = GetComponentInChildren<TextMeshProUGUI>();
        videoplayer = GetComponentInChildren<VideoPlayer>();
        textui = videoplayer.gameObject.GetComponentInChildren<TextMeshProUGUI>();
        button = GetComponentInChildren<UnityEngine.UI.Button>();
        Instruction[] ins = GameObject.FindObjectsByType<Instruction>(FindObjectsSortMode.None);
        foreach(var i in ins)
        {
            i.SetInstruction(this);
        }
        gameObject.SetActive(false);
    }
    public void Activate(VideoClip video, string text, string title, Instruction obj)
    {
        gameObject.SetActive(true);
        Pause.PauseGame(false);
        this.obj = obj;
        videoplayer.clip = video;
        videoplayer.Play();
        textui.text = text;
        this.title.text =
            LocalizationSettings.StringDatabase.GetLocalizedString("UI", "instruction")
            + ": " + title;
    }
    public void Deactivate()
    {
        videoplayer.Stop();
        videoplayer.clip = null;
        textui.text = "";
        this.title.text = "";
        obj.Activate();
        obj=null;
        Pause.Resume(false);
        gameObject.SetActive(false);
    }

}
