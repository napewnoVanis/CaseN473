using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LeverDoor : MonoBehaviour
{
    [SerializeField]Lever lever;
    Animator animator;
    bool stop = false;
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if(!stop) animator.SetBool("Open", lever.IsActivated());
    }
    public void Stop()
    {
        stop = true;
    }
    public void UnStop()
    {
        stop = false;
    }
}
