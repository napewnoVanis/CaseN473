using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LiftButton : MonoBehaviour
{
    [SerializeField] Material deactivatedM;
    [SerializeField] Animator lift;
    [SerializeField] Vector3 position;
    public void Move()
    {
        bool b = lift.GetBool("OnTop");
        Debug.Log(b);
        SwitchMaterial();
        lift.SetBool("OnTop", !b);
        Invoke("SwitchMaterial", 3f);
    }
    void SwitchMaterial()
    {
        (GetComponent<MeshRenderer>().material, deactivatedM) = (deactivatedM, GetComponent<MeshRenderer>().material);
        if (gameObject.layer == 12) gameObject.layer=13;
        else gameObject.layer=12;
    }
}
