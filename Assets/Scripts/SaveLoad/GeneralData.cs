using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Localization.Settings;

[System.Serializable]
public class GeneralData
{
    public string[] savenames;
    public string[] binds;
    public float volume;
    public float sens;
    public string language;

    public GeneralData(string[] names)
    {
        savenames = names != null
            ? (string[])names.Clone()
            : new string[4];

        binds = Binds.Save();
        volume = VolumeAndSensitivity.volume;
        sens = VolumeAndSensitivity.sensitivity;

        language = LocalizationSettings.SelectedLocale != null
            ? LocalizationSettings.SelectedLocale.Identifier.Code
            : "en";
    }
}