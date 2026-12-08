using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloseDoorTrigger : MonoBehaviour
{
    public Animator door;
    private void OnTriggerEnter(Collider other) 
    {
        if(other.tag == "Player")
        {
            door.SetBool("Open", false);
        }
    }
}
