using System;
using UnityEngine;
using Core;

/////////////////////////////////////
// Player.cs
// Travis Torres-O'Callaghan
/////////////////////////////////////

// The player class for each player object. Contains player data
namespace Player
{
    public class Player : MonoBehaviour
    {
        [SerializeField] private string m_moveActionName;
        [SerializeField] private Vector2 m_moveDirection;

        // Team m_team; enum

        // THIS IS BAD - MOVE TO FSM

        //private void Start()
        //{
        //    InputManager.Instance.AddListenerToInput(m_moveActionName, OnMove, InputManager.EInputEventType.Updated);
        //    InputManager.Instance.AddListenerToInput(m_moveActionName, OnMove, InputManager.EInputEventType.Completed);
        //}
        //
        //private void OnMove(UnityEngine.InputSystem.InputAction.CallbackContext context)
        //{
        //    m_moveDirection = context.ReadValue<Vector2>();
        //    //Debug.Log(m_moveDirection);
        //
        //    // Move in move direction
        //    GetComponent<CharacterPhysics>().Velocity = m_moveDirection;
        //}
    }
}