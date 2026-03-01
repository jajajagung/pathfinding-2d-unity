using UnityEngine;
using UnityEngine.AI;

public class enemychasing : MonoBehaviour
{
    [SerializeField] Transform target; // player
    NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        // WAJIB untuk 2D
        agent.updateRotation = false;
        agent.updateUpAxis = false;
    }

    void Update()
    {
        // enemy selalu menuju player
        agent.SetDestination(target.position);
    }
}