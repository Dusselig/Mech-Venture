using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class EnemyTakeDown : MonoBehaviour
{
    [SerializeField]private InGamePanelManager _inGamePanelManager;
    private KillTrigger _killTrigger;
    
    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.CompareTag("EnemyTakeDownZone"))
        {
            _inGamePanelManager.OpenTakedownPanel();
            
            if (Input.GetKeyDown(KeyCode.E))
            {
                if (other.GetComponentInParent<KillTrigger>() != null)
                {
                    _killTrigger = other.GetComponentInParent<KillTrigger>();
                    Debug.Log("DestroyedGameObject");
                    _killTrigger.DestroyedGameObject();
                }
                
                Destroy(other.transform.parent.gameObject.transform.gameObject);
                _inGamePanelManager.CloseTakedownPanel();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        _inGamePanelManager.CloseTakedownPanel();
    }
}
