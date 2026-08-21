using FSM;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Player;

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
        // Dictionary of plr device : walkDir
        private Dictionary<InputDevice, Vector2> m_walkDirectionsDictionary = new();

        protected void Move(FSM_PlayerMovement.PlayerContext plrContext, float walkSpeed)
        {
            if (plrContext.m_inputDevice == null)
            {
                // If plr has no input device, wait for one.
                Debug.LogWarning("No input device");
                return;
            }
            else if (m_walkDirectionsDictionary.ContainsKey(plrContext.m_inputDevice) == false)
            {
                // If player has no value in dictionary, add default value to dictionary
                m_walkDirectionsDictionary.Add(plrContext.m_inputDevice, Vector2.zero);

                return;
            }
            // Else if player already has a walkDir value, walk.
            Transform plrTransform = plrContext.m_owner.transform;

            // Goals:
            // 1[X] Log move direction
            // 2[X] Move player position regardless of rotation/speed
            // 3[X] Move player w/ correct speed
            // 4[] Move player according to forward rotation of plr

            // Get walk dir from dictionary
            Vector2 walkDir = m_walkDirectionsDictionary[plrContext.m_inputDevice];

            // Get input direction from input & orientation (relative to player)        
            Vector3 moveDir = (plrTransform.right * walkDir.x) + (plrTransform.forward * walkDir.y);
            moveDir.Normalize();
            moveDir *= walkSpeed;

            Debug.Log($"Move Dir: {moveDir}");

            // NOTE: SimpleMove() is just Move() w/ gravity, and ignores Y-axis velocity
            bool onGround = plrContext.m_charController.SimpleMove(moveDir);
        }

        protected void Look(FSM_PlayerMovement.PlayerContext plrContext, float rotSpeed)
        {
            // Receive input

            // Rotate player based on input on X-axis

            // Rotate camera based on input on Y-axis

        }

        protected void OnMoveInput(InputAction.CallbackContext context)
        {
            Vector2 walkDir = context.ReadValue<Vector2>();
            InputDevice plrDevice = context.control.device;

            // Get device used by plr walking

            // Update dictionary
            if (m_walkDirectionsDictionary.ContainsKey(plrDevice))
            {
                m_walkDirectionsDictionary[plrDevice] = walkDir;
            }
            else
            {
                m_walkDirectionsDictionary.Add(plrDevice, walkDir);
            }

            //[X] 1. Make sure we can receive input
            //[X] 2. Log direction we walk in
            //[X] 3. Store walk direction for each plr
            //[] 4. Walk in direction on update using base class Move()
            //[] 5. Also call Look()
        }

        //////////////////////
        //// RemoveDeviceFromDictionary() - Remove an individual
        //////////////////////
        //protected void RemoveDeviceFromDictionary(InputDevice device)
        //{
        //    if (m_walkDirectionsDictionary.ContainsKey(device))
        //    {
        //        m_walkDirectionsDictionary.Remove(device);
        //    }
        //}

        ////////////////////
        // OnDisable() - Clear dictionary
        ////////////////////
        private void OnDisable()
        {
            Debug.Log("Cleared dictionary");
            m_walkDirectionsDictionary.Clear();
        }
    }
}
