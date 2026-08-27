using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;

////////////////////////////
// Transition.cs
// Transition Base Class
////////////////////////////

namespace FSM
{
    public abstract class Transition : ScriptableObject
    {
        // Dictionary that tells if it is time to transition. InputDevice plrDevice : bool isTransitionReady
        // NOTE: InputDevice is correct for multiplr proj, but is probably not the right choice for a single plr game...
        //       since the plr can swap devices.
        private Dictionary<InputDevice, bool> m_doTransitionDictionary = new();
        // Ref to state that we are currently in
        [SerializeField] private FSM_State m_currentState = null;
        // State to transition to
        [SerializeField] protected FSM_State m_transitionTo;
        // Is this transition reusable
        [SerializeField] private bool m_isReusable = false;
        [SerializeField] protected bool m_isInitialized = false;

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
        public bool IsReusable => m_isReusable;
        public bool IsInitialized => m_isInitialized;
        public int Priority => m_priority;

        // By default, set m_isInitialized to true and return true
        public virtual bool Initialize(FiniteStateMachine.Context context)
        {
            m_isInitialized = true;
            return true;
        }

        // By default, reset m_isInitialized
        public virtual void CleanUp(FiniteStateMachine.Context context) 
        {
            m_isInitialized = false;
        }

        //Return true if we should transition to next state
        public abstract bool CheckForTransition(FiniteStateMachine.Context context);

        ///////////////////////////
        // IsTransitionReady() - Return if a plr should transition or not
        ///////////////////////////
        public bool IsTransitionReady(InputDevice plrToTransition)
        {
            // Make sure plrToTransition is a part of dictionary
            if (m_doTransitionDictionary.ContainsKey(plrToTransition) == false)
            {
                //Debug.LogWarning("Player does not have this transition");
                m_doTransitionDictionary[plrToTransition] = false;
                return false;
            }

            return m_doTransitionDictionary[plrToTransition];
        }

        ///////////////////////////
        // SetTransitionStatusOfPlayer() - Set plr's value to shouldTransition
        ///////////////////////////
        public void SetTransitionStatusOfPlayer(bool shouldTransition, InputDevice plr)
        {
            m_doTransitionDictionary[plr] = shouldTransition;
        }

        ///////////////////////////
        // OnEnable() - Clear m_doTransitionDictionary
        ///////////////////////////
        protected virtual void OnEnable()
        {
            m_doTransitionDictionary.Clear();
        }
    }


}
