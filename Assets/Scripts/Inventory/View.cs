using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class View : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI itemname;
    [SerializeField] TextMeshProUGUI description;
    [SerializeField] TextMeshProUGUI text;
    [SerializeField] Image img;
    [SerializeField] GameObject textButton, playButton, useButton;
    [SerializeField] AudioSource audioSource;
    [SerializeField] Slider slider;
    [SerializeField] GameObject textBox;
    ItemsInventory item;
    Camera cam;
    bool isplaying = false; 

    void Start()
    {
        cam = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();
    }
    void Update()
    {
        if (audioSource.isPlaying)
        {
            slider.value = audioSource.time;
        }
        if(item && item.type == ItemType.Items) Use();
    }
    public void Use()
    {
        Vector3 center = new Vector3(Screen.width/2, Screen.height/2,0);
        Ray ray = cam.ScreenPointToRay(center);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            if((hit.transform.GetComponent<CardDoor>() && item.useItemType == UseItemType.Card && hit.transform.GetComponent<CardDoor>().GetColor() == item.color) || (hit.transform.GetComponent<Lever>() && item.useItemType == UseItemType.Lever) || (hit.transform.GetComponent<FuseSlot>() && item.useItemType == UseItemType.Fuse && !hit.transform.GetComponent<FuseSlot>().IsWithFuse()))
            {
                if (Physics.Raycast(ray, out RaycastHit hit1, 3f))
                {
                    if(hit1.transform.gameObject==hit.transform.gameObject)
                    {
                        useButton.GetComponent<UnityEngine.UI.Button>().interactable = true;
                        useButton.GetComponent<UseButton>().Set(item, hit.transform.gameObject);
                    }
                }
            }
            else 
            {
                useButton.GetComponent<UnityEngine.UI.Button>().interactable = false;
            }
        }
    }
    public void SetItem(ItemsInventory item)
    {
        this.item = item;
        itemname.text = item.itemname.GetLocalizedString();
        description.text = item.description.GetLocalizedString();
        if(item.spriteview) img.sprite = item.spriteview;
        else img.sprite = item.sprite; 
        img.color = new Color(0xFF, 0xFF, 0xFF, 255);
        switch(item.type)
        {
            case ItemType.Items:
            slider.gameObject.SetActive(false);
            playButton.SetActive(false);
            textButton.SetActive(false);
            useButton.SetActive(true);
            Clear();
            break;
            case ItemType.Notes:
            slider.gameObject.SetActive(false);
            playButton.SetActive(false);
            textButton.SetActive(true);
            useButton.SetActive(false);
            Clear();
            break;
            case ItemType.Audio:
            slider.gameObject.SetActive(true);
            playButton.SetActive(true);
            textButton.SetActive(true);
            useButton.SetActive(false);
            Clear();
            audioSource.clip = item.audio.LoadAsset();
            slider.value=0;
            slider.maxValue = audioSource.clip.length;
            break;
        }
    }
    void Clear()
    {
        if(isplaying) Play();
        if(textBox.activeSelf) textBox.SetActive(false);
    }
    public void FullClear()
    {
        itemname.text = "";
        description.text = "";
        img.sprite = null;
        img.color = new Color(0xFF, 0xFF, 0xFF, 0);
        slider.gameObject.SetActive(false);
        playButton.SetActive(false);
        textButton.SetActive(false);
        useButton.SetActive(false);
        Clear();
    }
    public void Play()
    {
        if(!isplaying)
        {
            audioSource.Play();
        }
        else
        {
            audioSource.Pause();
        }
        isplaying = !isplaying;
    }
    public void Change()
    {
        audioSource.time = slider.value;
    }
    public bool IsPlaying()
    {
        return isplaying;
    }
    public void Pause()
    {
        if(audioSource.clip != null)
        {
            audioSource.Pause();
            isplaying = false;
        }
    }
    public void Addtext()
    {
        text.text = item.Text.GetLocalizedString();
    }
}
