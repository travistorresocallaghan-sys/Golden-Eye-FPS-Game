using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using Multiplayer;

/////////////////////////////////////
// GameplayManager.cs
// Travis Torres-O'Callaghan
/////////////////////////////////////
//
// - Responsible for firing callbacks related to scene load/destroy and game state
// - 
//
//////////////////////////////////////////

namespace Gameplay
{
    public class GameplayManager : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameObject m_playerPrefab;
        [SerializeField] private Spawner m_playerSpawner;

        // Calls callbacks on start, begin game, game over, destroy
        [Header("Callbacks")]
        [Tooltip("Callbacks at start of scene")]
        [SerializeField] private List<UnityAction> m_callbacksOnStart = new();
        [Tooltip("Callbacks when game is going to start")]
        [SerializeField] private List<UnityAction> m_callbacksOnBeginGame = new();
        [Tooltip("Callbacks when game is over")]
        [SerializeField] private List<UnityAction> m_callbacksOnGameOver = new();
        [Tooltip("Callbacks when leaving scene")]
        [SerializeField] private List<UnityAction> m_callbacksOnDestroy = new();
        public static GameplayManager Instance { get; private set; }

        private void Awake()
        {
            // Only allow 1 gameplay manager at a time
            if (Instance == null)
            {
                Instance = this;
            }
        }

        private void Start()
        {
            SetUpPlayers();

            foreach (UnityAction callback in m_callbacksOnStart)
            {
                callback.Invoke();
            }
        }

        public void BeginGame()
        {
            foreach (UnityAction callback in m_callbacksOnBeginGame)
            {
                callback.Invoke();
            }
        }
        public void GameOver()
        {
            foreach (UnityAction callback in m_callbacksOnGameOver)
            {
                callback.Invoke();
            }
        }

        public void OnDestroy()
        {
            foreach (UnityAction callback in m_callbacksOnDestroy)
            {
                callback.Invoke();
            }

            Instance = null;
        }

        public void SetUpPlayers()
        {
            // This should be added to OnStart, or maybe even just do in Awake?
            int plrCount = PlayerConfigManager.Instance.PlayerCount;
            Debug.Log($"Setting up players! Num players: {plrCount}");

            // What do I want to do??
            for (int i = 0; i < plrCount; i++)
            {
                // Spawn player prefab for each player
                GameObject player = m_playerSpawner.SpawnObjectAtRandomLocation(m_playerPrefab);

                // Get player device
                int plrId = i + 1;
                InputDevice playerDevice = PlayerConfigManager.Instance.GetPlayerConfig(plrId).Device;

                // Make sure that the only device paired to the PlayerInput is the player's device
                PlayerInput input = player.GetComponent<PlayerInput>();
                StartCoroutine(SetupPlayerInput(input, playerDevice));

                // Update object name
                string name = $"Player{plrId}";
                player.name = name;
            }
        }

        private IEnumerator SetupPlayerInput(PlayerInput inputComp, InputDevice device)
        {
            if (inputComp.user.valid == false)
            {
                yield return null;
            }
        }

    }
}
