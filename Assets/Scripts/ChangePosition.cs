using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangePosition : MonoBehaviour
{
    [SerializeField] GameObject obj;
    public float x, y, z;
    public float size;
    private void OnTriggerEnter(Collider other) 
    {
        if (other.tag == "Player")
        {
            obj.transform.position = new Vector3(x,y,z);
            obj.GetComponent<Camera>().orthographicSize = size;
            obj.gameObject.GetComponentInChildren<Camera2D>().GetCamera().orthographicSize = size;
        }
    }
}
