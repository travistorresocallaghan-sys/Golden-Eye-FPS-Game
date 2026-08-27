using System.Collections.Generic;
using UnityEngine;

//State is a C# class that exists inside of agent

namespace FSM
{
    public class FSM_State : ScriptableObject
    {
        #region State Id
        //////////////////
        // State Id:
        // - Used to identify and differentiate states within state ref dictionary
        //////////////////

        // Dictionary of all state ids
        protected static Dictionary<object, int> sIdsDictionary;
        protected static int sNextStateId = 0;
        public static int InvalidStateId { get { return -1; } }


        #endregion

        [SerializeField] protected bool m_isInitialized = false;
        [SerializeField] protected bool m_isShared = false;

        //list of transitions to check for every update
        [SerializeField] protected List<Transition> m_transitions = new();
        //[SerializeField] protected StateType m_type;

        //public StateType TypeOfState { get { return m_type; } set { m_type = value; } }

        //Properties
        public bool IsInitialized => m_isInitialized;
        public bool IsShared => m_isShared;

        public List<Transition> Transitions => m_transitions;

        virtual public void Initialize(FiniteStateMachine.Context context) { }

        virtual public void OnEnter(FiniteStateMachine.Context context) { }

        virtual public void OnUpdate(FiniteStateMachine.Context context) { }

        virtual public void OnExit(FiniteStateMachine.Context context) { }

        //Return transition to do, returns null if none
        public Transition GetTransitionToDo(FiniteStateMachine.Context context)
        {
            // Default highest priority transition to null
            Transition highestPrioritySuccess = null;


            for (int i = 0; i < m_transitions.Count; i++)
            {
                Transition transition = m_transitions[i];

                //this transition was true, so we transition with it
                if (transition.CheckForTransition(context) == true)
                {
                    // Update highest priority transition if theres a new one
                    if (highestPrioritySuccess == null)
                        highestPrioritySuccess = transition;
                    else if (transition.Priority > highestPrioritySuccess.Priority)
                        highestPrioritySuccess = transition;
                }
            }

            // Clean up transitions if transitioning
            if (highestPrioritySuccess != null)
                CleanUpTransitions(context);

            // Return the highest priority transition thats successful (defaults to null)
            return highestPrioritySuccess;
        }

        public bool InitializeTransitions(FiniteStateMachine.Context context)
        {
            bool totalSuccess = true;

            foreach (Transition transition in m_transitions)
            {
                // Ignore already initialized transitions
                if (transition.IsInitialized)
                    continue;

                bool success = transition.Initialize(context);
                if (success == false)
                    totalSuccess = false;
            }

            return totalSuccess;
        }

        //////////////////////////
        // CleanUpTransitions() - Clean up all transitions. Context gives plr data. Used after transitioning.
        //////////////////////////
        private void CleanUpTransitions(FiniteStateMachine.Context context)
        { 
            foreach (Transition transition in m_transitions)
            {
                transition.CleanUp(context);
            }
        }

        #region State Id Functions

        protected int GenerateStateId()
        {
            // Get state id to return and increment next id
            int newId = sNextStateId;
            sNextStateId++;
            return newId;
        }
        
        public int GetStateId()
        {
            // Make sure there is an ids dictionary
            if (sIdsDictionary == null)
                sIdsDictionary = new();

            // this.GetType() returns MOST derived type            
            if (sIdsDictionary.ContainsKey(this.GetType()))
            {
                // Return existing id
                return sIdsDictionary[this.GetType()];
            }
            else
            {
                // No id exists, so generate a new one
                int newId = GenerateStateId();

                // Add new id to dictionary
                sIdsDictionary.Add(this.GetType(), newId);

                // Return the new id
                return newId;
            }
        }
        
        #endregion
    }



}
