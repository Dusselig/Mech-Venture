using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace _Workdata.Script.Interactions
{
    public class Terminal : MonoBehaviour
    {
        [SerializeField] private GameObject[] terminalItems;
        [SerializeField]private float lightDelay;
        public void OnActivate()
        {
            StartCoroutine(nameof(Switch));
        }

        private IEnumerator Switch()
        {
            foreach (GameObject terminalItem in terminalItems)
            {
                if (terminalItem.activeInHierarchy)
                {
                    terminalItem.SetActive(false);
                }
                else if (!terminalItem.activeInHierarchy)
                {
                    terminalItem.SetActive(true);
                }
                yield return new WaitForSeconds(lightDelay);
            }
        }
    }
}

