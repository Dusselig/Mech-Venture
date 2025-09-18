using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.AI;

public class EnemyPathfinding : MonoBehaviour
{
    
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField] private Transform pointC;
    
    private bool _canmove;
    
    private float _distanceToA;
    private float _distanceToB;
    private float _distanceToC;
    
    private NavMeshAgent _agent;
    
    void Start()
    {
        _agent = GetComponent<NavMeshAgent>();
        _canmove = true;
        _agent.isStopped = false;
        _agent.autoRepath = true;
        _agent.updateRotation = true;
    }

    void Update()
    {
        if (_canmove)
        {
            DetectPointDistance();
            MoveToDestination();
            _canmove = false;
            
            
        }
        
        if (Mathf.Approximately(_agent.remainingDistance, Mathf.Abs(0)))
        {
            _canmove = true;
        }
        
    }
    private void DetectPointDistance()
    {
        _distanceToA = Vector3.Distance(_agent.transform.position, pointA.position);
        _distanceToB = Vector3.Distance(_agent.transform.position, pointB.position);
        _distanceToC = Vector3.Distance(_agent.transform.position, pointC.position);

    }
    
    private void MoveToDestination()
    {
        if (_distanceToA < _distanceToB && _distanceToA < _distanceToC)
        {
            //_agent.SetDestination(pointB.position);
            _agent.destination = pointB.position;
            
        }
        else if (_distanceToB < _distanceToA && _distanceToB < _distanceToC)
        {
            //_agent.SetDestination(pointC.position);
            _agent.destination = pointC.position;
        }
        else if (_distanceToC < _distanceToB && _distanceToC < _distanceToA)
        {
            //_agent.SetDestination(pointA.position);
            _agent.destination = pointA.position;
        }
        
    }
}
