using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class PlaneWallSwitch : MonoBehaviour
{
    CameraSwitch sw;
    enum  Side2D {all, L, F, B, T, R}
    [SerializeField] Side2D side;
    BoxCollider MainBx;
    string objside;
    public bool deactivateCollider = false;
    void Start() 
    {
        sw = GameObject.FindObjectOfType<CameraSwitch>();
        MainBx = GetComponent<BoxCollider>();
        objside = Convert.ToString(side);
    }
    void Update()
    {
       if (sw.GetSide() == objside) ColliderOnOff();
    }
    void ColliderOnOff()
    {
        MainBx.isTrigger = !sw.GetSwitch();
        if(deactivateCollider) MainBx.enabled = sw.GetSwitch();
    }
    public string Getobjside()
    {
        return objside;
    }
}
