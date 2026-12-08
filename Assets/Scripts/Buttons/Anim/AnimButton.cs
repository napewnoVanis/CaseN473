using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class AnimButton : MonoBehaviour
{
    [SerializeField] Material deactivatedM;
    public Animator animator;
    public int imax;
    int i=-1;
    public void Move()
    {
        SwitchMaterial();
        if(++i > imax) i = 0;
        animator.SetInteger("I", i);
        Invoke("SwitchMaterial", 1f);
        Debug.Log(i);
        Debug.Log(animator.GetInteger("I"));
    }
    void SwitchMaterial()
    {
        (GetComponent<MeshRenderer>().material, deactivatedM) = (deactivatedM, GetComponent<MeshRenderer>().material);
        if (gameObject.layer == 12) gameObject.layer=13;
        else gameObject.layer=12;
    }
    public int GetI()
    {
        return i;
    }
    public void SetI(int i)
    {
        this.i = i;
    }
}
