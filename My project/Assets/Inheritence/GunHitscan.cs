using UnityEngine;

public class GunHitscan : Gun
{

    // Update is called once per frame
    void Update()
    {
        if (is_manual())
            Shoot();


    }

    protected override void Shoot() 
    {
        Ray ray = new Ray(cam.transform.position, cam.transform.forward * range);
        RaycastHit hit;
        if(Physics.Raycast(ray, out hit))
        {
            Debug.Log("Hit the object: " + hit.collider.gameObject.name);
        
        
            //So samage and otehr things too ,.;:?!|[{(COo._.oODPRK+T
        }
    }


  /*  private void OnDrawGizmos()
    {
        //Visualizing the raycast
        Gizmos.color = Color.beige;
        Gizmos.DrawRay(cam.transform.position, cam.transform.forward * range);
    }*/
}
