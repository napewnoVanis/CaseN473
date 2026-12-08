using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Slot : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    public ItemsInventory item;
    [SerializeField] float scale = 15;
    float[] size = new float[2];
    Color c;
    void Start()
    {
        size[0] = GetComponent<RectTransform>().sizeDelta.x;
        size[1] = GetComponent<RectTransform>().sizeDelta.y;
        c=gameObject.GetComponent<Image>().color;
    }
    void Update()
    {
        if (item!=null)
        {
            gameObject.GetComponent<Image>().sprite = item.sprite;
            gameObject.GetComponent<Image>().color = new Color(0xFF, 0xFF, 0xFF, 255);
        }
        else
        {
            gameObject.GetComponent<Image>().color = c;
            gameObject.GetComponent<Image>().sprite = null;
        }
    }
    public void OnPointerClick(PointerEventData e)
    {
        if (item!=null)
        {
            Transform.FindObjectOfType<View>().SetItem(item);
        }
    }
    public void OnPointerEnter(PointerEventData e)
    {
        GetComponent<RectTransform>().sizeDelta = new Vector2(size[0] + scale, size[1] + scale);
    }

    public void OnPointerExit(PointerEventData e)
    {
        GetComponent<RectTransform>().sizeDelta = new Vector2(size[0], size[1]);
    }
}
