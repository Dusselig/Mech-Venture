using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class EnemyTakeDown : MonoBehaviour
{
    [SerializeField]private InGamePanelManager _inGamePanelManager;

    
    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("EnemyTakeDownZone"))
        {
            _inGamePanelManager.OpenTakedownPanel();
            
            if (Input.GetKeyDown(KeyCode.E))
            {
                Destroy(other.transform.parent.gameObject.transform.parent.gameObject);
                Debug.Log("killed enemy");
                _inGamePanelManager.CloseTakedownPanel();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        _inGamePanelManager.CloseTakedownPanel();
    }
}
