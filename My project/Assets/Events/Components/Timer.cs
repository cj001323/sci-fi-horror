using UnityEngine;
using UnityEngine.Events;



public class Timer : MonoBehaviour
{

    [Tooltip("The current time on the timer. If the timer has time, it'll count down. \n")]
    [SerializeField] [Range(0, 600)] private float time; //In seconds
    private bool is_paused = false;
    private bool has_finished = false;


    public UnityEvent TimerFinished;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Start the timer if the use set time in the inspector
        if (time > 0)
            StartTimer(time);
    }

    // Update is called once per frame
    void Update()
    {
        //Stop logic since the timer is paused or finished
        if (is_paused || has_finished)
            return;

        //Countdown until we stop.
        if (time > 0)
            time -= Time.deltaTime;
        else
            StopTimer();
    }

    public float GetTime()
    {
        return time;
    }

    public bool IsFinished()
    {
        return has_finished;
    }

    public void SetPause(bool pause)
    {
        is_paused = pause;
    }

    public bool GetPause()
    {
        return is_paused;
    }

    //Starts the timer by setting it to time t
    //Acts as a setter for time
    public void StartTimer(float t)
    {
        time = t;
        is_paused = false;
        has_finished = false;
    }

    //Stops timer by setting it to zero
    public void StopTimer()
    {
        TimerFinished.Invoke();
        time = 0;
        has_finished = true;
    }

}
