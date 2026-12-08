using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridBlockBlock : MonoBehaviour
{
    [SerializeField] Grid grid;
    private void OnCollisionEnter(Collision other) 
    {
        if(other.transform.tag=="Player")
        {
            grid.Block();
        }
    }
}
