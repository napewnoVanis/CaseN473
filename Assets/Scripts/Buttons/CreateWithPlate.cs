using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CreateWithPlate : MonoBehaviour
{
    [SerializeField] private List<ButtonPlate> plates = new List<ButtonPlate>();
    [SerializeField] GameObject  Object;
    [SerializeField] Vector3 position;
    bool[] pressed;
    bool created = false;
    void Start()
    {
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
        if(pressed.All(x=>x) && !created)
        {
            Instantiate(Object, position, new Quaternion(0,0,0,0));
            created = true;
        }
    }
    public void Create()
    {
        Instantiate(Object, position, new Quaternion(0,0,0,0));
    }
}
