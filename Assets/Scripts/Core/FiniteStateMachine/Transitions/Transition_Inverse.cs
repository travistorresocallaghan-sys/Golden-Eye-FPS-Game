using UnityEngine;

//////////////////////////////
// TransitionInverse.cs
// Return the inverse of a transition's result.
//////////////////////////////

namespace FSM
{
    [CreateAssetMenu(fileName = "FSM/Transitions/InverseTransition", menuName = "FSM/DefaultTransitions/InverseTransition")]
    public class Trasition_Inverse : Transition
    {
        [SerializeField] private Transition m_transitionToInverse;

        public override bool Initialize(FiniteStateMachine.Context context)
        {
            if (m_transitionToInverse == null)
            {
                Debug.LogError("No transition to inverse selected.");
                return false;
            }

            bool transitionInitSuccess = m_transitionToInverse.Initialize(context);
            if (transitionInitSuccess)
                m_isInitialized = true;

            return m_isInitialized;
        }


        public override bool CheckForTransition(FiniteStateMachine.Context context)
        {
            if (m_transitionToInverse == null)
                return false;

            return !m_transitionToInverse.CheckForTransition(context);
        }
    }
}

