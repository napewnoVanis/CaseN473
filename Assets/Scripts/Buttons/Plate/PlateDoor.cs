using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PlateDoor : MonoBehaviour
{
    [SerializeField] private List<ButtonPlate> plates = new List<ButtonPlate>();
    Animator animator;
    bool[] pressed;
    void Start()
    {
        animator = GetComponent<Animator>();
        pressed = new bool[plates.Count];
        for(int i = 0; i < plates.Count; i++)
        {
            pressed[i]=false;
        }
    }
    void Update()
    {
        for(int i = 0; i < plates.Count; i++)
        {
            if(plates[i].IsPressed())
            {
                pressed[i]=true;
            }
            else pressed[i]=false;
        }
        animator.SetBool("Open", pressed.All(x=>x));
    }
}
