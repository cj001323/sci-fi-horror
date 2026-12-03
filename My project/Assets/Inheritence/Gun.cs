using UnityEngine;
using UnityEngine.InputSystem;

public abstract class Gun : MonoBehaviour
{
    public GameObject projectile;
    public Camera cam;
    public Transform shoot_point;
    public float range = 25; //In meters

    public float time_between_shots = 0.5f; //In Seconds

    Timer shoot_timer;
    InputAction shoot_action;



    void Start()
    {
        //Get components
        shoot_timer = GetComponent<Timer>();

        //Get input action
        shoot_action = InputSystem.actions.FindAction("Attack");
    }

    // Update is called once per frame
    void Update()
    {
        if(is_automatic())
        {
            Shoot();
        }
    }


    //Function to be overriden by children scripts
    protected abstract void Shoot();

    protected bool is_automatic()
    {
        if (shoot_action.IsPressed() && shoot_timer.IsFinished())
        {
            shoot_timer.StartTimer(time_between_shots);
            return true;
        }

        else
        {
            return false;
        }
    }


    protected bool is_manual()
    {
        if (shoot_action.WasPressedThisFrame() && shoot_timer.IsFinished())
        {
            shoot_timer.StartTimer(time_between_shots);
            return true;
        }

        else
        {
            return false;
        }
    }
}