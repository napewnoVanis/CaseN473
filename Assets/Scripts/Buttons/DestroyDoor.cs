using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyDoor : MonoBehaviour
{
    [SerializeField] string Tag;
    Animator  animator;
    LeverDoor leverDoor;
    private void Start() 
    {
        animator=GetComponent<Animator>();
        leverDoor = GetComponent<LeverDoor>();
    }

    // Update is called once per frame
    void Update()
    {
        if(GameObject.FindGameObjectWithTag(Tag) == null)
        {
            leverDoor.Stop();
            animator.SetBool("Open", true);
        }
    }
}
