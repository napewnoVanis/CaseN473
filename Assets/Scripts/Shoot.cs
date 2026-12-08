using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.Assertions.Must;
using UnityEngine.Rendering;

public class Shoot : MonoBehaviour
{
    [SerializeField]Camera cam;
    Material SelectMaterial;
    Material StartMaterial;
    public GameObject wall1, wall2;
    CameraSwitch cs;
    public KeyCode key = KeyCode.Mouse0;
    [SerializeField] ParticleSystem shoot;
    AudioSource shootsound;
    ParticleSystem[] shoots;
    void Start()
    {
        cs  = cam.GetComponent<CameraSwitch>();
        shoots = shoot.GetComponentsInChildren<ParticleSystem>();
        shootsound= GetComponent<AudioSource>();
    }


    void Update()
    {
        if (Input.GetKeyDown(Binds.Shoot) && !Pause.OnPause() && cs.GetSwitch() == false) Cast();
    }
    void Cast()
    {
        shootsound.Play();
        foreach(var sh in  shoots)
        {
            sh.Play();
        }
        Vector3 center = new Vector3(Screen.width/2, Screen.height/2, 0);
        Ray ray = cam.ScreenPointToRay(center);
        if(Physics.Raycast(ray, out RaycastHit  hit))
        {
            if(hit.transform.gameObject.layer == 9)
            {
                if(wall1==null) 
                {
                    wall2 = hit.transform.gameObject;
                    wall1 = wall2;
                    Change();
                }
                else
                {
                    wall1 = wall2;
                    wall1.GetComponent<MeshRenderer>().material = StartMaterial;
                    wall2 = hit.transform.gameObject;
                    Change();
                }
            }
        }
    }
    void Change()
    {
        SelectMaterial = wall2.GetComponent<Camera2D>().GetSelectMaterial();
        StartMaterial =  wall2.GetComponent<MeshRenderer>().material;
        wall2.GetComponent<MeshRenderer>().material = SelectMaterial;
        cs.ChangeCam2D(wall2.GetComponent<Camera2D>().GetCamera());
        cs.SwitchSide(wall2.tag[1].ToString());
    }
    public void Load(GameObject w2)
    {
        wall2 = w2;
        wall1 = wall2;
        Change();
    }
}
