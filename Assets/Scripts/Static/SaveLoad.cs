using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using Unity;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Localization.Settings;
public enum SaveSlot
{
    One,
    Two,
    Three,
    Four,
    AutoSave, 
    QuickSave, 
    Null
}
public static class SaveLoad
{
    static Data data;
    static string[] names = new string[4];
    private static void SetLanguage(string code)
    {
        var locale = LocalizationSettings.AvailableLocales.GetLocale(code);

        if (locale != null)
            LocalizationSettings.SelectedLocale = locale;
    }
    public static void GeneralSave()
    {
        UI ui = GameObject.FindObjectOfType<UI>();

        if (ui != null)
        {
            names = ui.GetNames();
        }

        GeneralData datatosave = new GeneralData(names);

        var json = JsonUtility.ToJson(datatosave);

        using (StreamWriter sw = new StreamWriter(
                   Application.streamingAssetsPath + "/Saves/generalsave.json"))
        {
            sw.WriteLine(json);
        }
    }
    public static string GetDefaultSaveName(int index)
    {
        return LocalizationSettings.StringDatabase.GetLocalizedString(
            "main",
            "saves.cell",
            new object[] { index + 1 }
        );
    }
    public static string GetSaveName(int index)
    {
        if (names != null &&
            index >= 0 &&
            index < names.Length &&
            !string.IsNullOrEmpty(names[index]))
        {
            return names[index];
        }

        return GetDefaultSaveName(index);
    }
    public static void RefreshSaveNames()
    {
        CheckSaves chs = GameObject.FindObjectOfType<CheckSaves>();

        if (chs == null)
            return;

        List<UnityEngine.UI.Button> buttons = chs.GetButtons();

        for (int i = 0; i < 4; i++)
        {
            string saveName = GetSaveName(i);

            int firstButton = i * 2;
            int secondButton = firstButton + 1;

            if (firstButton < buttons.Count)
            {
                buttons[firstButton]
                    .GetComponentInChildren<TextMeshProUGUI>().text = saveName;
            }

            if (secondButton < buttons.Count)
            {
                buttons[secondButton]
                    .GetComponentInChildren<TextMeshProUGUI>().text = saveName;
            }
        }
    }
    public static void GeneralLoad()
    {
        if(File.Exists(Application.streamingAssetsPath + "/Saves/generalsave.json"))
        {
            var json = File.ReadAllText(Application.streamingAssetsPath + "/Saves/generalsave.json");
            GeneralData data = JsonUtility.FromJson<GeneralData>(json);
            if (!string.IsNullOrEmpty(data.language))
            {
                SetLanguage(data.language);
            }
            else
            {
                SetLanguage("en");
            }
            names = new string[4];
            
            if (data.savenames != null)
            {
                for (int i = 0; i < data.savenames.Length && i < names.Length; i++)
                {
                    names[i] = data.savenames[i];
                }
            }

            UI ui = GameObject.FindObjectOfType<UI>();

            if (ui != null)
            {
                ui.SetNames(names);
            }
            RefreshSaveNames();
            Binds.Load(data);
            BindButton[] binds = GameObject.FindObjectsByType<BindButton>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            if(binds!=null)
            {
                foreach(var bind in binds)
                {
                    switch(bind.name)
                    {
                        case "Up":
                        bind.GetComponentInChildren<TextMeshProUGUI>().text = Binds.Up.ToString();
                        break;
                        case "Down":
                        bind.GetComponentInChildren<TextMeshProUGUI>().text = Binds.Down.ToString();
                        break;
                        case "Left":
                        bind.GetComponentInChildren<TextMeshProUGUI>().text = Binds.Left.ToString();
                        break;
                        case "Right":
                        bind.GetComponentInChildren<TextMeshProUGUI>().text = Binds.Right.ToString();
                        break;
                        case "Jump":
                        bind.GetComponentInChildren<TextMeshProUGUI>().text = Binds.Jump.ToString();
                        break;
                        case "Use":
                        bind.GetComponentInChildren<TextMeshProUGUI>().text = Binds.Use.ToString();
                        break;
                        case "Switch":
                        bind.GetComponentInChildren<TextMeshProUGUI>().text = Binds.Switch.ToString();
                        break;
                        case "Shoot":
                        bind.GetComponentInChildren<TextMeshProUGUI>().text = Binds.Shoot.ToString();
                        break;
                        case "Pick":
                        bind.GetComponentInChildren<TextMeshProUGUI>().text = Binds.Pick.ToString();
                        break;
                        case "Inventory":
                        bind.GetComponentInChildren<TextMeshProUGUI>().text = Binds.Inventory.ToString();
                        break;
                        case "QSave":
                        bind.GetComponentInChildren<TextMeshProUGUI>().text = Binds.QuickSave.ToString();
                        break;
                        case "QLoad":
                        bind.GetComponentInChildren<TextMeshProUGUI>().text = Binds.QuickLoad.ToString();
                        break;
                        case "Pause":
                        bind.GetComponentInChildren<TextMeshProUGUI>().text = Binds.Pause.ToString();
                        break;
                }
                }
            }
            AudioSource[] audios = GameObject.FindObjectsByType<AudioSource>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach(var audio in audios)
            {
                audio.volume=data.volume/2;
            }
            Controller controller = GameObject.FindObjectOfType<Controller>();
            if(controller) controller.SetSensitivity(data.sens);
            VolumeAndSensitivity.volume = data.volume;
            VolumeAndSensitivity.sensitivity = data.sens;
            Slider[] sliders = GameObject.FindObjectsByType<Slider>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach(var s in sliders)
            {
                if(s.name == "Volume") s.value = data.volume;
                else if(s.name == "Sensitivity") s.value = data.sens;
            }
        }
        else
        {
            SetLanguage("en");
        }
    }
    public static void Save(SaveSlot slot = SaveSlot.QuickSave)
    {
        string path = Application.streamingAssetsPath + "/Saves";
        switch(slot)
        {
            case SaveSlot.One:
            path += "/save1.json";
            break;
            case SaveSlot.Two:
            path += "/save2.json";
            break;
            case SaveSlot.Three:
            path += "/save3.json";
            break;
            case SaveSlot.Four:
            path += "/save4.json";
            break;
            case SaveSlot.AutoSave:
            path += "/autosave.json";
            break;
            case SaveSlot.QuickSave:
            path += "/quicksave.json";
            break;
        }
        Data datatosave = new Data(SceneManager.GetActiveScene().buildIndex);
        var json = JsonUtility.ToJson(datatosave);
        using (StreamWriter sw = new StreamWriter(path))
        {
            sw.WriteLine(json);
        }
    }
    public static void Load(SaveSlot slot = SaveSlot.QuickSave)
    {   
        string path = Application.streamingAssetsPath + "/Saves";
        switch(slot)
        {
            case SaveSlot.One:
            path += "/save1.json";
            break;
            case SaveSlot.Two:
            path += "/save2.json";
            break;
            case SaveSlot.Three:
            path += "/save3.json";
            break;
            case SaveSlot.Four:
            path += "/save4.json";
            break;
            case SaveSlot.AutoSave:
            path += "/autosave.json";
            break;
            case SaveSlot.QuickSave:
            path += "/quicksave.json";
            break;
        }
        var json = File.ReadAllText(path);
        data = JsonUtility.FromJson<Data>(json);
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.LoadScene(data.scene, LoadSceneMode.Single);
    }
    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        MonoBehaviour monoBehaviour = GameObject.FindWithTag("Player").GetComponent<MonoBehaviour>();
        monoBehaviour.StartCoroutine(ContinueLoad());
    }
    static IEnumerator ContinueLoad()
    {
        yield return new WaitForEndOfFrame();
        GameObject player = GameObject.FindWithTag("Player");
        CameraSwitch cs = player.GetComponentInChildren<CameraSwitch>();
        if (data.selectedwall != " ") 
        {
            player.GetComponentInChildren<Shoot>().Load(GameObject.Find(data.selectedwall));
            if(data.is2D) cs.SwitchDim();
        }

        player.transform.position = data.playerposition;
        player.GetComponent<Controller>().SetXYRotation(data.playerrotation);
        SceneManager.sceneLoaded -= OnSceneLoaded;
        Inventory.Load(data.inventory);
        WhatItem[] arr = GameObject.FindObjectsByType<WhatItem>(FindObjectsSortMode.None);
        for(int i = 0; i < data.items.Count; i++)
        {
            string[] s = data.items[i].Split(',');
            for(int j = 0; j < arr.Length; j++)
            {
                if(s[0] == arr[j].name && Convert.ToBoolean(s[1]))
                {
                    arr[j].Pick();
                    continue;
                }
            }            
        }
        Button[] buttons = GameObject.FindObjectsByType<Button>(FindObjectsSortMode.None);
        for(int i = 0; i < data.buttons.Count; i++)
        {
            string[] s = data.buttons[i].Split(',');
            Debug.Log(s[1]);
            for(int j = 0; j < buttons.Length; j++)
            {
                if(buttons[j].name == s[0] && Int32.Parse(s[1]) == 0) 
                {
                    buttons[j].Move();
                    continue;
                }
            }
        }
        AnimButton[] animb = GameObject.FindObjectsByType<AnimButton>(FindObjectsSortMode.None);
        for(int i = 0; i < data.animbuttons.Count; i++)
        {
            string[] s = data.animbuttons[i].Split(',');
            for(int j = 0; j < animb.Length; j++)
            {
                if(animb[j].name == s[0]) 
                {
                    animb[j].SetI(Int32.Parse(s[1]));
                    animb[j].Move();
                    continue;
                }
            }
        }
        if(GameObject.Find("liftfloor")) GameObject.Find("liftfloor").GetComponent<Animator>().SetBool("OnTop", data.lift);
        PickUpobj[] pickupobjp = GameObject.FindObjectsByType<PickUpobj>(FindObjectsSortMode.None);
        if(SceneManager.GetActiveScene().buildIndex == 6 && data.pickupobjname.Count > pickupobjp.Length) 
        {
            GameObject.FindAnyObjectByType<CreateWithPlate>().Create();
        }
        PickUpobj[] pickupobj = GameObject.FindObjectsByType<PickUpobj>(FindObjectsSortMode.None);
        for(int i = 0; i < data.pickupobjname.Count; i++)
        {
            for(int j = 0; j < pickupobj.Length; j++)
            {
                if(pickupobj[j].name == data.pickupobjname[i]) 
                {
                    Debug.Log(pickupobj[j].name);
                    pickupobj[j].transform.position = data.pickupobjposition[i];
                    continue;
                }
            }
        }
        Lever[] levers = GameObject.FindObjectsByType<Lever>(FindObjectsSortMode.None);
        for(int i = 0; i < data.levers.Count; i++)
        {
            string[] s = data.levers[i].Split(',');
            for(int j = 0; j < levers.Length; j++)
            {
                if(levers[j].name == s[0]) 
                {
                    levers[j].ready = Convert.ToBoolean(s[1]);
                    if(Convert.ToBoolean(s[2])) levers[j].Move();
                    continue;
                }
            }
        }
        if(GameObject.FindObjectOfType<CardDoor>()) GameObject.FindObjectOfType<CardDoor>().open = data.carddoor;
        FuseSlot[] fslots = GameObject.FindObjectsByType<FuseSlot>(FindObjectsSortMode.None);
        for(int i = 0; i < data.fuseitemnames.Count; i++)
        {
            string[] s = data.fuseitemnames[i].Split(',');
            for(int j = 0; j < fslots.Length; j++)
            {
                if(fslots[j].name == s[0]) 
                {
                    fslots[j].AddFuse(Resources.Load<ItemsInventory>("Items/" + s[1]));
                    continue;
                }
            }
        }
        if(GameObject.FindObjectOfType<Grid>())
        {
            if(data.grid[0]) GameObject.FindObjectOfType<Grid>().Break();
            if(data.grid[1]) GameObject.FindObjectOfType<Grid>().Block();          
        }
        if(GameObject.FindObjectOfType<EndChoice>(true))
        {
            EndChoice ec = GameObject.FindObjectOfType<EndChoice>(true);
            ec.SetCorrect(data.correct);
            if(data.used) ec.Exit();
        }
    }
}
