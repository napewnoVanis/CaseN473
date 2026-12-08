using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyObject : MonoBehaviour
{
    [SerializeField] string Tag;
    private void OnCollisionEnter(Collision other) {
        if(other.transform.tag == Tag)
        {
            Destroy(other.gameObject);
        }
    }
}
