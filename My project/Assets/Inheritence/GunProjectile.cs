using UnityEngine;

public class GunProjectile : Gun
{
    
    // Update is called once per frame
    void Update()
    {
        if(is_manual())
        {
            Shoot();
        }    
    }

    protected override void Shoot()
    {
        //Spawn the projectile
        GameObject new_projectile = Instantiate(projectile);
        new_projectile.transform.position = shoot_point.position;

        Ray ray = new Ray(cam.transform.position, cam.transform.forward * range);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            //Find the direction and set velocity of the projectile
            Vector3 dir = (hit.point - shoot_point.position).normalized;
            new_projectile.GetComponent<Bullet>().SetVelocity(dir);
        }
        else 
        {
            //If we don't hit something, make the bullet travel in teh direction the player is looking
            new_projectile.GetComponent<Bullet>().SetVelocity(cam.transform.forward);

        }
    }
}
