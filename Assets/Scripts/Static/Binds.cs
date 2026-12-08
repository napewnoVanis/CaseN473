using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class Binds
{
    public static KeyCode Up = KeyCode.W;
    public static KeyCode Down = KeyCode.S;
    public static KeyCode Left = KeyCode.A;
    public static KeyCode Right = KeyCode.D;
    public static KeyCode Jump = KeyCode.Space;
    public static KeyCode Use = KeyCode.E;
    public static KeyCode Switch = KeyCode.LeftControl;
    public static KeyCode Shoot = KeyCode.Mouse0;
    public static KeyCode Pick = KeyCode.Mouse1;
    public static KeyCode Inventory = KeyCode.Tab;
    public static KeyCode QuickSave = KeyCode.F5;
    public static KeyCode QuickLoad = KeyCode.F9;
    public static KeyCode Pause = KeyCode.Escape;
    static string[] binds;
    public static string[] Save()
    {
        binds = new string[13]{Up.ToString(), Down.ToString(), Left.ToString(), Right.ToString(), Jump.ToString(), Use.ToString(), Switch.ToString(), Shoot.ToString(), Pick.ToString(), Inventory.ToString(), QuickSave.ToString(), QuickLoad.ToString(), Pause.ToString()};
        return binds;
    }
    public static void Load(GeneralData data)
    {
        Up = (KeyCode)Enum.Parse(typeof(KeyCode), data.binds[0]);
        Down = (KeyCode)Enum.Parse(typeof(KeyCode), data.binds[1]);
        Left = (KeyCode)Enum.Parse(typeof(KeyCode), data.binds[2]);
        Right = (KeyCode)Enum.Parse(typeof(KeyCode), data.binds[3]);
        Jump = (KeyCode)Enum.Parse(typeof(KeyCode), data.binds[4]);
        Use = (KeyCode)Enum.Parse(typeof(KeyCode), data.binds[5]);
        Switch = (KeyCode)Enum.Parse(typeof(KeyCode), data.binds[6]);
        Shoot = (KeyCode)Enum.Parse(typeof(KeyCode), data.binds[7]);
        Pick = (KeyCode)Enum.Parse(typeof(KeyCode), data.binds[8]);
        Inventory = (KeyCode)Enum.Parse(typeof(KeyCode), data.binds[9]);
        QuickSave = (KeyCode)Enum.Parse(typeof(KeyCode), data.binds[10]);
        QuickLoad = (KeyCode)Enum.Parse(typeof(KeyCode), data.binds[11]);
        Pause = (KeyCode)Enum.Parse(typeof(KeyCode), data.binds[12]);
    }
    public static Dictionary<string, object> GetLocalizationArgs()
    {
        return new Dictionary<string, object>
        {
            ["up"] = Up,
            ["down"] = Down,
            ["left"] = Left,
            ["right"] = Right,
            ["jump"] = Jump,
            ["use"] = Use,
            ["switch"] = Switch,
            ["shoot"] = Shoot,
            ["pick"] = Pick,
            ["inventory"] = Inventory,
            ["qsave"] = QuickSave,
            ["qload"] = QuickLoad,
            ["pause"] = Pause
        };
    }
}
public enum Bind
{
    Up, Down, Left, Right, Jump, Use, Switch, Shoot, Pick, Inventory, QuickSave, QuickLoad, Pause
}
