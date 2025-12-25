using UnityEngine;
using UnityEngine.AI;
using Game.Utils;

public class Enemy : MonoBehaviour
{
    [SerializeField] private State startingState;
    [SerializeField] private float DistanceMax = 7f;
    [SerializeField] private float DistanceMin = 3f;
    [SerializeField] private float TimerMax = 2f;

    private NavMeshAgent navMeshAgent;
    private State state;
    private float runningTime;
    private Vector3 runPosition;
    private Vector3 startingPosition;
    private enum State
    {
        Idle,
        Running,
        Attacking
    }

    private void Start()
    {
        startingPosition = transform.position;
    }

    private void Awake()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
        navMeshAgent.updateRotation = false;
        navMeshAgent.updateUpAxis = false;
        state = startingState;
    }

    private void Update()
    {
        switch (state)
        {
            default:
            case State.Idle:
                break;
            case State.Running:
                runningTime -= Time.deltaTime;
                if (runningTime < 0)
                {
                    Running();
                    runningTime = TimerMax;
                }
                break;
            case State.Attacking:
                break;
        }
            
    }

    private void Running()
    {
        runPosition = GetRunPosition();
        navMeshAgent.SetDestination(runPosition);
    }

    private Vector3 GetRunPosition()
    {
        return startingPosition + Utils.GetRandomDir() * UnityEngine.Random.Range(DistanceMin, DistanceMax);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Player player = collision.GetComponent<Player>();
            if (player != null)
            {
                int damageAmount = 2; 
                player.TakeDamage(damageAmount);
            }
        }
    }
}
