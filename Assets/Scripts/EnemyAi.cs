using UnityEngine;
using UnityEngine.AI;

public class EnemyAi : MonoBehaviour {

    public Transform player;
    private NavMeshAgent navMeshAgent;
    public Vector3 enemyStartPosition = new Vector3(7f, 1.1f, 7f);
    void Start() {
        transform.position = enemyStartPosition;
        navMeshAgent = GetComponent<NavMeshAgent>();
    }
    void Update() {
        if (player != null) {
            navMeshAgent.SetDestination(player.position);
        }
    }
}
