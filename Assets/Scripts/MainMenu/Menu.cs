using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Localization.Settings;


public class Menu : MonoBehaviour
{
    private void Start() 
    {
        SaveLoad.GeneralLoad();
    }
    public void Exit()
    {
        Application.Quit();
        SaveLoad.GeneralSave();
    }
    public void StartLevel(int n)
    {
        SceneManager.LoadScene(n);
    }

    public void VolumeChange(Slider volume)
    {
        VolumeAndSensitivity.volume = volume.value;
        SaveLoad.GeneralSave();
        SaveLoad.GeneralLoad();
    }
    public void SensitivityChange(Slider sensitivity)
    {
        VolumeAndSensitivity.sensitivity  = sensitivity.value;
        SaveLoad.GeneralSave();
        SaveLoad.GeneralLoad();
    }
    public void LanguageChange()
    {
        if (LocalizationSettings.SelectedLocale.Identifier.Code == "uk")
            LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.GetLocale("en");
        else
            LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.GetLocale("uk");
        SaveLoad.GeneralSave();
        SaveLoad.RefreshSaveNames();
    }
}
