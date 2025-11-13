using System.Collections;
using UnityEngine;
public class DetectPlayer : MonoBehaviour
{
    #region Variables

    [SerializeField] private float lineOfSide;
    [SerializeField] private float rotationSpeed;
    [SerializeField]private LayerMask layerMaskToHit;
    [SerializeField]private LayerMask layerMaskToIgnore;
    [SerializeField]private Transform body;
    private GameObject _player;
    private Transform _playerTransform;
    private Ray _ray;
    private int _rayDirection;
        
    private bool _timerCoroutine;
    private float _timer;
    [SerializeField] private float timeUntilEnemyShoots;

    private InGamePanelManager _inGamePanelManager;
    private EnemyPathfinding _enemyPathfinding;
    
    public bool canMoveHead;
    #endregion
   
    void Awake()
    {
        _enemyPathfinding = gameObject.GetComponentInParent<EnemyPathfinding>();
        _inGamePanelManager = GameObject.FindWithTag("UI_Manager").GetComponent<InGamePanelManager>();
        canMoveHead = true;
        _player = GameObject.FindGameObjectWithTag("Player");
        _playerTransform = _player.transform;
        StartCoroutine(TimerRoutine());
    }
    void FixedUpdate()
    {
        CheckForRayCollisions();
    }
    private void CheckForRayCollisions()
    {
        _ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;
        if (Physics.Raycast(_ray, out hit, lineOfSide ) && hit.collider.transform == _playerTransform)
        {
            canMoveHead = false;
            _enemyPathfinding.CantMove();
            HeadRotationFollowsPlayer();
            if (!_timerCoroutine)
            {
                _timerCoroutine = true;
            }
            if (_timer >= timeUntilEnemyShoots && _timerCoroutine)
            {
                //player loses
                Debug.Log("You Died");
                _inGamePanelManager.OpenLosePanel();
            }
        }
        else
        {
            PlayerIsOutOfSight();
        }
    }
    private void HeadRotationFollowsPlayer()
    {
        Vector3 playerDirection = _playerTransform.position - transform.position;
        float singleStep = rotationSpeed * Time.deltaTime;
        Vector3 newDirection = Vector3.RotateTowards(transform.forward, playerDirection, singleStep, 0.0f);
        transform.rotation = Quaternion.LookRotation(newDirection);
    }
    private void PlayerIsOutOfSight()
    {
        _enemyPathfinding.CanMove();
        canMoveHead = true;
        _timer = 0;
        _timerCoroutine = false;
        if (canMoveHead)
        {
            CorrectRotation();
        }
    }
    private void CorrectRotation()
    {
        this.transform.rotation = body.rotation;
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