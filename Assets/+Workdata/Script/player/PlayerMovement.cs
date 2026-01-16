using System;
using UnityEngine;

namespace _Workdata.Script.player
{
   public class PlayerMovement : MonoBehaviour
   {
      [Header("Movement Parameter")]
      [SerializeField]private float movementSpeed = 1.0f;
      [SerializeField] private float moveAgility = 10.0f;
      [SerializeField] private float moveChangeAgility = 2.0f;
      [SerializeField] private float rotationSpeed = 1.0f;
      [Header("Transforms")]
      [SerializeField] private Transform lowerBody;
      [SerializeField] private Transform cameraTarget;
      
      
      
      private Quaternion _characterTargetRotation;
      private Vector3 _lowerBodyRotation;
      private PlayerInput _playerInput;
      private Rigidbody _rb;

      private void Awake()
      {
         _playerInput = this.GetComponent<PlayerInput>();
         _rb = this.GetComponent<Rigidbody>();
      }

      private void FixedUpdate()
      {
         Vector3 moveDir = GetWorldInputDirection(_playerInput.MoveInput);
         RotationHandler(moveDir);
         MovementHandler(moveDir);
      }

      private void LateUpdate()
      {
         cameraTarget.position = transform.position;
      }

      void Update()
      {
         //PlayerWalk();
      }
      private void MovementHandler(Vector3 worldDirection)
      {
         float targetSpeed = _playerInput.MoveInput != Vector2.zero ? movementSpeed : 0;
         Vector3 targetVelocity = worldDirection * targetSpeed;
         Vector3 currentVelocity = _rb.linearVelocity;
         Vector3 currentDirection = currentVelocity.normalized;
         float directionDot = Vector3.Dot(currentDirection, worldDirection);
         float agilityT = (directionDot + 1) / 2;
         float dynamicAgility = Mathf.Lerp(moveChangeAgility, moveAgility, agilityT);
         float finalAgility = currentVelocity.sqrMagnitude < 0.1f ? moveAgility : dynamicAgility;
         Vector3 newHorizontalVelocity = Vector3.Lerp(currentVelocity, targetVelocity, finalAgility * Time.fixedDeltaTime);
         newHorizontalVelocity.y = 0;
         _rb.linearVelocity = new Vector3(newHorizontalVelocity.x, _rb.linearVelocity.y, newHorizontalVelocity.z);
      }

      private void RotationHandler(Vector3 worldDirection)
      {
         if (worldDirection != Vector3.zero)
         {
            _characterTargetRotation = Quaternion.LookRotation(worldDirection);
         }
         Quaternion newRotation = Quaternion.Slerp(_rb.rotation, _characterTargetRotation, rotationSpeed * Time.fixedDeltaTime);
         _rb.MoveRotation(newRotation.normalized);
      }

      private Vector3 GetWorldInputDirection(Vector2 moveInput)
      {
         if (moveInput == Vector2.zero)
         {
            return Vector3.zero;
         }
         Vector3 inputDirection = new Vector3(moveInput.x, 0, moveInput.y).normalized;
         Vector3 worldDirection = cameraTarget.TransformDirection(inputDirection);
         worldDirection.y = 0;
         return worldDirection.normalized;
      }
      
      private void PlayerWalk()
      {/*
         float movementX = Input.GetAxis("Horizontal") * movementSpeed * Time.deltaTime;
         float movementZ = Input.GetAxis("Vertical") * movementSpeed * Time.deltaTime;
         transform.Translate(movementX, 0, movementZ);
         //*/
         
      }
   }
}
