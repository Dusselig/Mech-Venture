using System.Collections.Generic;
using UnityEngine;

public class DetectEnemy : MonoBehaviour
{
    private Ray _ray;
    private RaycastHit _hit;
    private int _rayDirection;
    private void Update()
    {
        _ray = new Ray(transform.position, transform.forward);
        Debug.DrawRay(_ray.origin, _ray.direction * 1000, Color.green);
        if (Physics.Raycast(_ray, out _hit, 1000) && _hit.transform.CompareTag(("EnemyTakeDownZone")))
        {
            GameObject tempObject = _hit.transform.gameObject;
            UnDetectEnemy unDetectEnemy = tempObject.GetComponent<UnDetectEnemy>();
            unDetectEnemy.StartLighting();
        }
    }
}
