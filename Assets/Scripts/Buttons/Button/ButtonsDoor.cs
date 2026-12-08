using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonsDoor : MonoBehaviour
{
    [SerializeField] private List<GameObject> buttons = new List<GameObject>();
    int i = 0;
    Animator animator;
    void Start()
    {
        animator = GetComponent<Animator>();
    }
    void Update() 
    {       
        if (i == buttons.Count)
        {
            OpenDoor();
        }
        else
        {
            for (int j = 0; j < buttons.Count; j++)
            {
                if (buttons[j].layer == 13)
                { 
                    i++;
                    buttons[j].layer = 0;
                }
            }
            animator.SetBool("Open", false);
        }
    }
    void OpenDoor()
    {
        animator.SetBool("Open", true);
    }
}
