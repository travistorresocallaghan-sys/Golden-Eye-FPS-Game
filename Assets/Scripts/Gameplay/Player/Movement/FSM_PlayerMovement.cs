using FSM;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    public class FSM_PlayerMovement : FiniteStateMachine
    {
        [Header("References")]
        [SerializeField] private PlayerContext m_context;
        [SerializeField] private Transform m_playerCamera;

        /////////////////////////////////////////
        // Awake() - initializes the state machine
        /////////////////////////////////////////
        private void Awake()
        {
            // Initialize context, since for this class we reuse one context
            m_context = new PlayerContext();
            m_context.m_owner = this.gameObject;
            m_context.m_camTransform = m_playerCamera;

            // Add components
            this.TryGetComponent(out m_context.m_animator);
            this.TryGetComponent(out m_context.m_charController);
            this.TryGetComponent(out m_context.m_player);

            InitializeStateMachine();
        }

        /////////////////////////////////////////
        // Start() - call OnEnter for current state
        /////////////////////////////////////////
        private void Start()
        {
            OnStart();
        }

        /////////////////////////////////////////
        // FixedUpdate() - update current state & transition if ready
        /////////////////////////////////////////
        private void FixedUpdate()
        {
            OnUpdate();
        }

        /////////////////////////////////////////
        // InitializeStateMachine - Initialize this machine - only need to call once
        /////////////////////////////////////////
        override public void InitializeStateMachine()
        {
            if (m_reusableStateDictionary == null)
            {
                Debug.LogError("Player Movement has no State Dictionary Class Ref");
                return;
            }

            // Initiazes a dictionary of all state references set in editor
            m_reusableStateDictionary.InitializeDictionary();

            // Initialize and enter initial state
            m_currentState = m_reusableStateDictionary.StateDictionary[m_initialState.GetStateId()];

            // Initilize current state if not yet initalized
            if (m_currentState.IsInitialized == false)
                m_currentState.Initialize(m_context);
        }

        /////////////////////////////////////////
        // SetInputDevice() - Set input device in context to input device of this plr
        /////////////////////////////////////////
        public void SetInputDevice(InputDevice playerDevice)
        {
            m_context.m_inputDevice = playerDevice;
            m_context.m_player.PlayerInputDevice = playerDevice;
        }

        /////////////////////////////////////////
        // CreateContext() - Create player context
        /////////////////////////////////////////
        public override Context CreateContext()
        {
            // Return our already existing context
            return m_context;
        }

        public class PlayerContext : Context
        {
            public CharacterController m_charController;
            public Animator m_animator;
            public InputDevice m_inputDevice;
            public Player m_player;
            public Transform m_camTransform;
        }

    }
}
