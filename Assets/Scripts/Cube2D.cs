using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;
public enum  Side2D {L, F, B, T, R}
public class Cube2D : MonoBehaviour
{
    CameraSwitch sw;
    [SerializeField] Side2D side;
    [SerializeField] BoxCollider addobject;
    BoxCollider MainBx;
    string objside;
    [SerializeField]bool push;
    GameObject player;
    bool isIn = false;
    [SerializeField] bool rotatable = false;
    bool rotated = false;
    [SerializeField] Side2D rotateside;

    void Start() 
    {
        rotated = !rotated;
        MainBx = GetComponent<BoxCollider>();
        objside=Convert.ToString(side);
        player= GameObject.FindGameObjectWithTag("Player");
        sw = GameObject.FindObjectOfType<CameraSwitch>();
    }

    void Update()
    {
        if (sw.GetSide() == objside && MainBx.isTrigger != sw.GetSwitch()) ColliderOnOff();
        if (rotatable) Rotatable();

    }
    void Rotatable()
    {
        if(rotated) objside=Convert.ToString(rotateside);
        else objside=Convert.ToString(side);
    }
    void ColliderOnOff()
    {
        Vector3 pos =  player.transform.position;
        if (MainBx.isTrigger && !sw.GetSwitch() && push && isIn)
        {
            switch (objside)
            {
                case "R":
                    pos.x = transform.position.x + (transform.localScale.x/2f + 1f);
                break;
                case "L":
                    pos.x = transform.position.x - (transform.localScale.x/2f + 1f);
                break;
                case "T":
                    pos.y = transform.position.y + (transform.localScale.x/2f + 1.1f);
                break;
                case "F":
                    pos.z = transform.position.z + (transform.localScale.x/2f + 1f);
                break;
                case "B":
                    pos.z = transform.position.z - (transform.localScale.x/2f + 1f);
                break;
            }
            player.transform.position = pos;
            Invoke("SwitchIsTrigger", 1f);
        }
        else SwitchIsTrigger();
    }
    public string Getobjside()
    {
        return objside;
    }
    public void Rotate()
    {
        rotated = !rotated;
    }
    public bool isPush()
    {
        return push;
    }
    void SwitchIsTrigger()
    {
        MainBx.isTrigger = sw.GetSwitch();
        if(addobject != null) addobject.isTrigger = sw.GetSwitch();
    }
    private void OnTriggerEnter(Collider other) {  
        if (other.tag == "Player")
        {
            isIn=true;
        }
    }
    private void OnTriggerStay(Collider other) {
        if (other.tag == "Player")
        {
            isIn=true;
        }
    }
    private void OnTriggerExit(Collider other) {
        if (other.tag == "Player")
        {
            isIn=false;
        }
    }
}
