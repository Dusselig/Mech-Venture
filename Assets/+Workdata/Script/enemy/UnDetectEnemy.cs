using System;
using UnityEngine;

public class UnDetectEnemy : MonoBehaviour
{
    [SerializeField] private int lightTimer;
    private Light enemyLight;
    
    public bool enemyLightInRange;
    private bool _lightFrameCheck = false;
    private float _lightTimeStamp;
    
    
    void Start()
    {
        enemyLight = gameObject.GetComponent<Light>();
    }

    void Update()
    {
        if (!_lightFrameCheck && enemyLightInRange)
        {
            ActivateLight();
        }
        else if (_lightFrameCheck && enemyLightInRange)
        {
            _lightTimeStamp = Time.timeSinceLevelLoad;
        }

        if (_lightTimeStamp + lightTimer <= Time.timeSinceLevelLoad)
        {
            DeactivateLight();
        }
    }
    
    private void ActivateLight()
    {
        enemyLight.enabled = true;
        _lightFrameCheck = true;
        _lightTimeStamp = Time.timeSinceLevelLoad;
    }
    private void DeactivateLight()
    {
        enemyLight.enabled = false;
        _lightFrameCheck = false;
    }
    
}
