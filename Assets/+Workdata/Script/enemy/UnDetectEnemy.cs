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
        Material[] matArray = headMesh.materials;
        matArray[1] = lightOnMtl;
        headMesh.materials = matArray;
        //headMesh.material = lightOnMtl;
        _lightFrameCheck = true;
        _lightTimeStamp = Time.timeSinceLevelLoad;
    }

    private void DeactivateLight()
    {
        Material[] matArray = headMesh.materials;
        matArray[1] = lightOffMtl;
        headMesh.materials = matArray;
        //headMesh.material = lightOffMtl;
        _lightFrameCheck = false;
    }
}