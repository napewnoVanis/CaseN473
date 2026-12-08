using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Localization.Settings;


public class Hint : MonoBehaviour
{
    TextMeshProUGUI text;
    Camera cam;
    void Start()
    {
        text = GetComponent<TextMeshProUGUI>();
        cam = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();
    }
    private string GetHint(string key)
    {
        return LocalizationSettings.StringDatabase.GetLocalizedString(
            "UI",
            key,
            new object[]
            {
                Binds.GetLocalizationArgs()
            }
        );
    }
    void Update()
    {
        Vector3 center = new Vector3(Screen.width/2, Screen.height/2,0);
        Ray ray = cam.ScreenPointToRay(center);
        if (Physics.Raycast(ray, out RaycastHit hit, 3f))
        {
            if (hit.transform.gameObject.layer == 12 ||
                (hit.transform.CompareTag("Lever") &&
                 hit.transform.GetComponent<Lever>().ready))
            {
                text.text = GetHint("hint.interact");
            }
            else if (hit.transform.gameObject.layer == 7)
            {
                if (!cam.GetComponentInParent<PickUp>().IsPicked())
                    text.text = GetHint("hint.pickup");
                else
                    text.text = GetHint("hint.drop");
            }
            else if (hit.transform.gameObject.layer == 11)
            {
                text.text = GetHint("hint.collect");
            }
            else if (hit.transform.CompareTag("end"))
            {
                text.text = GetHint("hint.contact");
            }
            else
            {
                text.text = "";
            }
        }
        else
        {
            text.text="";
        }
    }
}
