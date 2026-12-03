using UnityEditorInternal;
using UnityEngine;

public class StateMachine : MonoBehaviour
{
    //The current state the state machine is running
    private State current_state;

    //An array of all the states the state machine can be
    public State[] states;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Set the starting state to idle
        current_state = states[0];

        //Run the Enter() of the starting state
        current_state.Enter(this);
    }

    // Update is called once per frame
    void Update()
    {
        current_state.StateUpdate(this);
    }

    void FixedUpdate()
    {
        current_state.StateFixedUpdate(this);
    }

    public void TransitionToState(State new_state)
    {
        //Exit the old state
        current_state.Exit(this);

        //Change to the new state
        current_state = new_state;

        //Enter the new state
        current_state.Enter(this);

    }
}
