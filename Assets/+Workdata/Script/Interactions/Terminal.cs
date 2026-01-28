using System.Collections;
using UnityEngine;

namespace _Workdata.Script.Interactions
{
    public class Terminal : MonoBehaviour
    {
        [SerializeField]private GameObject[] terminalItems;
        [SerializeField]private float lightDelay;
        [SerializeField]private AudioSource lightSound;
        public void OnActivate()
        {
            StartCoroutine(nameof(Switch));
        }

        private IEnumerator Switch()
        {
            foreach (GameObject terminalItem in terminalItems)
            {
                lightSound.Play();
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

