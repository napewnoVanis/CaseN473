using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClearSide : MonoBehaviour
{
    CameraSwitch cs;
    private void Start() {
        cs = GameObject.FindGameObjectWithTag("Player").GetComponentInChildren<CameraSwitch>();
    }
    private void OnTriggerEnter(Collider other) 
    {
        if(other.tag == "Player")
        {
            if (cs.GetSwitch()) cs.SwitchDim();
            cs.SwitchSide(" ");
        }
    }
}
