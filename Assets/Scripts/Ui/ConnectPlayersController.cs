using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;
using Core;

namespace Ui
{
    public class ConnectPlayersController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Image m_leftArrow;
        [SerializeField] private Image m_rightArrow;
        [SerializeField] private TextMeshProUGUI m_playerCountText;
        [Space]
        [SerializeField] private GameObject m_playerCountPanel;
        [SerializeField] private GameObject m_connectPlayersPanel;

        [Header("Player Count Info")]
        [SerializeField] private int m_playerCount = 1;
        [SerializeField] private int m_maxPlayersCount = 4;

        [Header("Input")]
        [SerializeField] private string m_navigateInputName;
        [SerializeField] private string m_confirmInputName;
        [SerializeField] private InputManager.EInputEventType m_inputType = InputManager.EInputEventType.Started;

        private void Start()
        {
            OnPlayerCountChanged();

            // Register input events for selecting player count and continuing to player connection
            InputManager.Instance.AddListenerToInput(m_navigateInputName, OnInputReceived, m_inputType);
            InputManager.Instance.AddListenerToInput(m_confirmInputName, OnPlayerCountConfirmed, m_inputType);
        }

        private void OnDestroy()
        {
            InputManager.Instance.RemoveListener(m_navigateInputName, OnInputReceived, m_inputType);
        }

        //////////////////////
        // OnPlayerCountChanged()
        // - Update UI, and keep player count in range.
        //////////////////////
        private void OnPlayerCountChanged()
        {
            // By default, show both arrows
            m_leftArrow.gameObject.SetActive(true);
            m_rightArrow.gameObject.SetActive(true);

            if (m_playerCount <= 1)
            {
                // Hide left arrow and make sure player count doesn't go below 1
                m_playerCount = 1;
                m_leftArrow.gameObject.SetActive(false);
            }
            else if (m_playerCount >= m_maxPlayersCount)
            {
                // Hide right arrow and make sure player count doesn't go above max
                m_playerCount = m_maxPlayersCount;
                m_rightArrow.gameObject.SetActive(false);
            }

            // Update player count UI
            m_playerCountText.text = m_playerCount.ToString();
        }

        //////////////////////
        // OnInputReceived()
        // - Update player count, and update UI
        //////////////////////
        private void OnInputReceived(InputAction.CallbackContext context)
        {
            Vector2 navigationInput = context.ReadValue<Vector2>();
            Debug.Log(navigationInput);

            // Use X-Coordinate to determine what to add to player count
            if (navigationInput.x > 0)
                m_playerCount++;
            else if (navigationInput.x < 0)
                m_playerCount--;

            // Keep player count in range & update UI
            OnPlayerCountChanged();
        }

        //////////////////////
        // OnPlayerCountConfirmed()
        // - Remove input listeners from player count panel, and move to connecting player panel
        //////////////////////
        private void OnPlayerCountConfirmed(InputAction.CallbackContext context)
        {
            m_playerCountPanel.SetActive(false);
            m_connectPlayersPanel.SetActive(true);

            // Remove listeners from previous panel
            InputManager.Instance.RemoveListener(m_navigateInputName, OnInputReceived, m_inputType);
            InputManager.Instance.RemoveListener(m_confirmInputName, OnPlayerCountConfirmed, m_inputType);

            // Add listeners for player connection panel
            //InputManager.Instance.AddListenerToInput(m_)
        }

        public void OnNewPlayerConnected()
        {
            Debug.Log("Player Connected!");

        }


    }
}

