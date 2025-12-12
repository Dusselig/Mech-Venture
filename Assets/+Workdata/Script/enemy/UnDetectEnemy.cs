using System;
using UnityEngine;

public class UnDetectEnemy : MonoBehaviour
{
    [SerializeField] private int lightTimer;
    private Light enemyLight;
    
    public bool enemyLightInRange;
    private bool _lightFrameCheck;
    private float _lightTimeStamp;
    
    
    void Start()
    {
        enemyLight = gameObject.GetComponent<Light>();
    }

    void Update()
    {
        if (_lightFrameCheck != enemyLightInRange && enemyLightInRange == true)
        {
            ActivateLight();
        }
        else if (_lightFrameCheck != enemyLightInRange && enemyLightInRange == false)
        {
            _lightTimeStamp = Time.timeSinceLevelLoad;
        }

        if (_lightTimeStamp >= Time.timeSinceLevelLoad + lightTimer)
        {
            DeactivateLight();
        }
    }
    
    private void ActivateLight()
    {
        enemyLight.enabled = true;
    }
    private void DeactivateLight()
    {
        enemyLight.enabled = false;
    }
    
}
