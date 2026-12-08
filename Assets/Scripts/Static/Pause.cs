using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class Pause
{
    static bool paused = false;
    static GameObject pausemenu;
    public static void Start()
    {
        pausemenu = GameObject.Find("Pause");
    }
    public static void PauseGame(bool withmenu = true)
    {
        if(withmenu)
        {
            pausemenu.SetActive(true);
            if (Inventory.IsOpen()) Inventory.Close();
        }
        Time.timeScale = 0f;
        paused = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible= true;
    }
    public static void Resume(bool withmenu = true)
    {
        if(withmenu) pausemenu.SetActive(false);
        Time.timeScale = 1f;
        paused = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible= false;
    }
    public static bool OnPause()
    {
        return paused;
    }
}
