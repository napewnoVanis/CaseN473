using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardDoor : MonoBehaviour
{
    [SerializeField] UseItemColor color;
    Animator animator;
    public bool open;
    private void Start() {
        animator = GetComponent<Animator>();
    }
    private void Update() {
        animator.SetBool("Open", open);
    }
    public UseItemColor GetColor()
    {
        return color;
    }
}
