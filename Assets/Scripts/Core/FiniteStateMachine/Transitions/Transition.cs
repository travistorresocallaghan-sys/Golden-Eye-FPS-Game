using UnityEngine;

////////////////////////////
// Transition.cs
// Transition Base Class
////////////////////////////

namespace FSM
{
    public abstract class Transition : ScriptableObject
    {
        // Ref to state that we are currently in
        [SerializeField] private FSM_State m_currentState = null;
        // State to transition to
        [SerializeField] protected FSM_State m_transitionTo;
        // Is it time to transition
        [SerializeField] public bool m_doTransition = false;
        // Is this transition reusable
        [SerializeField] public bool m_isReusable = false;

        [Tooltip("Higher priority transitions are prioritized.")]
        [SerializeField] private int m_priority = 0;

        //Properties
        public FSM_State CurrentState
        {
            get { return m_currentState; }
            set { m_currentState = value; }
        }
        public FSM_State TransitionTo
        {
            get { return m_transitionTo; }
            set { m_transitionTo = value; }
        }
        public bool DoTransition => m_doTransition;
        public int Priority => m_priority;

        public abstract bool Initialize(FiniteStateMachine.Context context);

        //Return true if we should transition to next state
        public abstract bool CheckForTransition(FiniteStateMachine.Context context);

        ///////////////////////////
        // Reset m_doTransition OnEnable
        ///////////////////////////
        protected virtual void OnEnable()
        {
            m_doTransition = false;
        }
    }


}
