using FSM;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/////////////////////////////////////
// State_PlayerMovement.cs
// Travis Torres-O'Callaghan
/////////////////////////////////////

/////////////////////////////////////
// - Base class that contains general data & helper functions for all player movement states
/////////////////////////////////////

namespace Player
{
    public class State_PlayerMovement : FSM_State
    {
        /////////////////////////////////
        // Move() - Move plr in dir of input using walkSpeed and Player Component's moveDir
        /////////////////////////////////
        protected void Move(FSM_PlayerMovement.PlayerContext plrContext, float walkSpeed)
        {
            if (plrContext.m_inputDevice == null)
            {
                // If plr has no input device, wait for one.
                Debug.LogWarning("No input device");
                return;
            }

            Transform plrTransform = plrContext.m_owner.transform;

            // Get walk dir from dictionary
            Vector2 walkDir = plrContext.m_player.MoveDirection;

            // Get input direction from input & orientation (relative to player)        
            Vector3 moveDir = (plrTransform.right * walkDir.x) + (plrTransform.forward * walkDir.y);
            moveDir.Normalize();
            moveDir *= walkSpeed;

            //Debug.Log($"Move Dir: {moveDir}");

            // NOTE: SimpleMove() is just Move() w/ gravity, and ignores Y-axis velocity
            bool onGround = plrContext.m_charController.SimpleMove(moveDir);
        }

        /////////////////////////////////
        // Look() - Rot cam vertically w/ input, and rot plr horizontally w/ input
        /////////////////////////////////
        protected void Look(FSM_PlayerMovement.PlayerContext plrContext)
        {
            // TO DO:

            // Read input
            Vector2 lookInput = plrContext.m_player.LookDirection;

            float sensitivity = plrContext.m_player.CameraSensitivity;
            if (plrContext.m_player.PlayerInputDevice as Gamepad != null)
            {

            }

            const float kMinCameraRotation = -90f;
            const float kMaxCameraRotation = 90f;

            // Update vertical rotation
            float camVerticalRot = plrContext.m_player.CameraVerticalRotation;
            camVerticalRot -= lookInput.y;
            plrContext.m_player.CameraVerticalRotation = Mathf.Clamp(camVerticalRot, kMinCameraRotation, kMaxCameraRotation);

            // Rotate plr vertically
            //plrContext.m_camTransform.eulerAngles = Vector3.right * camVerticalRot;
            Vector3 eulerAngles = plrContext.m_camTransform.eulerAngles;
            eulerAngles.x = camVerticalRot;
            plrContext.m_camTransform.eulerAngles = eulerAngles;

            // Rotate plr (and camera since its a child of plr) horizontally
            plrContext.m_owner.transform.Rotate(Vector3.up * lookInput.x);

            // Make sure z is ALWAYS 0
            eulerAngles = plrContext.m_camTransform.eulerAngles;
            eulerAngles.z = 0;
            plrContext.m_camTransform.eulerAngles = eulerAngles;
        }
    }
}
