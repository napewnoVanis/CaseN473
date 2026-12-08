using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckPlayerAndCollider : MonoBehaviour
{
    CameraSwitch cs;
    string side;
    private bool isIn;
    private void Start() 
    {
        cs = GetComponentInChildren<CameraSwitch>();
    }
    private void OnTriggerEnter(Collider other) 
    {
        if (other.GetComponent<Cube2D>()) 
        {
            side=other.GetComponent<Cube2D>().Getobjside();
            if(side == cs.GetSide() && !other.GetComponent<Cube2D>().isPush()) cs.Block();
        }
        else if (other.GetComponent<PlaneWallSwitch>()) 
        {
            side=other.GetComponent<PlaneWallSwitch>().Getobjside();
            if(side == cs.GetSide()) cs.Block();   
        }            
    }
    private void OnTriggerExit(Collider other) 
    {
        if (other.GetComponent<Cube2D>() || other.GetComponent<PlaneWallSwitch>()) 
        {
            cs.Unblock();
        }
    }
    private void OnTriggerStay(Collider other) 
    {
        if (other.GetComponent<Cube2D>()) 
        {
            side=other.GetComponent<Cube2D>().Getobjside();
            if(side == cs.GetSide() && !other.GetComponent<Cube2D>().isPush()) cs.Block();
            else cs.Unblock();
        }
        else if (other.GetComponent<PlaneWallSwitch>()) 
        {
            side=other.GetComponent<PlaneWallSwitch>().Getobjside();
            if(side == cs.GetSide()) cs.Block();
            else cs.Unblock();
        }     
    }
}
