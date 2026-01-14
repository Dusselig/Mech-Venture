using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
   [SerializeField]private float movementSpeed = 1.0f;
   [SerializeField] private Transform lowerBody;
   void Update()
   {
      PlayerWalk();
   }
   private void PlayerWalk()
   {
      float movementX = Input.GetAxis("Horizontal") * movementSpeed * Time.deltaTime;
      float movementZ = Input.GetAxis("Vertical") * movementSpeed * Time.deltaTime;
      transform.Translate(movementX, 0, movementZ);
      
      if (movementX > 0 && lowerBody.transform.localRotation.z < 90)
      {
         lowerBody.localRotation = lowerBody.localRotation * Quaternion.Euler(0, 0, 2);
      }
      if (movementX < 0 && lowerBody.transform.localRotation.z > -90)
      {
         lowerBody.localRotation = lowerBody.localRotation * Quaternion.Euler(0, 0, -2);
      }
      if (movementZ != 0 && lowerBody.transform.localRotation.z > 0)
      {
         lowerBody.localRotation = lowerBody.localRotation * Quaternion.Euler(0, 0, -4);
      }
      if (movementZ != 0 && lowerBody.transform.localRotation.z < 0)
      {
         lowerBody.localRotation = lowerBody.localRotation * Quaternion.Euler(0, 0, 4);
      }
   }
}
