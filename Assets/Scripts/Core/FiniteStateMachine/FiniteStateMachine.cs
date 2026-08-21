using UnityEngine;

//Base class of a Finite State Machine
//Provides basic functionality

namespace FSM
{
    public class FiniteStateMachine : MonoBehaviour
    {
        [SerializeField] protected bool m_logStatesOnEnter = false;
        [SerializeField] protected bool m_logTransitions = false;
        //This is a public property so interited FSMs can change it when initializing
        public StateFactory Factory { get; set; }

        [Tooltip("This is not required. Can be used to add reusable states to FSM.")]
        [SerializeField] protected StateReferenceDictionary m_reusableStateDictionary;

        [Header("State Info")]
        [SerializeField] protected FSM_State m_currentState;

        [SerializeField] protected FSM_State m_previousStateType;
        [Space]
        [SerializeField] protected FSM_State m_initialState;

        // Return current type of state
        //public FSM_State.StateType CurrentStateType
        //{
        //    get
        //    {
        //        if (m_currentState == null)
        //        {
        //            return FSM_State.StateType.None;
        //        }
        //        else
        //        {
        //            return m_currentState.TypeOfState;
        //        }
        //    }
        //}

        public int CurrentStateId
        {
            get
            {
                if (m_currentState == null)
                {
                    return FSM_State.InvalidStateId;
                }
                else
                {
                    return m_currentState.GetStateId();
                }
            }

        }


        /////////////////////////////////////////
        //InitializeStateMachine - Initialize this machine - only need to call once
        /////////////////////////////////////////
        virtual public void InitializeStateMachine()
        {
            Context context = CreateContext();

            //initialize and enter initial state
            m_currentState = Factory.CreateState(m_initialState.GetStateId(), context);

            // Enter state            
            m_currentState.OnEnter(context);
        }


        /////////////////////////////////////////
        //OnStart - when game starts
        /////////////////////////////////////////
        public void OnStart()
        {
            Context context = CreateContext();
            m_currentState.OnEnter(context); // 2.
            if (m_currentState.InitializeTransitions(context) == false)
            {
                Debug.LogWarning("Failed to initialize transitions");
            }
        }


        /////////////////////////////////////////
        //OnUpdate - update state every frame
        /////////////////////////////////////////
        virtual public void OnUpdate()
        {
            Context context = CreateContext();

            //update current state
            m_currentState.OnUpdate(context);

            //if a req was met to transition to another state, do it.
            Transition transition = m_currentState.GetTransitionToDo(context);
            if (transition != null)
            {
                if (m_logTransitions)
                {
                    Debug.Log(transition);
                }

                FSM_State transitionToState;

                //if we have a reausable state that we can transition to, use that
                if (m_reusableStateDictionary != null &&
                    m_reusableStateDictionary.StateDictionary.ContainsKey(transition.TransitionTo.GetStateId()))
                {
                    transitionToState = m_reusableStateDictionary.StateDictionary[transition.TransitionTo.GetStateId()];
                }
                else
                {
                    //otherwise, create a new state with state factory
                    transitionToState = Factory.CreateState(transition.TransitionTo.GetStateId(), context);
                }

                ChangeToState(transitionToState);
            }
        }

        /////////////////////////////////////////
        //OnInitialize - Initialize a state
        /////////////////////////////////////////
        virtual public void OnInitialize()
        {
            Context context = CreateContext();

            //don't need to reinitialize
            if (m_currentState.IsInitialized)
                return;

            //if instance is shared, current state is a ref to the instance, else its a new instance
            //NOTE: the new instance is not shown in the file hierarchy, just in the current state field
            m_currentState.Initialize(context);
        }


        /////////////////////////////////////////
        //ChangeToState - changes state to new state
        /////////////////////////////////////////
        virtual public void ChangeToState(FSM_State newState)
        {
            //exit current state
            OnExit();

            //set prev state to the type we just were
            m_previousStateType = m_currentState;

            //destroy current state if its a copy
            if (m_currentState.IsShared == false)
                Destroy(m_currentState);

            //null state = go to prev state
            if (newState == null)
            {
                Context context = CreateContext();
                m_currentState = Factory.CreateState(m_previousStateType.GetStateId(), context);

                if (m_currentState.InitializeTransitions(context) == false)
                {
                    Debug.LogWarning("Failed to initialize transitions");
                }
            }

            //set new state
            m_currentState = newState;

            //initialize & start new state
            OnInitialize(); // (will create scriptable object for state if needed)
            OnStart();

            // Log entered state if ticked to true
            if (m_logStatesOnEnter)
            {
                // Handle null state
                if (m_currentState == null)
                {
                    Debug.LogWarning("No current state");
                    return;
                }

                Debug.Log($"{m_currentState.ToString()}: {m_currentState.GetStateId()}");
            }
        }


        /////////////////////////////////////////
        //OnExit - if state needs to do stuff on exit
        /////////////////////////////////////////
        virtual public void OnExit()
        {
            Context context = CreateContext();
            m_currentState.OnExit(context);
        }


        /////////////////////////////////////////
        //CreateContext - Create a context for the FMS - defaults to an empty context w/ no data
        /////////////////////////////////////////
        public virtual Context CreateContext() { return new Context(); }

        /////////////////////////////////////////
        //Context Class - Create children of this class for different FMS's and add data to pass to states
        /////////////////////////////////////////
        public class Context
        {
            //only contains owner
            public GameObject m_owner;
        }
    }

}