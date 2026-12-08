using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using TMPro;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public class CameraSwitch : MonoBehaviour
{
    public KeyCode SwitchKey = KeyCode.LeftControl;
    private Camera Cam2D;
    private Camera MainCamera;
    private bool Is2D = false, blocked = false;
    TextMeshProUGUI text;
    GameObject aim;
    string side = " ";
    [SerializeField]MeshRenderer gun;
    [SerializeField]MeshRenderer guncube;
    [SerializeField]AudioSource audios;
    void Start()
    {
        aim  = GameObject.Find("Aim");
        MainCamera = GetComponent<Camera>();
        text = GameObject.Find("BlockIndicator").GetComponent<TextMeshProUGUI>();
    }
    void Update()
    {
        CSwitch();
        if (side != " ")
        {
            if(blocked)
            { 
                text.text = LocalizationSettings.StringDatabase.GetLocalizedString("UI", "indicator.cant");
                text.color = new Color(255, 0, 0);
            }
            else 
            {
                text.text = LocalizationSettings.StringDatabase.GetLocalizedString("UI", "indicator.can");
                text.color = new Color(0, 0, 255);
            }
        }
        else text.text = "";
        if (Is2D)
        {
            aim.SetActive(false);
            gun.enabled=false;
            guncube.enabled=false;
        }
        else 
        {
            aim.SetActive(true);
            gun.enabled=true;
            guncube.enabled=true;
        }
    }
    void CSwitch()
    {
        if (!Pause.OnPause() && Input.GetKeyDown(Binds.Switch) & Cam2D != null & side != " " & !blocked)
        {
            SwitchDim();       
        }
    }
    public void SwitchDim()
    {
        audios.Play();
        Is2D = !Is2D;
        MainCamera.enabled = !MainCamera.enabled;
        MainCamera.gameObject.GetComponentInChildren<Camera2D>().GetCamera().enabled = MainCamera.enabled;
        Cam2D.enabled = !Cam2D.enabled;
        Cam2D.gameObject.GetComponentInChildren<Camera2D>().GetCamera().enabled = Cam2D.enabled;
    }
    public void ChangeCam2D(Camera cam)
    {
        Cam2D = cam;
    }
    public bool GetSwitch()
    {
      return Is2D;
    }
    public void SwitchSide(string str)
    {
        side = str;
    }
    public string GetSide()
    {
        return side;
    }
    public void Block()
    {
        blocked = true;
    }
    public void Unblock()
    {
        blocked = false;
    }
}
