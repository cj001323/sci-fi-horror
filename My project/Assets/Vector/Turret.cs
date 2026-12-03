using Unity.Hierarchy;
using UnityEngine;

public class Turret : MonoBehaviour
{
    //Shooting
    public GameObject target;
    public GameObject bullet;
    public float rate_of_fire = 0.2f;
    private float shoot_timer = 0;

    private Vector3 dir_to_target = Vector3.zero;

    public float spread = 5f; //in degrees

    public float view_angle = 25;

    private float dot_needed_to_see;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Compute the dot needed to "see" the target
        //Calcylate once since Cos() is an expensive function
        dot_needed_to_see = Mathf.Cos(view_angle / 2 * Mathf.Deg2Rad);
    }

    // Update is called once per frame
    void Update()
    {

        
        //chek if timer has run out
        if (shoot_timer > 0)
        {
            shoot_timer -= Time.deltaTime; //subtract delta time from it
        }

        else //spawns bullets if timer has run out
        {
            dir_to_target = (target.transform.position - transform.position).normalized;
            if (TargetInView() == true)
            {
                //Spawn bullet & reset timer
                shoot_timer = rate_of_fire;

                //Create a bullet
                GameObject new_bullet = Instantiate(bullet);

                //Move the bullet to the turret's position
                new_bullet.transform.position = transform.position;

                //Gets the direction for the bullet to travel toward
               
                Vector3 axis = Vector3.Cross(dir_to_target, Vector3.up);
                Vector3 spread_dir = Quaternion.AngleAxis(Random.Range(0, spread), axis) * dir_to_target;
                Vector3 final_dir = Quaternion.AngleAxis(Random.Range(0, 360), dir_to_target) * spread_dir;

                //Pass the bullet_dir to the new bullet that was just created
                new_bullet.GetComponent<Bullet>().SetVelocity(final_dir);
            }
        }
    }

    private bool TargetInView()
    {
        // Compare the flat_dir_to_target and transform.forward and get the dot product.
        // Then see if it is greater than the dot_needed_to_see
        Vector3 flat_dir_to_target = new Vector3(dir_to_target.x, 0, dir_to_target.z).normalized;
        if(Vector3.Dot(flat_dir_to_target, transform.forward) > dot_needed_to_see)
        {
            return true;
        }

        else 
        { 
            return false; 
        }
    }
    private void OnDrawGizmos()
    {
        // draw a line representing the bullets direction
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + dir_to_target * 2);

        #region Bullet Spread Cone

        /* Gizmos.color = Color.green;
         Gizmos.DrawLine(transform.position, transform.position + Vector3.up * 2);

         Gizmos.color = Color.cyan;
         Vector3 axis = Vector3.Cross(bullet_dir, Vector3.up);
         Gizmos.DrawLine(transform.position, transform.position + axis * 2);

         Gizmos.color = Color.yellow;
         Vector3 spread_dir = Quaternion.AngleAxis(spread, axis) * bullet_dir;
         Gizmos.DrawLine(transform.position, transform.position + spread_dir * 2);


         // Show the cone of possible directions for the bullet to travel in.
         Gizmos.color = Color.magenta;
         Vector3 final_dir;
         for (int i = 1; i <= 90; i++)
         {
             final_dir = Quaternion.AngleAxis(4f * i, bullet_dir) * spread_dir;
             Gizmos.DrawLine(transform.position, transform.position + final_dir * 2);
         }*/

        #endregion

        #region  Vision Cone

        Gizmos.color = Color.blue;
        Gizmos.DrawLine(transform.position, transform.position + transform.forward * 2);


        float half_angle = view_angle / 2;

        Vector3 right = Quaternion.AngleAxis(half_angle, Vector3.up) * transform.forward;
        Vector3 left = Quaternion.AngleAxis(-half_angle, Vector3.up) * transform.forward;

        Gizmos.color = Color.magenta;
        Gizmos.DrawLine(transform.position, transform.position + right * 10);
        Gizmos.DrawLine(transform.position, transform.position + left * 10);

        Vector3 flat_dir_to_target = new Vector3(dir_to_target.x, 0, dir_to_target.z).normalized;
        Gizmos.color = Color.orange;
        Gizmos.DrawLine(transform.position, transform.position + flat_dir_to_target * 2);

        #endregion
    }


}
