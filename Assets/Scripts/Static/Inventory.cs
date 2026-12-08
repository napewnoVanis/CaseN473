using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class Inventory
{
    static GameObject ui;
    static GameObject inventory;
    static bool isOpen = false;
    static int audiocount = 0, notescount = 0, useitemcount = 0;
    public static List<string> LastSave;
    static Slot[,] slots = new Slot[3, 10];
    public static void Start()
    {
        ui = GameObject.Find("InGame");
        inventory = GameObject.Find("Inventory");
        inventory.SetActive(false);
        for (int i = 1; i <= 3; i++)
        {
            for (int j = 0; j < inventory.transform.GetChild(i).GetChild(1).childCount; j++)
            {
                if (slots[i - 1,j] != null && slots[i - 1,j].item != null) inventory.transform.GetChild(i).GetChild(1).GetChild(j).GetComponent<Slot>().item = slots[i - 1,j].item;
                slots[i - 1,j] = inventory.transform.GetChild(i).GetChild(1).GetChild(j).GetComponent<Slot>();
            }
        }
    }

    public static void Open()
    {
        inventory.SetActive(true);
        ui.SetActive(false);
        inventory.GetComponentInChildren<View>().Pause();
        Pause.PauseGame(false);
        isOpen = !isOpen;
    }
    public static void Clear()
    {
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 10; j++)
            {
                slots[i,j] = null;
            }
        }
        useitemcount=0;
        notescount=0;
        audiocount=0;
    }
    public static void Close()
    {
        inventory.SetActive(false);
        ui.SetActive(true);
        Pause.Resume(false);
        isOpen = !isOpen;
    }
    public static void AddItem(ItemsInventory item)
    {
        switch (item.type)
        {           
            case ItemType.Items:
            slots[0, useitemcount].item = item;
            useitemcount++;
            Debug.Log(useitemcount);
            break;
            case ItemType.Notes:
            slots[1, notescount].item = item;
            notescount++;
            break;
            case ItemType.Audio:
            slots[2, audiocount].item = item;
            audiocount++;
            break;
        }
    }
    public static void DeleteItem(ItemsInventory item)
    {
        for (int i = 1; i <= 3; i++)
        {
            for (int j = 0; j < 10; j++)
            {
                if(slots[i-1,j].item == item || slots[i-1,j].item == null)
                {
                    if (j+1 <10 && slots[i - 1,j+1] != null && slots[i - 1,j+1].item != null)
                    {
                        slots[i - 1,j].item = slots[i - 1,j+1].item;
                        slots[i - 1,j+1].item = null;
                    }
                    else slots[i - 1,j].item = null;
                }
            }
        }
        switch (item.type)
        {           
            case ItemType.Items:
            useitemcount--;
             Debug.Log(useitemcount);
            break;
            case ItemType.Notes:
            notescount--;
            break;
            case ItemType.Audio:
            audiocount--;
            break;
        }

    }
    public static bool IsOpen()
    {
        return isOpen;
    }
    public static List<string> Save()
    {
        List<string> list = new List<string>();
        list.Add($"{useitemcount},{notescount},{audiocount}");
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 10; j++)
            {
                if (slots[i, j].item != null)
                {
                    list.Add($"{i},{j},{slots[i,j].item.name}");
                }
            }
        }
        return list;
    }
    public static void Load(List<string> inventory)
    {
        for (int i = 0; i < inventory.Count; i++)
        {
            string[] s = inventory[i].Split(',');
            if(i==0) 
            {
                useitemcount = Convert.ToInt32(s[0]);
                notescount = Convert.ToInt32(s[1]);
                audiocount = Convert.ToInt32(s[2]);
            }
            else slots[Convert.ToInt32(s[0]),Convert.ToInt32(s[1])].item = Resources.Load<ItemsInventory>("Items/" + s[2]);
        }
    }
}
