using Core;
using System.Collections.Generic;
using TMPro;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Multiplayer;

/////////////////////////////////////
// ConnectPlayersController.cs
// Travis Torres-O'Callaghan
/////////////////////////////////////
//
// Controls UI screen of player connection
//
//////////////////////////////////////////

namespace Ui
{
    public class ConnectPlayersController : MonoBehaviour
    {
        [SerializeField] private string m_sceneNameAfterConnection;

        [Header("References")]
        [SerializeField] private Image m_leftArrow;
        [SerializeField] private Image m_rightArrow;
        [SerializeField] private TextMeshProUGUI m_playerCountText;
        [Space]
        [SerializeField] private GameObject m_playerCountPanel;
        [SerializeField] private GameObject m_connectPlayersPanel;

        [Header("Player Connect Ui")]
        [SerializeField] private List<GameObject> m_playerUis = new();
        [SerializeField] private int m_playerIndexToConnect = 0;
        [Space]
        [SerializeField] private TextMeshProUGUI m_dotsText;
        [SerializeField] private float m_dotChangeTime = 0.75f;
        private float m_dotTimer = 0f;

        [Space]
        [SerializeField] private Sprite m_keyboardSprite;
        [SerializeField] private Sprite m_gamepadSprite;

        [Header("Player Count Info")]
        [SerializeField] private int m_playerCount = 1;
        [SerializeField] private int m_maxPlayersCount = 4;

        [Header("Input")]
        [SerializeField] private string m_navigateInputName;
        [SerializeField] private string m_confirmInputName;
        [Space]
        [SerializeField] private string m_connectPlayerInputName;
        [SerializeField] private InputManager.EInputEventType m_inputType = InputManager.EInputEventType.Started;

        private void Start()
        {
            OnPlayerCountChanged();

            // Register input events for selecting player count and continuing to player connection
            InputManager.Instance.AddListenerToInput(m_navigateInputName, OnInputReceived, m_inputType);
            InputManager.Instance.AddListenerToInput(m_confirmInputName, OnPlayerCountConfirmed, m_inputType);
        }

        private void Update()
        {
            // Only update if on Connect Players screen
            if (m_connectPlayersPanel.activeInHierarchy == false)
                return;

            UpdateLoadingDots();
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

            m_maxPlayersCount = m_playerCount;

            // Remove listeners from previous panel
            InputManager.Instance.RemoveListener(m_navigateInputName, OnInputReceived, m_inputType);
            InputManager.Instance.RemoveListener(m_confirmInputName, OnPlayerCountConfirmed, m_inputType);

            // Add listeners for player connection panel
            InputManager.Instance.AddListenerToInput(m_connectPlayerInputName, OnNewPlayerConnected, m_inputType);
        }

        public void OnNewPlayerConnected(InputAction.CallbackContext context)
        {
            // To Do: Check if player trying to connect is already connected
            InputDevice device = context.control.device;

            // Make sure device isn't already connected
            for (int i = 0; i < m_playerIndexToConnect; i++)
            {
                // Player ids start at 1 instead of 0
                int playerId = i + 1;
            
                // Don't allow a device to connect twice
                if (PlayerConfigManager.Instance.GetPlayerConfig(playerId).Device == device)
                {
                    Debug.Log("Device is already connected");
                    return;
                }
            }

            // Update player image to be correct image for device
            if (device is Keyboard)
            {
                SetPlayerSprite(m_keyboardSprite);
            }
            else if (device is Gamepad)
            {
                SetPlayerSprite(m_gamepadSprite);
            }
            
            PlayerConfig config = PlayerConfigManager.Instance.CreatePlayerConfig();
            config.Device = device;

            m_playerIndexToConnect++;

            // If all players are connected, load next scene
            if (m_playerIndexToConnect >= m_playerCount)
            {
                StartCoroutine(LoadNextScene());
            }

        }

        private IEnumerator LoadNextScene()
        {
            var asyncLoad = SceneManager.LoadSceneAsync(m_sceneNameAfterConnection);

            // Wait until async scene is loaded
            while (asyncLoad.isDone == false)
            {
                // Remove input event for connecting device
                InputManager.Instance.RemoveListener(m_connectPlayerInputName, OnNewPlayerConnected, m_inputType);

                // Enable split screen, and transition to next scene
                PlayerConfigManager.Instance.EnableSplitScreen();
                yield return null;
            }
        }

        private void UpdateLoadingDots()
        {
            // Timer logic
            m_dotTimer += Time.deltaTime;
            if (m_dotTimer < m_dotChangeTime)
                return;

            m_dotTimer = 0f;

            // Hide loading dots for already loaded players
            for (int i = 0; i < m_playerIndexToConnect; i++)
            {
                TextMeshProUGUI previousDots = GetDotsTextRenderer(m_playerUis[i]);
                previousDots.text = "";
            }

            // Get Text Renderer of player being connected's UI
            GameObject playerUi = m_playerUis[m_playerIndexToConnect];
            playerUi.SetActive(true);
            m_dotsText = GetDotsTextRenderer(playerUi);

            // Update dot UI
            if (m_dotsText.text.Length == 1)
                m_dotsText.text = "..";
            else if (m_dotsText.text.Length == 2)
                m_dotsText.text = "...";
            else
                m_dotsText.text = ".";

        }

        private TextMeshProUGUI GetDotsTextRenderer(GameObject parentObject)
        {
            Transform dots = parentObject.transform.Find("WaitingText");
            return dots.gameObject.GetComponent<TextMeshProUGUI>();
        }

        private void SetPlayerSprite(Sprite sprite)
        {
            Image img = m_playerUis[m_playerIndexToConnect].GetComponent<Image>();

            // Make player icon fully visible and white
            img.color = new(255, 255, 255, 255);

            // Set sprite
            img.sprite = sprite;
        }
    }
}

