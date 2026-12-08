using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class EScript : MonoBehaviour
{
    Camera cam;

    void Start()
    {
        cam = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();
    }

    void Update()
    {
        Vector3 center = new Vector3(Screen.width/2, Screen.height/2,0);
        Ray ray = cam.ScreenPointToRay(center);
        if (Physics.Raycast(ray, out RaycastHit hit, 3))
        {
            if(Input.GetKeyDown(Binds.Use) && !Pause.OnPause())
            {
                if (hit.transform.gameObject.layer == 11)
                {
                    Inventory.AddItem(hit.transform.GetComponent<WhatItem>().Pick());
                }
                else if (hit.transform.gameObject.layer == 12)
                {
                    if (hit.transform.GetComponent<Button>())
                    {
                        hit.transform.GetComponent<Button>().Move();
                    }
                    else if (hit.transform.GetComponent<LiftButton>())
                    {
                        hit.transform.GetComponent<LiftButton>().Move();
                    }
                    else if (hit.transform.GetComponent<AnimButton>())
                    {
                        hit.transform.GetComponent<AnimButton>().Move();
                    }
                }
                else if (hit.transform.tag == "Lever")
                {
                    hit.transform.GetComponent<Lever>().Move();
                }
                else if (hit.transform.tag == "end")
                {
                    GameObject.FindObjectOfType<ReturnToEndChoice>(true).Open();
                }
            }
        }
    }
}
