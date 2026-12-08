using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BindButton : MonoBehaviour
{
    GameObject button;
    private void OnGUI() 
    {
        if(button)
        {
            Event e = Event.current;
            if(e.isKey || e.isMouse)
            {
                switch(button.name)
                {
                    case "Up":
                    Binds.Up = Set(Binds.Up,e);
                    break;
                    case "Down":
                    Binds.Down = Set(Binds.Down,e);
                    break;
                    case "Left":
                    Binds.Left = Set(Binds.Left,e);
                    break;
                    case "Right":
                    Binds.Right = Set(Binds.Right,e);
                    break;
                    case "Jump":
                    Binds.Jump = Set(Binds.Jump,e);
                    break;
                    case "Use":
                    Binds.Use = Set(Binds.Use,e);
                    break;
                    case "Switch":
                    Binds.Switch = Set(Binds.Switch,e);
                    break;
                    case "Shoot":
                    Binds.Shoot = Set(Binds.Shoot,e);
                    break;
                    case "Pick":
                    Binds.Pick = Set(Binds.Pick,e);
                    break;
                    case "Inventory":
                    Binds.Inventory = Set(Binds.Inventory,e);
                    break;
                    case "QSave":
                    Binds.QuickSave = Set(Binds.QuickSave,e);
                    break;
                    case "QLoad":
                    Binds.QuickLoad = Set(Binds.QuickLoad,e);
                    break;
                    case "Pause":
                    Binds.Pause = Set(Binds.Pause,e);
                    break;
                }
                button=null;
                SaveLoad.GeneralSave();
                SaveLoad.GeneralLoad();
            }
        }
    }
    KeyCode Set(KeyCode k, Event e)
    {
        if(Input.GetMouseButtonDown(0)) k = KeyCode.Mouse0;
        else if(Input.GetMouseButtonDown(1)) k = KeyCode.Mouse1;
        else k = e.keyCode;
        return k;
    }
    public void SetBind()
    {
        button=gameObject;
    }
}
