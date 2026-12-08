using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class Controller : MonoBehaviour
{
    [SerializeField] Transform orientation;
    [SerializeField] Animator animator;
    [SerializeField] AudioSource walk;
    [SerializeField] AudioSource jump;

    [Header("Looking")]
    Camera cam;
    public float MouseSensX = 100f;
    public float MouseSensY = 100f;
    float xRotation, yRotation;

    [Header("Movement")]
    public float moveSpeed = 50f;
    public float GroundForce = 5f;
    [SerializeField] LayerMask GroundMask;
    public float SlopeAngle = 80;
    public float slopeModifier = 165;

    [Header("Jumping")]
    public float JumpForce = 10f;
    public float JumpCooldown = 0.25f;
    public float airForce = 0.3f;

    [Header("Crounching")]
    public bool enabledCrounch= false;
    public float crounchSpeed;
    public float crounchScale;
    private float startscale;

    [Header("Binds")]
    public KeyCode crounchKey = KeyCode.LeftShift;
    bool JumpReady = true;
    float height = 2f;

    bool grounded;
    float InputH, InputV;
    Rigidbody rb;
    Vector3 Direction;
    float sms;
    CameraSwitch cs;
    PickUp pu;
    RaycastHit slopeHit;
    float sens = 1f;
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible= false;
        rb = GetComponent<Rigidbody>();
        startscale = transform.localScale.y;
        sms = moveSpeed;
        cam = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();
        cs = cam.GetComponent<CameraSwitch>();
        pu=GetComponent<PickUp>();
    }
    void Update()
    {
        if(enabledCrounch) Crounch(); // було вирізано через ненадібність
        if(Input.GetKey(Binds.Jump) && JumpReady && grounded)
        {
            JumpReady = false;
            Jump();
            Invoke("JumpCD", JumpCooldown);
        }
        if(!Pause.OnPause() && grounded && (InputH != 0f || InputV !=0f)) {if(!walk.isPlaying) walk.Play();}
        else walk.Stop();
    }
    void FixedUpdate() 
    {
        Move();
        GroundOP();
    }

    void Dim2D()
    {
        if(cs.GetSwitch()) 
        {
            cam.transform.rotation = Quaternion.Euler(0, 0, 0);
            string side = cs.GetSide();
            switch(side)
            {
                case "R":
                    if(InputH>0) orientation.transform.rotation = Quaternion.Euler(0, 0, 0);
                    else if (InputH<0) orientation.transform.rotation = Quaternion.Euler(0, 180, 0);
                    Direction = Vector3.forward * InputH ;
                break;
                case "L":
                    if(InputH>0) orientation.transform.rotation = Quaternion.Euler(0, 180, 0);
                    else if (InputH<0) orientation.transform.rotation = Quaternion.Euler(0, 0, 0);
                    Direction = Vector3.back * InputH ;
                break;
                case "F":
                    if(InputH>0) orientation.transform.rotation = Quaternion.Euler(0, -90, 0);
                    else if (InputH<0) orientation.transform.rotation = Quaternion.Euler(0, 90, 0);
                    Direction = Vector3.left * InputH;
                break;
                case "B":
                    if(InputH>0) orientation.transform.rotation = Quaternion.Euler(0, 90, 0);
                    else if (InputH<0) orientation.transform.rotation = Quaternion.Euler(0, -90, 0);
                    Direction = Vector3.right * InputH;
                break;
                case "T":
                    if(InputH>0) 
                    {
                        orientation.transform.rotation = Quaternion.Euler(0, 90, 0);
                        if (InputV>0) orientation.transform.rotation = Quaternion.Euler(0, 45, 0);
                        else if (InputV<0) orientation.transform.rotation = Quaternion.Euler(0, 135, 0);
                    }
                    else if (InputH<0)
                    { 
                        orientation.transform.rotation = Quaternion.Euler(0, -90, 0);
                        if (InputV>0) orientation.transform.rotation = Quaternion.Euler(0, -45, 0);
                        else if (InputV<0) orientation.transform.rotation = Quaternion.Euler(0, -135, 0);
                    }
                    else if (InputV>0) orientation.transform.rotation = Quaternion.Euler(0, 0, 0);
                    else if (InputV<0) orientation.transform.rotation = Quaternion.Euler(0, 180, 0);
                    Direction = Vector3.right * InputH + Vector3.forward*InputV;
                break;
            }
        } 
        else 
        {
            Looking();
        }        
    }
    void Looking()
    {
        float X = Input.GetAxis("Mouse X") * MouseSensX * sens * Time.deltaTime;
        float Y = Input.GetAxis("Mouse Y") * MouseSensY * sens * Time.deltaTime;
        yRotation += X;
        xRotation -= Y;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        cam.transform.rotation = Quaternion.Euler(xRotation, yRotation, 0);
        orientation.transform.rotation = Quaternion.Euler(0, yRotation, 0);
    }
    public void SetXYRotation(float[] arr)
    {
        xRotation = arr[0];
        yRotation = arr[1];
    }
    public float[] GetXYRotation()
    {
        float[] arr = new float[]{xRotation, yRotation};
        return arr;
    }
    void GroundOP()
    {
        if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit h, height *0.5f +0.2f, GroundMask))
        {
            if (h.transform.GetComponent<PlaneWallSwitch>() && !cs.GetSwitch()) grounded = false;
            else if (h.transform.GetComponent<Cube2D>() && cs.GetSwitch() && cs.GetSide() == h.transform.GetComponent<Cube2D>().Getobjside()) grounded = false;
            else if (h.transform.GetComponent<PlaneWallSwitch>() && cs.GetSwitch() && cs.GetSide() != h.transform.GetComponent<PlaneWallSwitch>().Getobjside()) grounded = false;
            else if (h.transform.gameObject.layer == 7 && pu.IsPicked()) grounded = false;              
            else grounded = true;
        }
        else grounded=false;
        if(grounded) rb.drag = GroundForce;
        else rb.drag = 0f;
    }
    void Move()
    {
        if(Input.GetKey(Binds.Up)) InputV = 1f;
        else if(Input.GetKey(Binds.Down)) InputV = -1f;
        else InputV = 0f;
        if(Input.GetKey(Binds.Right)) InputH = 1f;
        else if(Input.GetKey(Binds.Left)) InputH = -1f;
        else InputH = 0f;
        Direction = orientation.forward * InputV + orientation.right * InputH;
        Dim2D();
        animator.SetFloat("Speed", Vector3.ClampMagnitude(Direction, 1).magnitude);
        if (IsOnSlope())
        {
            rb.AddForce(SlopeDirection() * moveSpeed * 20f, ForceMode.Force);
            if (rb.velocity.y > 0) rb.AddForce(-slopeHit.normal * slopeModifier, ForceMode.Force);
            if (rb.velocity.magnitude > moveSpeed) rb.velocity = rb.velocity.normalized * moveSpeed;
            if (InputH == 0 && InputV == 0)
            {
                rb.useGravity = false;
                rb.velocity = Vector3.zero;
            }
            else rb.useGravity = true;
        }
        else rb.useGravity = true;
        if(grounded)
            rb.AddForce(Direction.normalized * moveSpeed *  10f , ForceMode.Force);
        else
            rb.AddForce(Direction.normalized * moveSpeed * 10f * airForce, ForceMode.Force);
        Vector3 Vel = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
        if(Vel.magnitude > moveSpeed)
        {
            Vector3 LimVel = Vel.normalized * moveSpeed;
            rb.velocity = new Vector3(LimVel.x, rb.velocity.y, LimVel.z);
        }
    }

    void Jump()
    {
        jump.Play();
        rb.velocity =new Vector3(rb.velocity.x, 0f, rb.velocity.z);
        rb.AddForce(transform.up * JumpForce, ForceMode.Impulse);
    }
    void JumpCD()
    {
        JumpReady = true;
    }

    void Crounch()
    {
        if (Input.GetKeyDown(crounchKey))
        {
            JumpReady = false;
            transform.localScale = new Vector3(transform.localScale.x, crounchScale, transform.localScale.z);
            rb.AddForce(Vector3.down* 5f, ForceMode.Impulse);
            moveSpeed = crounchSpeed;
        }
        if (Input.GetKeyUp(crounchKey))
        {
            transform.localScale = new Vector3(transform.localScale.x, startscale, transform.localScale.z);
            moveSpeed = sms;
            JumpReady = true;
        }
    }
    bool IsOnSlope()
    {
        if(Physics.Raycast(transform.position, Vector3.down, out slopeHit, startscale* 0.5f + 1f))
        {
            //Debug.DrawRay(transform.position, Vector3.down, Color.red, 5.0f);
            float angle = Vector3.Angle(Vector3.up, slopeHit.normal);
            return angle < SlopeAngle && angle != 0;
        }
        return false;
    }
    Vector3 SlopeDirection()
    {
        return Vector3.ProjectOnPlane(Direction, slopeHit.normal).normalized;
    }
    public void SetSensitivity(float sensitivity)
    {
        sens = sensitivity;
    }
}
