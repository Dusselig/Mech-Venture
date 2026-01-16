using System;
using System.Collections;
using _Workdata.Script.player;
using UnityEngine;
using UnityEngine.Serialization;

namespace _Workdata.Script.enemy
{
    public class EnemyFieldOfView : MonoBehaviour
    {
        [Range(-25, 25)] public float radius;
        [Range(0, 180)] public float angle;

        private GameObject _player;

        [FormerlySerializedAs("targetMask")] [SerializeField]
        private LayerMask playerMask;

        [SerializeField] private LayerMask visionBlockMask;

        public bool playerInVision;


        void Start()
        {
            _player = FindFirstObjectByType<PlayerMovement>().gameObject;
            StartCoroutine(FOVRoutine());
        }
        private void FieldOfViewCheck()
        {
            Collider[] rangeChecks = Physics.OverlapSphere(transform.position, radius, playerMask);

            if (rangeChecks.Length > 0)
            {
                Transform target = _player.transform;
                Vector3 targetDirection = (target.position - transform.position).normalized;

                bool inAngle = Vector3.Angle(transform.forward, targetDirection) < angle / 2;
                float distanceToEnemy = Vector3.Distance(transform.position, target.position);
                bool blocked = Physics.Raycast(transform.position, targetDirection, distanceToEnemy, visionBlockMask);

                if (inAngle && !blocked)
                {
                    playerInVision = true;
                }
                else
                { 
                    playerInVision = false;
                }
            }
        }
        private IEnumerator FOVRoutine()
        {
            float delay = 0.2f;
            WaitForSeconds wait = new WaitForSeconds(delay);
            {
                while (true)
                {
                    yield return wait;
                    FieldOfViewCheck();
                }
            }
        }
    }
}