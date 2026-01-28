using UnityEngine;

using UnityEngine;

namespace _Workdata.Script.Audio
{
    [System.Serializable]
    public struct SoundEffect
    {
        public string groupID;
        public AudioClip[] clips;
    }
    public class SoundLibrary : MonoBehaviour
    {
        public SoundEffect[] soundEffects;

        public AudioClip GetClipfromName(string name)
        {
            foreach (SoundEffect soundEffect in soundEffects)
            {
                if (soundEffect.groupID == name)
                {
                    return soundEffect.clips[Random.Range(0, soundEffect.clips.Length)];
                }
            }
            return null;
        }
    }
}
