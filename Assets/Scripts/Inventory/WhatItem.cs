using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WhatItem : MonoBehaviour
{
    public ItemsInventory item;
    [SerializeField] GameObject Light;
    [SerializeField]GameObject add;
    public bool picked = false; 
    public ItemsInventory Pick()
    {
        if(item!=null)
        {
            picked = true;
            if(GetComponentInParent<FuseSlot>())
            {
                 GetComponentInParent<FuseSlot>().ClearFuse();
            }   
            else
            {
                if(GetComponent<MeshRenderer>())GetComponent<MeshRenderer>().enabled = false;
                if(add) add.SetActive(false);
                if(Light)Light.SetActive(false);
                GetComponent<Collider>().enabled = false;
            }
            Debug.Log(item.itemname);
            return item;
        }
        else return null;
    }
}
