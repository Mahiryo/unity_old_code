using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Moviment_Player : MonoBehaviour
{
    public GameObject player;
    public GameObject Sphere_Cam_Limiter;
    //-----------------------------------------------------------------\\
    public Transform player_Body;
    public Transform player_Sphere;
    public Transform player_Camera_Third;
    public Transform player_Camera_First;
    public Transform player_Orbit;
    public Transform player_Pivot;
    //public Transform player_Interact;
    //-----------------------------------------------------------------\\
    float Mv_Speed;
    public float Rl_Speed;
    public float Rn_Speed;
    public float Cr_Speed;
    //-----------------------------------------------------------------\\
    public float mouse_Sensitivity;
    float mouse_Scroll;
    float current_X = 0f;
    float current_Y = 0f;
    float mouse_X;
    float mouse_Y;
    //-----------------------------------------------------------------\\
    public float Jm_Force;
    //-----------------------------------------------------------------\\
    public Rigidbody player_Rigidbody;
    //-----------------------------------------------------------------\\
    bool is_Crouching;
    bool is_Running;
    bool is_first;
    //-----------------------------------------------------------------\\
    Ray Cam_Ray;

    void Start()
    {
        is_first = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    void Update()
    {
        is_Crouching = Input.GetKey(KeyCode.LeftShift);
        is_Running = Input.GetKey(KeyCode.LeftControl);
        //-----------------------------------------------------------------\\
        player_Pivot.position = player_Body.position;
        player_Sphere.position = player_Body.position;
        //-----------------------------------------------------------------\\
        if (Input.GetMouseButton(0))
        {
            is_first = true;
        }
        else
        {
            is_first = false;
        }


            //-----------------------------------------------------------------\\
            //player_Interact.forward -= player_Orbit.forward;
            //player_Interact.position = player_Body.position - player_Orbit.forward * 0.5f;

            Camera_Basics();
        Moviment_Basics();
    }
    public void Camera_Basics()
    {
        mouse_Scroll -= Input.GetAxis("Mouse ScrollWheel") * 100f * Time.deltaTime;
        Sphere_Cam_Limiter.transform.localScale = new Vector3(mouse_Scroll, mouse_Scroll, mouse_Scroll);
        mouse_Scroll = Mathf.Clamp(mouse_Scroll, 0.5f, 5f);

        mouse_X = Input.GetAxis("Mouse X") * mouse_Sensitivity * 0.5f * Time.deltaTime;
        mouse_Y = Input.GetAxis("Mouse Y") * mouse_Sensitivity * 0.5f * Time.deltaTime;

        current_X += mouse_X;
        current_Y -= mouse_Y;
        current_Y = Mathf.Clamp(current_Y, -65f, 0f);
        Quaternion rotation_third = Quaternion.Euler(current_Y, current_X, 0f);

        player_Orbit.rotation = rotation_third;


            Cam_Ray = new Ray(player_Pivot.position, player_Orbit.forward * 1000f);
            Debug.DrawRay(player_Pivot.position, player_Orbit.forward * 1000f, Color.red);



            if (Physics.Raycast(Cam_Ray, out RaycastHit hit, 1000f))
            {
                player_Camera_Third.position = hit.point;
            }

            player_Camera_Third.LookAt(player_Pivot.position);
        

        //-----------------------------------------------------------------\\
    }
    public void Moviment_Basics()
    {
        Vector3 move = (new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical")));
        move = player_Orbit.TransformDirection(move);
        move = Mv_Speed * Time.deltaTime * move.normalized;
        
        

        
        //-----------------------------------------------------------------\\
        switch (is_Crouching)
        {
            case true:
                Mv_Speed = Rl_Speed / Cr_Speed;
                player_Body.transform.Translate(new Vector3(-move.x / Cr_Speed, 0f, -move.z / Cr_Speed));
                player_Body.localScale = new Vector3(0.75f, 0.35f, 0.75f);

                is_Running = false;
                break;
            case false:
                Mv_Speed = Rl_Speed;
                player_Body.localScale = new Vector3(0.75f, 0.75f, 0.75f);
                break;
        }
        switch (is_Running)
        {
            case true:
                Mv_Speed = Rl_Speed * Rn_Speed;
                player_Body.transform.Translate(new Vector3(-move.x, 0f, -move.z));
                is_Crouching = false;
                break;
            case false:
                Mv_Speed = Rl_Speed;
                break;
        }
        //-----------------------------------------------------------------\\
        if (is_Crouching == false && is_Running == false)
        {
            player_Body.transform.Translate(new Vector3(-move.x, 0f, -move.z));
        }
        //-----------------------------------------------------------------\\
        if (Input.GetKeyDown(KeyCode.Space) && player_Rigidbody.velocity.y == 0f)
        {
            player_Rigidbody.AddForce(Vector3.up * Jm_Force, ForceMode.Impulse);
        }
    }
}
