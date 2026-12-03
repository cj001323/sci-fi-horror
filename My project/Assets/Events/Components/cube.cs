using UnityEngine;

public class cube : MonoBehaviour
{

    private MeshRenderer mesh_render;
    private Timer timer;
    private float color_time = 2f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        mesh_render = GetComponent<MeshRenderer>();
        timer = GetComponent<Timer>();

        timer.StartTimer(color_time);
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Z))
        {
            timer.SetPause(true);
        }
        if(Input.GetKeyDown(KeyCode.X))
        {
            timer.SetPause(false);
        }

        /*if(timer.IsFinished())
        {
            ChangeColor();
            timer.StartTimer(color_time);
        }*/


    }

    public void ChangeColor()
    {        float r = Random.Range(0f, 1f);
        float b = Random.Range(0f, 1f);
        float g = Random.Range(0f, 1f);
        mesh_render.material.color = new Color(r, g, b);
    }
}
