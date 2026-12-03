using UnityEngine;
public class PlayerControllerState : State
{
    protected PlayerController fp_controller;
    // Start is called once before the first execution of Update after the MonoBehaviour is createdvoid
    void Start()
    {
        //Find the player and then get its PlayerController component
        fp_controller = GameObject.Find("Player").GetComponent<PlayerController>();
    }

    // Update is called once per framevoid
    void Update()
    {
        
    }
}
 