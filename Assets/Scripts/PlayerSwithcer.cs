using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSwithcer : MonoBehaviour
{
  [SerializeField] GameObject mesh; 
  Transform[] meshchild;
    private void Start() 
    {
        mesh.layer = 14;
        meshchild = mesh.GetComponentsInChildren<Transform>();
        foreach(var child in  meshchild)
        {
           child.gameObject.layer=14;
        }
    }
    void OnTriggerEnter(Collider other) 
    {
        if (other.gameObject.GetComponent<Cube2D>())
        {  
          mesh.layer = 10;
          foreach(var child in  meshchild)
        {
           child.gameObject.layer=10;
        }
        }
    }
    void OnTriggerExit(Collider other) 
    {
        if (other.gameObject.GetComponent<Cube2D>())
        {  
          mesh.layer = 14;
          foreach(var child in  meshchild)
          {
           child.gameObject.layer=14;
          }
        }
          
    }
    private void OnTriggerStay(Collider other) {
      if (other.gameObject.GetComponent<Cube2D>())
        {  
          mesh.layer = 10;
          foreach(var child in  meshchild)
        {
           child.gameObject.layer=10;
        }
        }
    }
}
