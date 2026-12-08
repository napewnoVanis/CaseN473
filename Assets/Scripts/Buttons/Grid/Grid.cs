using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Grid : MonoBehaviour
{
    bool block= false;
    bool breaked = false;
    private void OnTriggerEnter(Collider other) 
    {
        if(!breaked){
        if(other.tag=="Player" && !block)
        {
            Break();
        }
        else
        {
            Rigidbody[] rbs= GetComponentsInChildren<Rigidbody>();
            foreach(var rb in rbs)
            {
                rb.useGravity = false;
                rb.isKinematic = true;
            }
        }
        }
    }
    public void Block()
    {
        block=true;
    }
    public void UnBlock()
    {
        block=false;
    }
    public void Break()
    {
        Rigidbody[] rbs= GetComponentsInChildren<Rigidbody>();
        foreach(var rb in rbs)
        {
            rb.useGravity = true;
            rb.isKinematic = false;
        }
        breaked = true;
    }
    public bool IsBreak()
    {
        return breaked;
    }
    public bool IsBlocked()
    {
        return block;
    }
}
