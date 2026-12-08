using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Button : MonoBehaviour
{
    Transform indicator;
    void Start()
    {
        indicator = transform.GetChild(0);
    }
    public void Move()
    {
        (GetComponent<MeshRenderer>().material, indicator.GetComponent<MeshRenderer>().material) = (indicator.GetComponent<MeshRenderer>().material, GetComponent<MeshRenderer>().material);
        gameObject.layer=13;
    }
}
