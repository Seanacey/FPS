using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    private GameObject player;
    NavMeshAgent agent;
    public bool aiToggle;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Player");
        agent = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {
        if(player != null && !aiToggle)
        {
            agent.SetDestination(player.transform.position);
        }

        if(Input.GetKeyDown(KeyCode.P))
        {
            aiToggle = !aiToggle;
        }

        transform.LookAt(player.transform.position);
    }
}
