using UnityEngine;

public class FirstPersonControllerState : State
{
    protected FirstPersonController fp_controller;
    void Start()
    {
        fp_controller = GameObject.Find("Player").GetComponent<FirstPersonController>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
