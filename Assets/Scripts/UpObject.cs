using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpObject : MonoBehaviour
{
    [SerializeField]Transform obj;
    [SerializeField]float range=0.2f;
    bool collided=false;
    public void Up()
    {
        if(collided) obj.position = new Vector3(obj.position.x, transform.position.y + (transform.localScale.y/2) + range, obj.position.z);   
    }
    private void OnCollisionEnter(Collision other) 
    {
        if (other.transform == obj) collided = true;
    }
    private void OnCollisionExit(Collision other) 
    {
        if (other.transform == obj) collided = false;
    }
}
