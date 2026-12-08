using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;
public enum ItemType{Items,Audio,Notes}
public enum UseItemType{Lever, Card, Fuse}
public enum UseItemColor{Yellow, Black, Red, Blue, Green, Null}
[CreateAssetMenu(fileName ="ItemsInventory",menuName ="Inventory/Item")]
public class ItemsInventory : ScriptableObject
{
    public Sprite sprite;
    public LocalizedString itemname;
    public LocalizedString description;
    public ItemType type;
    [Header("Audio")]
    public LocalizedAudioClip audio;
    public Sprite spriteview;
    public LocalizedString Text;
    [Header("UseItem")]
    public UseItemType useItemType;
    public UseItemColor color;
    public void OpenDoor(GameObject door)
    {
        door.GetComponent<CardDoor>().open = true;
    }
    public void RepairLever(GameObject lever)
    {
        lever.GetComponent<Lever>().ready = true;
    }
    public void AddFuse(GameObject fuseSlot)
    {
        fuseSlot.GetComponent<FuseSlot>().AddFuse(this);
    }
}
