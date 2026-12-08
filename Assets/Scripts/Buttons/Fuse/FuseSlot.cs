using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FuseSlot : MonoBehaviour
{
    [SerializeField] UseItemColor color;
    [SerializeField] GameObject fuse;
    ItemsInventory item;
    MeshRenderer fusemesh;
    Collider fusecollider;
    UseItemColor colorfuse= UseItemColor.Null;
    bool activated = false;
    bool withfuse = false;
    void Start()
    {
        fusemesh = fuse.GetComponent<MeshRenderer>();
        fusecollider = fuse.GetComponent<Collider>();
        fusecollider.enabled  = false;
        fusemesh.enabled=false;
    }

    void Update()
    {
        if(colorfuse==color)
        {
            activated=true;
        }
        else activated = false;
    }
    public void AddFuse(ItemsInventory item)
    {
        this.item = item;
        withfuse = true;
        colorfuse = item.color;
        fusemesh.enabled = true;
        fusecollider.enabled  = true;
        switch (item.color)
        {
            case UseItemColor.Yellow:
            fusemesh.material.color = Color.yellow;
            break;
            case UseItemColor.Green:
            fusemesh.material.color = Color.green;
            break;
            case UseItemColor.Red:
            fusemesh.material.color = Color.red;
            break;
            case UseItemColor.Blue:
            fusemesh.material.color = Color.blue;
            break;
        }
        fuse.GetComponent<WhatItem>().item = item;
        fuse.GetComponent<WhatItem>().picked = false;
    }
    public void ClearFuse()
    {
        item = null;
        withfuse = false;
        colorfuse = UseItemColor.Null;
        fusemesh.material.color = Color.white;
        fusemesh.enabled = false;
        fusecollider.enabled  = false;
    }
    public bool IsActive()
    {
        return activated;
    }
    public bool IsWithFuse()
    {
        return withfuse;
    }
    public ItemsInventory GetItem()
    {
        return item;
    }
}
