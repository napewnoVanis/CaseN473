using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lever : MonoBehaviour
{
    [SerializeField] Animator otheranim;
    [SerializeField]MeshRenderer child;
    Animator animator;
    public bool ready = true;
    bool activated = false;
    void Start()
    {
        animator =  GetComponent<Animator>();
    }

    void Update()
    {
        child.enabled = ready;
    }
    public void Move()
    {
        if(ready)
        {
            activated = !activated;
            animator.SetBool("Activated", activated);
            if(otheranim) Animation();
        }
    }
    void Animation()
    {
        otheranim.SetBool("Activated", activated);
    }
    public bool IsActivated()
    {
        return activated;
    }
}
