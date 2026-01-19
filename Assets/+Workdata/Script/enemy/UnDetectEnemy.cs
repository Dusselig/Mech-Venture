using System;
using UnityEngine;
using UnityEngine.Serialization;

public class UnDetectEnemy : MonoBehaviour
{
    [SerializeField] private int lightTimer;
    [SerializeField]private Material lightOnMtl;
    [SerializeField]private Material lightOffMtl;
    [SerializeField]private MeshRenderer headMesh;
    
    public bool enemyLightInRange;
    private bool _lightFrameCheck = false;
    private float _lightTimeStamp;

    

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
        //headMesh.materials[2] = lightOnMtl;
        _lightFrameCheck = true;
        _lightTimeStamp = Time.timeSinceLevelLoad;
    }

    private void DeactivateLight()
    {
        //headMesh.materials[2] = lightOffMtl;
        _lightFrameCheck = false;
    }
}