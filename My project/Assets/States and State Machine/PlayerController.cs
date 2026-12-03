using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerController : MonoBehaviour
{
    //Input 
    private InputAction move_action;
    private InputAction jump_action;

    //Components
    [HideInInspector] public CharacterController controller;
    //[HideInInspector] public MeshRenderer rend;

    //Movement 
    public float speed = 5f;
    [HideInInspector] public Vector2 direction = Vector2.zero;
    [HideInInspector] public Vector2 xz_velocity = Vector2.zero;
    [HideInInspector] public float y_velocity = 0;
    [HideInInspector] public Vector3 velocity = Vector3.zero;

    //Forces
    public float jump_impulse = 10f;

        //Accelerations
    public float acceleration = 30f;
    public float friction = 25f;
    public float gravity = 9.01f;

    //Jumping
    [HideInInspector] public bool jump = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected void Start()
    {
        //inputs 
        move_action = InputSystem.actions.FindAction("Move");
        jump_action = InputSystem.actions.FindAction("Jump");

        //Get Components
        controller = GetComponent<CharacterController>();
        //rend = GetComponent<MeshRenderer>();
        
    }

    // Update is called once per frame
    protected void Update()
    {
        //Read inputs
        direction = move_action.ReadValue<Vector2>();
        jump = jump_action.IsPressed();
        
    }
}
