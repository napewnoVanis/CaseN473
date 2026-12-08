using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class FDoor : MonoBehaviour
{
    [SerializeField] private List<FuseSlot> fuses = new List<FuseSlot>();
    Animator animator;
    bool[] active;
    void Start()
    {
        animator=GetComponent<Animator>();
        active = new bool[fuses.Count];
    }

    void Update()
    {
        for(int i=0; i < fuses.Count; i++)
        {
            active[i] = fuses[i].IsActive();
        }
        animator.SetBool("Open", active.All(x=>x)); 
    }
}
