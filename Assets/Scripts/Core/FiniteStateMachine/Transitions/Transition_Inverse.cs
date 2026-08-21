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

            return m_transitionToInverse.Initialize(context);
        }


        public override bool CheckForTransition(FiniteStateMachine.Context context)
        {
            if (m_transitionToInverse == null)
                return false;

            return !m_transitionToInverse.CheckForTransition(context);
        }
    }
}

