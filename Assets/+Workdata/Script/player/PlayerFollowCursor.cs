using UnityEngine;
using System.Collections;


public class PlayerFollowCursor : MonoBehaviour
{
    
    private Vector3 _mousePos;
    private Transform _target;
    private Vector3 _objectPos;
    private float _angle;
    
    void Start()
    {
        
        transform.rotation = Quaternion.identity;
        _target = this.transform;
        
    }
    
    void Update()
    {
        _mousePos = Input.mousePosition;
        _objectPos = Camera.main.WorldToScreenPoint(_target.position);
        _mousePos.x = _mousePos.x - _objectPos.x;
        _mousePos.y = _mousePos.y - _objectPos.y;
        _angle = Mathf.Atan2(_mousePos.y, _mousePos.x) *Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(-90, -_angle +90, 0);
        
    }
    
}
