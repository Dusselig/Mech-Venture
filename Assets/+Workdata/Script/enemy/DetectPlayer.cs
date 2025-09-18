using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

public class DetectPlayer : MonoBehaviour
{
    [SerializeField] private float rotationSpeed;
    
    [SerializeField]private LayerMask layerMaskToHit;
    [SerializeField]private LayerMask layerMaskToIgnore;
    [SerializeField]private Transform body;
    private GameObject _player;
    private Transform _playerTransform;
    private Ray _ray;
    private int _rayDirection;
    private bool _isShooting;

    public bool canMoveHead;
    
    private bool _timerCoroutine;
    [SerializeField] private float _timer;
    [SerializeField] private float timeUntilEnemyShoots;
    
    private InGamePanelManager _inGamePanelManager;
    void Awake()
    {
        _inGamePanelManager = GameObject.Find("Manager").GetComponent<InGamePanelManager>();
        canMoveHead = true;
        _player = GameObject.FindGameObjectWithTag("Player");
        _playerTransform = _player.transform;
        StartCoroutine(TimerRoutine());
    }
    
    
    void FixedUpdate()
    {
        CheckRotation();
        CheckForRayCollisions();
    }

    void Update()
    {
        
    }

    private void CheckForRayCollisions()
    {
        _ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;
        if (Physics.Raycast(_ray, out hit, 10 ))
        {
            if (hit.collider.transform == _playerTransform)
            {
                canMoveHead = false;
                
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
                    _inGamePanelManager.OpenLosePanel();
                }
            }
            else
            {
                canMoveHead = true;
                _timer = 0;
                _timerCoroutine = false;
                if (canMoveHead)
                {
                    CorrectRotation();
                }
                
            }
                
        }
        else if (Physics.Raycast(_ray, out hit, 1000))
        {
            _timer = 0;
            _timerCoroutine = false;
            
            if (hit.collider.transform != _playerTransform)
            {
                canMoveHead = true;
                if (canMoveHead)
                {
                    CorrectRotation();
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

    private void CorrectRotation()
    {
        this.transform.rotation = body.rotation;
        /*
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
        */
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