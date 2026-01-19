using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

namespace _Workdata.Script.Interactions
{
    public class PlayerInteraction : MonoBehaviour
    {
        [SerializeField] private List<Interactable> interactables = new List<Interactable>();
        

        private void OnEnable()
        {
            PlayerInput.OnInteract += Interact;
        }

        private void OnDisable()
        {
            PlayerInput.OnInteract -= Interact;
        }

        private void OnTriggerEnter(Collider other)
        {
            Interactable interaction = other.GetComponent<Interactable>();
            if (interaction != null)
            {
                interactables.Add(interaction);
                
                interaction.Selected();
            }
        }
        private void OnTriggerExit(Collider other)
        {
            Interactable interaction = other.GetComponent<Interactable>();
            if (interaction != null)
            {
                interactables.Remove(interaction);
                
                interaction.Deselected();
            }
        }
        

        private void Interact()
        {
            if (interactables.Count > 0)
            {
                interactables[0].Interact();
                interactables.RemoveAt(0);
            }
            
        }
        
    }
}
