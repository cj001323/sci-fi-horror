using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;
using static UnityEngine.InputManagerEntry;

public class PlayerMovement : MonoBehaviour
{
    //Inputs
  /*  private InputAction move_action;
    private InputAction jump_action;*/


    //Compponents
    private Rigidbody rb;

    //Movement
    public float speed = 5.0f;
    private Vector3 direction = Vector3.zero;
    private Vector3 velocity = Vector3.zero;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        /*// Find Inputs
        move_action = InputSystem.actions.FindAction("Move");
        jump_action = InputSystem.actions.FindAction("Jump");*/

        //Get Component
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        /*//Read Inputs
        direction.x = move_action.ReadValue<Vector2>().x;
        direction.z = move_action.ReadValue<Vector2>().y;*/

              

        //Construct the velocity vector
        velocity = direction * speed;
        
        velocity *= Time.fixedDeltaTime;
        //Move
        rb.MovePosition(rb.position + velocity);
    }

    private void OnDrawGizmos()
    {
    //    Gizmos.color = Color.green;
    //    Gizmos.DrawLine(transform.position, transform.position + direction * 2);
    }

    public void ReadMoveInput(InputAction.CallbackContext context)
    {
        direction.x = context.ReadValue<Vector2>().x;
        direction.z = context.ReadValue<Vector2>().y;
    }
}
