using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _Workdata.Script.Interactions
{
    public class PlayerInteraction : MonoBehaviour
    {
        private bool _canPressE;
        [SerializeField] private List<Terminal> terminalInRange = new List<Terminal>();

        void Start()
        {
            _canPressE = true;
        }
        
        private void OnTriggerEnter(Collider other)
        {
            Terminal terminal = other.GetComponent<Terminal>();
            if (terminal != null)
            {
                terminalInRange.Add(terminal);
                terminal.gameObject.GetComponentInChildren<Canvas>().enabled = true;
            }
        }
        private void OnTriggerExit(Collider other)
        {
            Terminal terminal = other.GetComponent<Terminal>();
            if (terminal != null)
            {
                terminalInRange.Remove(terminal);
                terminal.gameObject.GetComponentInChildren<Canvas>().enabled = false;
            }
        }

        private void OnTriggerStay(Collider other)
        {
            if (Input.GetKeyDown(KeyCode.E) && terminalInRange.Count > 0 && _canPressE)
            {
                _canPressE = false;
                terminalInRange[0].PressButton();
                Invoke(nameof(CanPress), 1);
            }
        }
        private void CanPress()
        {
            _canPressE = true;
        }
    }
}
