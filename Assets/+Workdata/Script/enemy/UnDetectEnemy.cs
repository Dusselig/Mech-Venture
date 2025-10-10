using System;
using UnityEngine;

public class UnDetectEnemy : MonoBehaviour
{
    [SerializeField] private int lightTimer;
    private Light enemyLight;
    private bool _lightOn = false;

    void Start()
    {
        enemyLight = gameObject.GetComponent<Light>();
    }
    public void StartLighting()
    {
        if (!_lightOn)
        {
            _lightOn = true;
            ActivateLight();
            Invoke(nameof(DeactivateLight), lightTimer);
        }
    }
    private void ActivateLight()
    {
        enemyLight.enabled = true;
    }
    private void DeactivateLight()
    {
        enemyLight.enabled = false;
        _lightOn = false;
    }
    
}
