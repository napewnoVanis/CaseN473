using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class Guide : MonoBehaviour
{
    [SerializeField] VideoPlayer player;
    [SerializeField] Slider slider;
    [SerializeField] UnityEngine.UI.Button buttonPause;
    public void SetVideo(VideoClip video)
    {
        player.clip = video;
        slider.interactable = true;
        buttonPause.interactable = true;
        slider.maxValue = (float)video.length;
        slider.value = 0;
    }
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.LeftArrow)) player.time-=5;
        else if(Input.GetKeyDown(KeyCode.RightArrow)) player.time+=5;
        if (player.isPlaying)
        {
            slider.value = (float)player.time;
            slider.interactable = false;
        }
        else slider.interactable = true;
    }
    public void Change()
    {
        if (!player.isPlaying) player.time = slider.value;
    }
    public void PlayPause()
    {
        if(player.clip)
        {
            if(player.isPlaying)player.Pause();
            else player.Play();
        }
    }
    public void Exit()
    {
        player.Stop();
    }
    public void Interactable(UnityEngine.UI.Button btn)
    {
        UnityEngine.UI.Button[] buttons = GetComponentsInChildren<UnityEngine.UI.Button>();
        foreach(var b in buttons)
        {
            b.interactable=true;
        }
        btn.interactable=false;
    }
}
