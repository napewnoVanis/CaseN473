using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickUpobj : MonoBehaviour
{
    Rigidbody rb;
    CameraSwitch cs;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        cs = GameObject.FindObjectOfType<CameraSwitch>();
    }

    // Update is called once per frame
    void Update()
    {
        if(cs.GetSwitch())
        {
            if(Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit))
            {
                if(hit.transform.GetComponent<Cube2D>()) rb.isKinematic=true;
            }
        }
        else rb.isKinematic=false;      
    }
}
