using UnityEngine;
using System.Collections.Generic;

//////////////////////////////
// TransitionAnd.cs
// Return true if all transition reqs are met
//////////////////////////////

namespace FSM
{
    [CreateAssetMenu(fileName = "FSM/Transitions/And", menuName = "FSM/DefaultTransitions/And")]
    public class Trasition_And : Transition
    {
        [SerializeField] private List<Transition> m_transitions = new();

        public override bool Initialize(FiniteStateMachine.Context context)
        {
            if (m_transitions.Count == 0)
            {
                Debug.LogError("No transition to check reqs of.");
                return false;
            }

            bool allSuccess = true;

            // Initialize all transitions
            foreach (Transition transition in m_transitions)
            {
                bool success = transition.Initialize(context);

                if (success == false)
                    allSuccess = false;
            }

            // Return if any transitions were unsuccessfully initialized
            m_isInitialized = allSuccess;
            return allSuccess;
        }

        public override bool CheckForTransition(FiniteStateMachine.Context context)
        {
            // Initialize all transitions
            foreach (Transition transition in m_transitions)
            {
                bool success = transition.CheckForTransition(context);

                if (success == false)
                    return false;
            }

            // Return if all transitions successfully transitioned
            return true;
        }
    }
}

