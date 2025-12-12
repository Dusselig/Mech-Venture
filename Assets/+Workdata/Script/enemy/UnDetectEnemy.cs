using System;
using UnityEngine;

public class UnDetectEnemy : MonoBehaviour
{
    [SerializeField] private int lightTimer;
    private Light enemyLight;
    private bool _lightOn = false;
    /*
     bool für an aus
     boolalt = an aus letzter frame
     float time stamp
     
     von railcast
     bool von railcast an / aus
     
     ()update
    
     boolalt vergleichen mit bool
     wenn boolalt != bool
     dann
     wenn bool an 
     dann 
     licht an
     wenn nicht bool
     dann timestamp = Time.timeSinceLevelLoad
     wenn licht an und Timestamp >= lighttimer + time.timesincelevelLoad
     licht aus
     
     */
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
