using Core;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static FSM.FiniteStateMachine;

/////////////////////////////////////
// Player.cs
// Travis Torres-O'Callaghan
/////////////////////////////////////

// The player class for each player object. Contains player data
//
// INPUT:
// - Player is responsible for all input events of a plr.
// - Input events update values of data, but don't do anything with the data.
// - Input data has properties for reading data

namespace Player
{
    public class Player : MonoBehaviour
    {
        [Header("Input Events")]
        [SerializeField] private string m_moveActionName;
        [SerializeField] private string m_lookActionName;
        [SerializeField] private string m_sprintActionName;
        [SerializeField] private string m_crouchActionName;
        [SerializeField] private InputDevice m_inputDevice;
        [SerializeField] private PlayerInput m_playerInput;

        // Properties
        public InputDevice PlayerInputDevice { get { return m_inputDevice; } set { m_inputDevice = value; } }
        [field: SerializeField] public Vector2 MoveDirection { get; private set; }
        [field: SerializeField] public Vector2 LookDirection { get; private set; }
        [field: SerializeField] public bool IsSprinting { get; private set; }
        [field: SerializeField] public bool IsCrouching { get; private set; }

        [Header("First Person Camera")]
        [SerializeField] private float m_camSensitivity;
        [SerializeField] private float m_camVerticalRotation;

        // Properties
        public float CameraSensitivity { get { return m_camSensitivity; } set { m_camSensitivity = value; } }
        public float CameraVerticalRotation { get { return m_camVerticalRotation; } set { m_camVerticalRotation = value; } }

        // Team m_team; enums

        ////////////////////////////////
        // Start() - Initialize input listeners
        ////////////////////////////////
        private void Start()
        {
            // Init player input
            this.TryGetComponent(out m_playerInput);

            // Lock mouse
            InputManager.Instance.SetMouseActive(false);

            // Add listeners for movement event
            InputManager.Instance.AddListenerToInput(m_moveActionName, OnMove, InputManager.EInputEventType.All);

            // Add listeneres for look event
            InputManager.Instance.AddListenerToInput(m_lookActionName, OnLook, InputManager.EInputEventType.All);

            // Add listeners for sprint event
            InputManager.Instance.AddListenerToInput(m_sprintActionName, OnSprint, InputManager.EInputEventType.Started);
            InputManager.Instance.AddListenerToInput(m_sprintActionName, OnSprint, InputManager.EInputEventType.Completed);

            // Add listeners for crouch event
            InputManager.Instance.AddListenerToInput(m_crouchActionName, OnCrouch, InputManager.EInputEventType.Started);
            InputManager.Instance.AddListenerToInput(m_crouchActionName, OnCrouch, InputManager.EInputEventType.Completed);
        }

        ////////////////////////////////
        // OnDestroy() - Remove input listeners
        ////////////////////////////////
        private void OnDestroy()
        {
            // Unlock mouse
            InputManager.Instance.SetMouseActive(true);

            // Remove listeners for movement event
            InputManager.Instance.RemoveListener(m_moveActionName, OnMove, InputManager.EInputEventType.All);

            // Remove listeneres for look event
            InputManager.Instance.RemoveListener(m_lookActionName, OnLook, InputManager.EInputEventType.All);

            // Remove listeners for sprint event
            InputManager.Instance.RemoveListener(m_sprintActionName, OnSprint, InputManager.EInputEventType.Started);
            InputManager.Instance.RemoveListener(m_sprintActionName, OnSprint, InputManager.EInputEventType.Completed);

            // Remove listeners for crouch event
            InputManager.Instance.RemoveListener(m_sprintActionName, OnCrouch, InputManager.EInputEventType.Started);
            InputManager.Instance.RemoveListener(m_sprintActionName, OnCrouch, InputManager.EInputEventType.Completed);
        }


        private void Update()
        {
            // devices was empty
            if (m_playerInput.user.valid == true)
            {
                Debug.Log("Player has valid user");
            }

            if (m_inputDevice == null)
            {
                // This seems like the right idea? I only want to fire events for specific input devices.

                
                //m_inputDevice = GetComponent<PlayerInput>().devices[0];

            }

        }

        /////////////////////////////////////////
        // OnMove() - Update MoveDirection value
        /////////////////////////////////////////
        private void OnMove(InputAction.CallbackContext context)
        {
            // Only receive input if this plr is the one inputting
            if (DoesDeviceBelongToPlayer(context.control.device) == false)
                return;

            MoveDirection = context.ReadValue<Vector2>();
        }

        /////////////////////////////////////////
        // OnLook() - Update LookDirection value
        /////////////////////////////////////////
        private void OnLook(InputAction.CallbackContext context)
        {
            // Only receive input if this plr is the one inputting
            if (DoesDeviceBelongToPlayer(context.control.device) == false)
                return;

            LookDirection = context.ReadValue<Vector2>();
        }

        /////////////////////////////////////////
        // OnSprint() - Update IsSprinting value
        /////////////////////////////////////////
        private void OnSprint(InputAction.CallbackContext context)
        {
            // Only receive input if this plr is the one inputting
            if (DoesDeviceBelongToPlayer(context.control.device) == false)
                return;

            // Plr is sprinting if value isn't 0
            IsSprinting = context.ReadValue<float>() != 0;
        }

        /////////////////////////////////////////
        // OnCrouch() - Update IsCrouching value
        /////////////////////////////////////////
        private void OnCrouch(InputAction.CallbackContext context)
        {
            // Only receive input if this plr is the one inputting
            if (DoesDeviceBelongToPlayer(context.control.device) == false)
                return;

            // Plr is crouching if value isn't 0
            IsCrouching = context.ReadValue<float>() != 0;
        }

        private bool DoesDeviceBelongToPlayer(InputDevice device)
        {
            if (m_inputDevice == null)
                return false;

            // Handle plr on keyboard recieving input from keyboard and/or mouse
            Keyboard plrDeviceAsKeyboard = m_inputDevice as Keyboard;
            if (plrDeviceAsKeyboard != null)
            {
                Mouse deviceAsMouse = device as Mouse;

                // If receiving input from mouse or keyboard, return true
                if (deviceAsMouse != null || m_inputDevice == device)
                    return true;

                return false;
            }

            // Return if device is the plr's device
            return (device == m_inputDevice);
        }

    }
}