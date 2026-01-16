using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

namespace _Workdata.Script.Interactions
{
    public class PlayerInteraction : MonoBehaviour
    {
        public bool canPressE;
        [SerializeField] private List<Interactable> interactables = new List<Interactable>();

        void Start()
        {
            canPressE = true;
        }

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
            if (interactables.Count > 0 && canPressE)
            {
                canPressE = false;
                interactables[0].Interact();
                interactables.RemoveAt(0);
                Invoke(nameof(CanPress), 1);
            }
            
        }
        private void CanPress()
        {
            canPressE = true;
        }
    }
}
