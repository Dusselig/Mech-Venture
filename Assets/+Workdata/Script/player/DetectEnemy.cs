using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class DetectEnemy : MonoBehaviour
{
    [Range(0f, 25f)]
    public float radius;
    [Range(0,180)]
    public float angle;
    
    [SerializeField] private List<GameObject> enemies = new List<GameObject>();

    [FormerlySerializedAs("targetMask")] [SerializeField] private LayerMask EnemyMask;
    [SerializeField] private LayerMask visionBlockMask;
    
    [SerializeField]public List<bool> enemyInVision;


    void Start()
    {
        StartCoroutine(FOVRoutine());
    }
    
    void Update()
    {
        if (enemies.Count != 0)
        {
            for (int i = 0; i < enemies.Count; i++)
            {
                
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
    private void FieldOfViewCheck()
{
    Collider[] rangeChecks = Physics.OverlapSphere(transform.position, radius, EnemyMask);

    if (rangeChecks.Length > 0)
    {
        for (int i = 0; i < rangeChecks.Length; i++)
        {
            GameObject targetObj = rangeChecks[i].gameObject;
            Transform target = rangeChecks[i].transform;
            Vector3 targetDirection = (target.position - transform.position).normalized;

            Debug.DrawRay(transform.position, -transform.up * 5, Color.red);

            bool inAngle = Vector3.Angle(-transform.up, targetDirection) < angle / 2;
            float distanceToEnemy = Vector3.Distance(transform.position, target.position);
            bool blocked = Physics.Raycast(transform.position, targetDirection, distanceToEnemy, visionBlockMask);
            
            if (inAngle && !blocked)
            {
                if (!enemies.Contains(targetObj))
                {
                    enemies.Add(targetObj);
                    enemyInVision.Add(true);

                    var detection = targetObj.GetComponentInChildren<UnDetectEnemy>();
                    detection.enemyLightInRange = true;
                }
            }
            else
            {
                if (enemies.Contains(targetObj))
                {
                    int index = enemies.IndexOf(targetObj);

                    var detection = enemies[index].GetComponentInChildren<UnDetectEnemy>();
                    detection.enemyLightInRange = false;

                    enemies.RemoveAt(index);
                    enemyInVision.RemoveAt(index);
                }
            }
        }
    }
    else
    {
        if (enemyInVision.Count > 0)
        {
            foreach (var enemy in enemies)
            {
                enemy.GetComponentInChildren<UnDetectEnemy>().enemyLightInRange = false;
            }

            enemies.Clear();
            enemyInVision.Clear();
        }
    }
}
    

    private Vector3 DirectionFromAngle(float eulerY, float angleInDegrees)
    {
        angleInDegrees += eulerY;

        return new Vector3(Mathf.Sin(angleInDegrees * Mathf.Deg2Rad), 0, Mathf.Cos(angleInDegrees * Mathf.Deg2Rad));
    }
    
    
}
