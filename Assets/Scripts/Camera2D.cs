using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Camera2D : MonoBehaviour
{
    [SerializeField] Camera Cam2D;
    [SerializeField] Material SelectMaterial;
    private void Start() {
        if (GetComponent<Camera>()) Cam2D = GetComponent<Camera>();
    }
    public Camera GetCamera()
    {
        return Cam2D;
    }
    public Material GetSelectMaterial()
    {
        return SelectMaterial;
    }
}
