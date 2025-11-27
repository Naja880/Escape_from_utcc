using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    private Animator animetor;
   private NavMeshAgent agent;

    public Transform target;
    public Transform[] waypoint;

    public int currentWaypointIndex = 0;

    public float stoppingDistance;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animetor = GetComponent<Animator>();
    }
    
    void SetWaypoint()
    {
        currentWaypointIndex = currentWaypointIndex + 1;
        if (currentWaypointIndex >= waypoint.Length)
        {
            currentWaypointIndex = 0;
        }
        agent.SetDestination(waypoint[currentWaypointIndex].position);
    }
    void Update()
    {
        if (agent.remainingDistance > stoppingDistance)
        {
            animetor.SetFloat("Vert", 1.0f);
            animetor.SetFloat("State", 2.5f);
            
        }
        else
        {
            animetor.SetFloat("Vert", 0.0f);
            animetor.SetFloat("State", 0.0f);
            SetWaypoint();
           
        }
        
        
    }
}
