using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
   [SerializeField]private float movementSpeed = 1.0f;
  

   void Start()
   {
      
   }
   void Update()
   {
      
      PlayerWalk();
   }
   
   private void PlayerWalk()
   {
      float movementX = Input.GetAxis("Horizontal") * movementSpeed * Time.deltaTime;
      float movementZ = Input.GetAxis("Vertical") * movementSpeed * Time.deltaTime;
      transform.Translate(movementX, 0, movementZ);
   }
}
