using UnityEngine;

public class ShootGun : MonoBehaviour
{
    public Transform firePoint;
    public GameObject flash;
    
    public ParticleSystem shootParticle;
    public float range = 100f;
    public float bulletRadius = 0.2f;
    public LayerMask shootable;

    

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Mouse0))
        {
            Shoot();
            
            shootParticle.Play();
            if(shootParticle.isPlaying)
            {
                flash.SetActive(true);
            }
        }
        if(shootParticle.isStopped)
        {
            flash.SetActive(false);
        }
    }

    void Shoot()
    {
        Camera cam = Camera.main;
        Ray ray = new Ray(cam.transform.position, cam.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, range, shootable))
        {
            if(hit.collider.CompareTag("Enemy"))
            {
                hit.collider.GetComponent<EnemyController>().TakeDamage(1);
                Debug.Log(hit.collider.GetComponent<EnemyController>().health);
            }
        }
    }

    void OnDrawGizmos()
    {
        Camera cam = Camera.main;
        Gizmos.color = Color.red;
        Gizmos.DrawRay(cam.transform.position, cam.transform.forward * 100f);
    }

}
