using FSM;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;
using Core;

[CreateAssetMenu(fileName = "FSM/Transitions/OnInputEvent", menuName = "FSM/DefaultTransitions/OnInputEvent")]
public class Transition_OnInputEvent : Transition
{
    // To Do:
    // [] Have serialized member vars here for what inputEventName/type to transition w/
    // [] Add listeners in initialize
    // [] Remove listeners on transition
    // NOTE: m_doTransition WILL cause errors. it needs to be in a dictionary for each input device to be used safely
    //private Dictionary<InputDevice, >
    [SerializeField] private string m_inputActionName;
    [SerializeField] private InputManager.EInputEventType m_inputType;

    public override bool Initialize(FiniteStateMachine.Context context)
    {
        

        return true;
    }

    public override bool CheckForTransition(FiniteStateMachine.Context context)
    {
        if (m_doTransition)
        {
            m_doTransition = false;
            return true;
        }

        // Return if all transitions successfully transitioned
        return false;
    }

    private void OnInputReceived()
    {
        m_doTransition = true;
    }

}
