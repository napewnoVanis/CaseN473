using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Door : MonoBehaviour
{
    Animator animator;
    public float WaitTime = 3;
    void Start()
    {
        animator = GetComponentInChildren<Animator>();
    }
    private void OnTriggerEnter(Collider other) 
    {
        OpenDoor();
        Invoke("CloseDoor", WaitTime);
    }
    void OpenDoor()
    {
        animator.SetBool("Open", true);
    }
    void CloseDoor()
    {
        animator.SetBool("Open", false);
    }
}
