using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
//using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SearchService;
using UnityEngine.SceneManagement;

[System.Serializable]
public class Data
{
    public Vector3 playerposition;
    public float[] playerrotation = new float[2];
    public bool is2D;
    public string side;
    public string selectedwall;
    public int scene;
    public List<string> inventory;
    public List<string> items = new List<string>();
    public List<string> buttons = new List<string>();
    public List<string> animbuttons = new List<string>();
    public List<string> pickupobjname = new List<string>();
    public List<string> levers = new List<string>();
    public List<Vector3> pickupobjposition = new List<Vector3>();
    public List<string> fuseitemnames = new List<string>();
    public bool[] grid =new bool[2];
    public bool lift;
    public bool carddoor;
    public bool correct;
    public bool used;
    public Data(int scene)
    {
        this.scene = scene;
        GameObject player = GameObject.FindWithTag("Player");
        CameraSwitch cs = player.GetComponentInChildren<CameraSwitch>();
        playerposition = player.transform.position;
        playerrotation = player.GetComponent<Controller>().GetXYRotation();
        is2D = cs.GetSwitch();
        side = cs.GetSide();
        if(side != " ")  selectedwall = player.GetComponentInChildren<Shoot>().wall2.name;
        else selectedwall = " ";
        inventory = Inventory.Save();
        WhatItem[] arr = GameObject.FindObjectsByType<WhatItem>(FindObjectsSortMode.None);
        foreach(var item in arr)
        {
            items.Add(item.name + "," + item.picked.ToString());
        }
        Button[] btns = GameObject.FindObjectsByType<Button>(FindObjectsSortMode.None);
        foreach(var btn in btns)
        {
            buttons.Add(btn.name + "," + btn.gameObject.layer);
        }
        AnimButton[] animarr = GameObject.FindObjectsByType<AnimButton>(FindObjectsSortMode.None);
        foreach(var btn in animarr)
        {
            animbuttons.Add(btn.name + "," + (btn.GetI()-1));
        }
        if(GameObject.Find("liftfloor")) lift = GameObject.Find("liftfloor").GetComponent<Animator>().GetBool("OnTop");
        PickUpobj[] pickuparr = GameObject.FindObjectsByType<PickUpobj>(FindObjectsSortMode.None);
        foreach(var obj in pickuparr)
        {
            pickupobjname.Add(obj.name);
            pickupobjposition.Add(obj.transform.position);
        }
        Lever[] leverarr = GameObject.FindObjectsByType<Lever>(FindObjectsSortMode.None);
        foreach(var lever in leverarr)
        {
            levers.Add(lever.name + ","+ Convert.ToString(lever.ready) + "," + Convert.ToString(lever.IsActivated()));
        }
        if(GameObject.FindObjectOfType<CardDoor>()) carddoor = GameObject.FindObjectOfType<CardDoor>().open;
        FuseSlot[] fslots = GameObject.FindObjectsByType<FuseSlot>(FindObjectsSortMode.None);
        foreach(var slot in fslots)
        {
            if(slot.IsWithFuse()) fuseitemnames.Add(slot.name + "," + slot.GetItem().name);
        }
        if(GameObject.FindObjectOfType<Grid>())
        {
            grid[0] = GameObject.FindObjectOfType<Grid>().IsBreak();
            grid[1] = GameObject.FindObjectOfType<Grid>().IsBlocked();
        }
        if(GameObject.FindObjectOfType<EndChoice>(true))
        {
            EndChoice ec = GameObject.FindObjectOfType<EndChoice>(true);
            correct = ec.IsCorrect();
            used= ec.IsUsed();
        }
        Debug.Log("===============================");
    }
}
