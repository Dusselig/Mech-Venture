using UnityEngine;
using UnityEngine.Events;

namespace _Workdata.Script.Interactions
{
    public class Terminal : MonoBehaviour
    {
        [SerializeField] private UnityEvent onButtonPressed;

        public void PressButton()
        { 
            onButtonPressed?.Invoke();
        }
    }
}

