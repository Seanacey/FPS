using UnityEngine;
using UnityEngine.UI;

public class ShootGun : MonoBehaviour
{
    public Transform firePoint;
    public GameObject flash;
    public PointManager pointManager;
    public Image hitmarker;
    public Image headshotMarker;
    public bool bodyHit;
    public bool headshot;
    public ParticleSystem shootParticle;
    public float range = 100f;
    public float bulletRadius = 0.2f;
    public LayerMask shootable;
    public float fadeTime = 2f;

    void Update()
    {
        Color c = hitmarker.color;
        Color co = headshotMarker.color;

        if(bodyHit)
        {
            c.a = 1;
            hitmarker.color = c;
            bodyHit = false;
        }

        if(headshot)
        {
            co.a = 1;
            headshotMarker.color = co;
            headshot = false;
        }

        if(c.a > 0)
        {
            c.a -= fadeTime * Time.deltaTime;
            hitmarker.color = c;
        }

        if(co.a > 0)
        {
            co.a -= fadeTime * Time.deltaTime;
            headshotMarker.color = co;
        }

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
            if(hit.collider.CompareTag("Head"))
            {
                hit.collider.GetComponent<Headshot>().enemy.TakeDamage(2);
                pointManager.AddPoints(2);
                headshot = true;
            }

            if(hit.collider.CompareTag("Enemy"))
            {
                hit.collider.GetComponent<EnemyController>().TakeDamage(1);
                pointManager.AddPoints(1);
                bodyHit = true;
            }
        }
    }

    //void OnDrawGizmos()
    //{
    //    Camera cam = Camera.main;
     //   Gizmos.color = Color.red;
     //   Gizmos.DrawRay(cam.transform.position, cam.transform.forward * 100f);
   // }

}
