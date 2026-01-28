using _Workdata.Script.Audio;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
   [SerializeField]private SoundLibrary soundLibrary;
   [SerializeField]private AudioSource sound2DSource;
   
   public static SoundManager instance;

   private void Awake()
   {
      if (instance != null)
      {
         Destroy(gameObject);
      }
      else
      {
         instance = this;
         DontDestroyOnLoad(gameObject);
      }
   }

   public void PlaySound3D(AudioClip clip, Vector3 position)
   {
      if (clip != null)
      {
         AudioSource.PlayClipAtPoint(clip, position);
      }
   }
   public void PlaySound3D(string soundName, Vector3 position)
   {
      PlaySound3D(soundLibrary.GetClipfromName(soundName), position);
   }
   public void PlaySound2D(string soundName)
   {
      sound2DSource.PlayOneShot(soundLibrary.GetClipfromName(soundName));
   }
}
