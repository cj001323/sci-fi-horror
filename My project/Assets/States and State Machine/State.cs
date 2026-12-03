using UnityEngine;

public class State : MonoBehaviour
{
    //State machine calls this when the state is first transitioned into
  public virtual void Enter(StateMachine state_machine)
    {

    }

    //State machine calls this when the state is transitioned out of
    public virtual void Exit(StateMachine state_machine)
    {

    }

    //Runs in the state machines Update() function
    public virtual void StateUpdate(StateMachine state_machine)
    {

    }

    //Runs in the state machines FixedUpdate() function
    public virtual void StateFixedUpdate(StateMachine state_machine)
    {

    }
}
