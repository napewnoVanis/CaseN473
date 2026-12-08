using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class UseButton : MonoBehaviour
{
    ItemsInventory item;
    GameObject obj;
    View view;
    UnityEngine.UI.Button button;
    void Start()
    {
        button = GetComponent<UnityEngine.UI.Button>();
        button.onClick.AddListener(Use);
        view = GameObject.FindAnyObjectByType<View>();
    }
    public void Set(ItemsInventory item, GameObject obj)
    {
        this.item = item;
        this.obj = obj;
    }
    public void Use()
    {
        switch (item.useItemType)
        {
            case UseItemType.Card:
            item.OpenDoor(obj);
            break;
            case UseItemType.Lever:
            item.RepairLever(obj);
            Inventory.DeleteItem(item);
            view.FullClear();
            break;
            case UseItemType.Fuse:
            item.AddFuse(obj);
            Inventory.DeleteItem(item);
            view.FullClear();
            break;
        }
    }
}
