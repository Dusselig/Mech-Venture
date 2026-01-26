using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class CamRide : MonoBehaviour
{
    [SerializeField]private List<GameObject> camTargets;
    
    [SerializeField]private float camTargetDelay;
    
    [SerializeField]private CinemachineCamera cam;
    [SerializeField]private CinemachineCamera camRideCamera;

    private void Awake()
    {
        //cam = GameObject.FindWithTag("PlayerCam").GetComponent<CinemachineCamera>();
        //camRideCamera = GameObject.FindWithTag("CinematicCam").GetComponent<CinemachineCamera>();
        camRideCamera.GameObject().SetActive(false);
    }
    
    public void CamRideInteraction()
    {
        cam.GameObject().SetActive(false);
        camRideCamera.GameObject().SetActive(true);
        StartCoroutine("CamRoutine");
    }

    

    private IEnumerator CamRoutine()
    {
        foreach (GameObject camTarget in camTargets)
        {
            camRideCamera.Target.TrackingTarget = camTarget.transform;
            yield return new WaitForSeconds(camTargetDelay);
        }
        camRideCamera.GameObject().SetActive(false);
        cam.GameObject().SetActive(true);
    }
}
