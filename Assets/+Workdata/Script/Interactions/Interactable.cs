using UnityEngine;
using UnityEngine.Events;

public class Interactable : MonoBehaviour
{
   [SerializeField]private UnityEvent onInteracted;
   [SerializeField]private UnityEvent onSelected;  
   [SerializeField]private UnityEvent onDeselected;

   public void Interact()
   {
      onInteracted.Invoke();
      print("interacted");
   }

   public void Selected()
   {
      onSelected.Invoke();
   }

   public void Deselected()
   {
      onDeselected.Invoke();
   }
}
