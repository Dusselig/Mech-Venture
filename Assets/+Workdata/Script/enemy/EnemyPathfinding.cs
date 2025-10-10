using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.AI;

public class EnemyPathfinding : MonoBehaviour
{
    
    [SerializeField] private List<Transform> points;
    [SerializeField] private int currentPointIndex;
    private bool _canmove;
    
    private NavMeshAgent _agent;
    
    
    void Start()
    {
        _agent = GetComponent<NavMeshAgent>();
        _canmove = true;
    }

    void Update()
    {
        if (_canmove)
        {
            _agent.isStopped = false;
            Pathing();
        }

        if (!_canmove)
        {
            _agent.isStopped = true;
        }
    }

    public void CanMove()
    {
        _canmove = true;
    }

    public void CantMove()
    {
        _canmove = false;
    }

    private void Pathing()
    {
        if (points.Count == 0)
        {
            return;
        }
        float distanceToPoint = Vector3.Distance(points[currentPointIndex].position, transform.position);

        if (distanceToPoint <= 3f)
        {
            currentPointIndex = (currentPointIndex + 1) % points.Count;
        }
        
        _agent.SetDestination(points[currentPointIndex].position);
    }
    
}
