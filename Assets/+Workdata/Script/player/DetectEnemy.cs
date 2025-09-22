using System.Collections.Generic;
using UnityEngine;

public class DetectEnemy : MonoBehaviour
{
    private Ray _ray;
    private RaycastHit _hit;
    private int _rayDirection;
    private Light _enemyLight;
    private bool _isDetecting = true;
    [SerializeField] private int lightTimer;
    
    //[SerializeField] private List<GameObject> detectedEnemies;
    
    private void Update()
    {
        _ray = new Ray(transform.position, transform.forward);
        Debug.DrawRay(_ray.origin, _ray.direction * 1000, Color.green);
        if (Physics.Raycast(_ray, out _hit, 1000) && _hit.transform.CompareTag(("EnemyTakeDownZone")))
        {
            
            GameObject tempObject = _hit.transform.gameObject;
            _enemyLight = tempObject.GetComponentInParent<Light>();
            _enemyLight.enabled = true;
        }
        else if (_isDetecting)
        {
            _isDetecting = false;
            Invoke(nameof(DeactivateLighting), lightTimer);
        }
    }

    private void DeactivateLighting()
    {
            _enemyLight.enabled = false;
            _isDetecting = true;
    }
}
