using UnityEngine;
using UnityEngine.Events;
public class DelayedInteract : MonoBehaviour
{
    [SerializeField]private UnityEvent delayedInteract;
    [SerializeField]private float delay;

    public void DelayedOnActivate()
    {
        Invoke(nameof(DelayInteract), delay);
    }

    private void DelayInteract()
    {
        delayedInteract.Invoke();
    }
}
