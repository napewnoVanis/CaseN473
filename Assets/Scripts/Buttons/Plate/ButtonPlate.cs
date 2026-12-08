using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

public class ButtonPlate : MonoBehaviour
{
    [SerializeField] Material deactivatedM;
    Material activatedM;
    [SerializeField]List<MeshRenderer> indicators = new List<MeshRenderer>();
    [SerializeField]LayerMask layers;
    [SerializeField] float rayRange;
    Animator animator;
    bool pressed;
    void Start() 
    {
        animator = GetComponentInParent<Animator>();
        activatedM = GetComponent<MeshRenderer>().material;
    }
    void Update() 
    {
        if(Physics.Raycast(transform.position, Vector3.up, transform.localScale.y/2 + rayRange, layers))
        {
            pressed = true;
            animator.SetBool("Pressed", pressed);
            GetComponent<MeshRenderer>().material = deactivatedM;
            foreach(var indicator in indicators)
            {
                indicator.material = activatedM;
            }
        }
        else
        {
            pressed = false;
            animator.SetBool("Pressed", pressed);           
            GetComponent<MeshRenderer>().material = activatedM;
            foreach(var indicator in indicators)
            {
                indicator.material = deactivatedM;
            }
        }
    }

    public bool IsPressed()
    {
        return pressed;
    }
}
