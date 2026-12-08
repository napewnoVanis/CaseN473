using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpPlayer : MonoBehaviour
{
    Transform player;
    float range=0.2f;
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }
    
    public void Up()
    {
        player.position = new Vector3(player.position.x, player.position.y + range, player.position.z);
    }
}
