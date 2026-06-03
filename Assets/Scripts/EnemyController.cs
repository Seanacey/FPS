using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    private Transform player;
    NavMeshAgent agent;
    public bool aiToggle;
    private GameObject spawner;
    public GameObject hitParticle;
    public int health = 3;
    Window targetWindow;
    public bool isClimbing;
    private float repathInterval = 0.5f;
    private float repathTimer = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindWithTag("Player").transform;
        agent = GetComponent<NavMeshAgent>();
        spawner = GameObject.Find("SpawnPoints");
        EvaluatePathing();
    }

    // Update is called once per frame
    void Update()
    {
        repathTimer += Time.deltaTime;
        if (repathTimer >= repathInterval && !isClimbing)
        {
            repathTimer = 0f;
            EvaluatePathing();
        }


        if (targetWindow != null && !isClimbing)
        {
            float distToEntry = Vector3.Distance(transform.position, targetWindow.entryPoint.position);
            if (distToEntry < 2f)
            {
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

        isClimbing = false;

        EvaluatePathing();
    }

    void EvaluatePathing()
    {
        if (HasDirectPathToPlayer())
        {
            targetWindow = null;
            agent.SetDestination(player.position);
            return;
        }

        targetWindow = WindowManager.GetClosestWindow(transform.position);
        if (targetWindow != null)
        {
            agent.SetDestination(targetWindow.entryPoint.position);
        }
        else
        {
            agent.isStopped = false;
            agent.SetDestination(player.position);
        }
        
    }

    bool HasDirectPathToPlayer()
    {
        NavMeshPath path = new NavMeshPath();
        if(agent.CalculatePath(player.position, path))
        {
            return path.status == NavMeshPathStatus.PathComplete;
        }
        return false;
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
