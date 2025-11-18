using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    private GameObject player;
    NavMeshAgent agent;
    public bool aiToggle;
    private GameObject spawner;
    public GameObject hitParticle;
    public int health = 3;
    Window targetWindow;
    public bool isClimbing;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Player");
        agent = GetComponent<NavMeshAgent>();
        spawner = GameObject.Find("SpawnPoints");
        targetWindow = WindowManager.GetClosestWindow(transform.position);
        MoveToWindow();
    }

    // Update is called once per frame
    void Update()
    {
        if(targetWindow != null && !isClimbing)
        {
            float distToEntry = Vector3.Distance(transform.position, targetWindow.entryPoint.position);
            Debug.Log("Distance to entry: " + distToEntry);
            if (distToEntry < 2f)
            {
                Debug.Log("startclimb baby");
                StartCoroutine(ClimbThroughWindow());
            }
        }

        transform.LookAt(player.transform.position);

    }

    IEnumerator ClimbThroughWindow()
    {
        isClimbing = true;

        agent.isStopped = true;
        agent.enabled = false;
        yield return new WaitForSeconds(0.7f);

        transform.position = targetWindow.exitPoint.position;

        agent.enabled = true;

        agent.Warp(targetWindow.exitPoint.position);

        agent.isStopped = false;

        agent.SetDestination(player.transform.position);

        targetWindow = null;
        isClimbing = false;
    }

    void MoveToWindow()
    {
        agent.SetDestination(targetWindow.entryPoint.position);
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        if(health <= 0)
        {
            Destroy(gameObject);
            Instantiate(hitParticle, transform.position, transform.rotation);
            spawner.GetComponent<EnemySpawner>().EnemyDied();
        }
    }
}
