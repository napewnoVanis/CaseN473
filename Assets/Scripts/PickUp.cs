using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickUp : MonoBehaviour
{
    [SerializeField]LayerMask mask;
    [SerializeField]Camera cam;
    [SerializeField]Transform point;
    [SerializeField]float range = 3f;
    [SerializeField]float speed = 3f;
    [SerializeField] ParticleSystem particle;
    [SerializeField] AudioSource audiosrc;
    public KeyCode PickUpKey = KeyCode.Mouse0;
    GameObject PickObject;
    Rigidbody PickObjectRb;
    bool picked = false;
    Ray ray;
    void Start()
    {
        particle.Play();
        particle.Stop();
        audiosrc.Play();
        audiosrc.Stop();
    }
    void Update()
    {
        Vector3 center = new Vector3(Screen.width/2, Screen.height/2,0);
        ray = cam.ScreenPointToRay(center);
        if(Input.GetKeyDown(Binds.Pick) && !Pause.OnPause())
        {
            if(picked)
            {
                Stop();
            }
            else if(Physics.Raycast(ray, out RaycastHit hit, range, mask))
            {
                PickObject = hit.transform.gameObject;
                PickObjectRb = PickObject.GetComponent<Rigidbody>();
                PickObjectRb.useGravity = false;
                picked = true;
                if(cam.GetComponent<CameraSwitch>().GetSwitch()) Stop(); 
            }
        }
        Particles();
        Sound();
    }
    void FixedUpdate() 
    {
        if(picked)
        {
            Vector3 direction = point.position - PickObjectRb.position;
            float distance = direction.magnitude;
            PickObjectRb.velocity = direction * distance * speed;
            if (distance > range)
            {
                Stop();
            }         
        }
    }
    void Stop()
    {
        PickObjectRb.useGravity = true;
        PickObject = null;
        PickObjectRb = null;
        picked = false;
    }
    public bool IsPicked()
    {
        return picked;
    }
    void Particles()
    {
        if(picked) 
        {
            particle.Play();
        }
        else 
        {
            particle.Stop();
        }
    }
    void Sound()
    {
        bool p=false;
        if(picked) 
        {
            if(!audiosrc.isPlaying) audiosrc.Play();
        }
        else 
        {
            audiosrc.Stop();
        }
        if(Pause.OnPause() && audiosrc.isPlaying)
        {
            audiosrc.Pause();
            p=true;
        }
        else if(!Pause.OnPause() && p)
        {
            audiosrc.UnPause();
            p=false;
        }
    }
}
