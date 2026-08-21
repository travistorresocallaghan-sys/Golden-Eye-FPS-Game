using UnityEngine;
using UnityEngine.InputSystem;

/////////////////////////////////////
// InputManager.cs
// Travis Torres-O'Callaghan
/////////////////////////////////////

// Listeners are directly added to/removed from the action map
// The input manager is a singleton responsible for providing other scripts access to input.
// It does so in an event-based way by letting scripts subscribe callback functions to Input Events.

namespace Core
{
    using InputCallbackAction = System.Action<UnityEngine.InputSystem.InputAction.CallbackContext>;

    public class InputManager : MonoBehaviour
    {
        [Tooltip("Reference to action map")]
        [SerializeField] private InputActionAsset m_actions;
        [SerializeField] private bool m_logAddedListeners = true;
        [SerializeField] private bool m_logRemovedListeners = true;

        // Singleton Instance Property
        [field: SerializeField] public static InputManager Instance { get; private set; }

        public enum EInputEventType
        {
            Started,
            Updated,
            Completed,
            All // Started, Updated, and Completed. Makes code cleaner.
        }

        //////////////////////////////////////////////////
        // Awake()
        //   - Initialize Singleton
        //////////////////////////////////////////////////
        private void Awake()
        {
            if (Instance == null)
            {
                // This is first instance of the singleton
                Instance = this;
                DontDestroyOnLoad(this);
            }
            else
            {
                // Destroy object since we are trying to create a copy of singleton
                Destroy(this.gameObject);
                return;
            }

            m_actions.Enable();
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                m_actions.Disable();
            }

        }

        //////////////////////////////////////////////////
        // AddListenerToInput(actionName, callback, inputType)
        // - Add callback to inputType event
        //////////////////////////////////////////////////
        public void AddListenerToInput(string actionName, InputCallbackAction callback, EInputEventType inputType)
        {
            // Search actions asset to see if we even have actionName as an InputAction
            const bool kThrowExceptionOnFail = true;
            InputAction action = m_actions.FindAction(actionName, kThrowExceptionOnFail);

            // If actionName isn't an inputAction, log an error & quit out
            if (action == null)
            {
                Debug.LogError("Actions asset does not contain action: " + actionName);
                return;
            }

            // Add callback
            switch (inputType)
            {
                case EInputEventType.Started:
                    m_actions[actionName].started += callback;
                    break;
                case EInputEventType.Updated:
                    m_actions[actionName].performed += callback;
                    break;
                case EInputEventType.Completed:
                    m_actions[actionName].canceled += callback;
                    break;
                case EInputEventType.All:
                    m_actions[actionName].started += callback;
                    m_actions[actionName].performed += callback;
                    m_actions[actionName].canceled += callback;
                    break;
            }

            // Log add message
            if (m_logAddedListeners)
            {
                Debug.Log($"Added callback for {actionName}. ({inputType.ToString()})");
            }
        }

        //////////////////////////////////////////////////
        // RemoveListener(actionName, callback, inputType)
        // - Remove callback from inputType event
        //////////////////////////////////////////////////
        public void RemoveListener(string actionName, InputCallbackAction callback, EInputEventType inputType)
        {
            // Search actions asset to see if we even have actionName as an InputAction
            const bool kThrowExceptionOnFail = false;
            InputAction action = m_actions.FindAction(actionName, kThrowExceptionOnFail);

            // If actionName isn't an inputAction, log an error & quit out
            if (action == null)
            {
                Debug.LogError("Actions asset does not contain action: " + actionName);
                return;
            }

            // Remove callback for correct input event
            switch (inputType)
            {
                case EInputEventType.Started:
                    m_actions[actionName].started -= callback;
                    break;
                case EInputEventType.Updated:
                    m_actions[actionName].performed -= callback;
                    break;
                case EInputEventType.Completed:
                    m_actions[actionName].canceled -= callback;
                    break;
                case EInputEventType.All:
                    m_actions[actionName].started -= callback;
                    m_actions[actionName].performed -= callback;
                    m_actions[actionName].canceled -= callback;
                    break;
            }

            // Log remove message
            if (m_logRemovedListeners)
            {
                Debug.Log($"Removed callback for {actionName}. ({inputType.ToString()})");
            }
        }

        public void SetMouseActive(bool isActive)
        {
            if (isActive == false)
            {
                // Hide mouse
                Cursor.lockState = CursorLockMode.Locked;
            }
            else
            {
                // Hide mouse
                Cursor.lockState = CursorLockMode.None;
            }

            Cursor.visible = isActive;
        }

        //private void OnEnable()
        //{
        //    Debug.Log("Enabled");
        //    m_actions.Enable();
        //}
        //
        //private void OnDisable()
        //{
        //    Debug.Log("Disabled");
        //    m_actions.Disable();
        //}
        //
    }
}

