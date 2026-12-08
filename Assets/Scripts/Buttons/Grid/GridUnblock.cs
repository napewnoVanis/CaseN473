using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridUnblock : MonoBehaviour
{
    [SerializeField] Grid grid;
    private void OnTriggerEnter(Collider other) 
    {
        if(other.transform.tag=="Player")
        {
            grid.UnBlock();
        }
    }
}
