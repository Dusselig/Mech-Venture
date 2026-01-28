using System.Collections;
using _Workdata.Script.enemy;
using UnityEngine;
using UnityEngine.Serialization;

[RequireComponent(typeof(EnemyFieldOfView))]
public class DetectPlayer : MonoBehaviour
{
    #region Variables

    [SerializeField] private float rotationSpeed;
    [SerializeField] private Transform body;
    private GameObject _player;
    private Transform _playerTransform;
    private bool _timerCoroutine;
    private float _timer;
    [SerializeField] private float timeUntilEnemyShoots;
    
    [SerializeField]private AudioSource playerDetectedSound;
    
    private InGamePanelManager _inGamePanelManager;
    private EnemyPathfinding _enemyPathfinding;

    public bool canMoveHead;

    private EnemyFieldOfView _fieldOfView;

    #endregion

    void Awake()
    {
        _enemyPathfinding = gameObject.GetComponentInParent<EnemyPathfinding>();
        _inGamePanelManager = GameObject.FindWithTag("UI_Manager").GetComponent<InGamePanelManager>();
        canMoveHead = true;
        _player = GameObject.FindGameObjectWithTag("Player");
        _playerTransform = _player.transform;
        StartCoroutine(TimerRoutine());
        _fieldOfView = this.GetComponent<EnemyFieldOfView>();
    }

    void FixedUpdate()
    { 
        CheckForPlayerInVision();
    }

    private void CheckForPlayerInVision()
    {
        if (_fieldOfView.playerInVision)
        {
            canMoveHead = false;
            _enemyPathfinding.CantMove();
            HeadRotationFollowsPlayer();
            if (!_timerCoroutine)
            {
                _timerCoroutine = true;
                playerDetectedSound.Play();
                //SoundManager.instance.PlaySound3D("DetectPlayer", this.transform.position);
            }

            if (_timer >= timeUntilEnemyShoots && _timerCoroutine)
            {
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
        transform.rotation = Quaternion.Slerp(transform.rotation, body.rotation, rotationSpeed * Time.deltaTime);
//        this.transform.rotation = body.rotation;
    }

    IEnumerator TimerRoutine()
    {
        WaitForSeconds delay = new WaitForSeconds(1);
        while (true)
        {
            _timer += 1;
            yield return delay;
        }
    }
}