using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

public class DetectPlayer : MonoBehaviour
{
    [SerializeField] private float rotationSpeed;
    
    [SerializeField]private LayerMask layerMaskToHit;
    [SerializeField]private LayerMask layerMaskToIgnore;
    private GameObject _player;
    private Transform _playerTransform;
    private Ray _ray;
    private int _rayDirection;
    private bool _isShooting;
    
    private bool _timerCoroutine;
    [SerializeField] private float _timer;
    [SerializeField] private float timeUntilEnemyShoots;
    void Awake()
    {
        _player = GameObject.FindGameObjectWithTag("Player");
        _playerTransform = _player.transform;
        StartCoroutine(TimerRoutine());
    }
    
    
    void FixedUpdate()
    {
        CheckRotation();
        CheckForRayCollisions();
    }

    private void CheckForRayCollisions()
    {
        _ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;
        if (Physics.Raycast(_ray, out hit, 10 ))
        {
            if (hit.collider.transform == _playerTransform)
            {
                Vector3 playerDirection = _playerTransform.position - transform.position;
                float singleStep = rotationSpeed * Time.deltaTime;
                Vector3 newDirection = Vector3.RotateTowards(transform.forward, playerDirection, singleStep, 0.0f);
                transform.rotation = Quaternion.LookRotation(newDirection);
                Debug.Log(hit.collider.gameObject.name);

                if (!_timerCoroutine)
                {
                    _timerCoroutine = true;
                }
                if (_timer >= timeUntilEnemyShoots && _timerCoroutine)
                {
                    _isShooting = true;
                    Debug.Log("You Died");
                }
            }
            else
            {
                _timer = 0;
                _timerCoroutine = false;
                
                if (_rayDirection == 0)
                {
                    this.transform.rotation = Quaternion.Euler(0, 0, 0);
                }
                else if (_rayDirection == 1)
                {
                    this.transform.rotation = Quaternion.Euler(0, 90, 0);
                }
                else if (_rayDirection == 2)
                { 
                    this.transform.rotation = Quaternion.Euler(0, 180, 0);
                }
                else if (_rayDirection == 3)
                { 
                    this.transform.rotation = Quaternion.Euler(0, 270, 0);
                }
            }
                
        }
        else if (Physics.Raycast(_ray, out hit, 1000))
        {
            _timer = 0;
            _timerCoroutine = false;
            
            if (hit.collider.transform != _playerTransform)
            {
                if (_rayDirection == 0)
                {
                    this.transform.rotation = Quaternion.Euler(0, 0, 0);
                }
                else if (_rayDirection == 1)
                {
                    this.transform.rotation = Quaternion.Euler(0, 90, 0);
                }
                else if (_rayDirection == 2)
                { 
                    this.transform.rotation = Quaternion.Euler(0, 180, 0);
                }
                else if (_rayDirection == 3)
                { 
                    this.transform.rotation = Quaternion.Euler(0, 270, 0);
                }
            }
        }
        
    }
    private void CheckRotation()
    {
        if (Mathf.Approximately(this.transform.rotation.eulerAngles.y, 0))
        {
            _rayDirection = 0;
        }
        else if (Mathf.Approximately(this.transform.rotation.eulerAngles.y, 90))
        {
            _rayDirection = 1;
        }
        else if (Mathf.Approximately(this.transform.rotation.eulerAngles.y, 180))
        {
            _rayDirection = 2;
        }
        else if (Mathf.Approximately(this.transform.rotation.eulerAngles.y, 270))
        {
            _rayDirection = 3;
        }
    }

   
    IEnumerator TimerRoutine ()
    {
        WaitForSeconds delay = new WaitForSeconds(1);
        while (true)
        {
            _timer += 1;
            yield return delay;
        }
    }
}