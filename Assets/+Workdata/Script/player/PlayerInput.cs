using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    public static Action OnInteract;
    private InputSystem_Actions _inputActions;
    private InputAction _moveAction;
    private InputAction _interactAction;
    private InputAction _settingsAction;
    private Vector2 _moveInput;
    
    [SerializeField]private InGamePanelManager inGamePanelManager;
    
    public Vector2 MoveInput => _moveInput;
    
    private void Awake()
    {
        _inputActions = new InputSystem_Actions();
        _moveAction = _inputActions.Player.Move;
        _interactAction = _inputActions.Player.Interact;
        _settingsAction = _inputActions.Player.Settings;
        
        OnEnable();
    }

    private void Start()
    {
    }

    private void OnEnable()
    {
        EnableInput();
        _moveAction.performed += MovementInput;
        _moveAction.canceled += MovementInput;

        _settingsAction.performed += SettingsInput;
        _interactAction.performed += InteractInput;
        
    }
    private void OnDisable()
    {
        DisableInput();
        _moveAction.performed -= MovementInput;
        _moveAction.canceled -= MovementInput;


        _settingsAction.performed -= SettingsInput;
        _interactAction.performed -= InteractInput;
    }
    private void MovementInput(InputAction.CallbackContext context)
    {
        _moveInput = context.ReadValue<Vector2>();
    }
    private void InteractInput(InputAction.CallbackContext context)
    {
        OnInteract?.Invoke();
    }

    private void SettingsInput(InputAction.CallbackContext context)
    {
        inGamePanelManager.SettingsPanel();
    }

    private void OnDestroy()
    {
        OnDisable();
    }

    #region public
    public void EnableInput()
    {
        _inputActions.Enable();
    }

    public void DisableInput()
    {
        _inputActions.Disable();
    }
    #endregion
    
}
