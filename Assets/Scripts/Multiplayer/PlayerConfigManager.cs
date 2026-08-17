using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;

namespace Multiplayer
{
    [System.Serializable]
    public class PlayerConfigManager : MonoBehaviour
    {
        [Header("Input")]
        [SerializeField] private InputActionAsset m_playerActionAsset;
        [SerializeField] private PlayerInputManager m_inputManager;

        [Header("Player Configs")]
        [SerializeField] private GameObject m_playerConfigPrefab; //  Prefab of player config
        [SerializeField] private Dictionary<int, PlayerConfig> m_playerConfigs = new(); // Dict (plr id : plr config)
        private int m_nextId = 0; // Id to assign to next config

        private static PlayerConfigManager m_instance; // Singleton
        public static PlayerConfigManager Instance => m_instance; // Singleton Property
        public int PlayerCount => m_playerConfigs.Count;

        private void Awake()
        {
            // Initialize singleton
            if (m_instance == null)
            {
                m_instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public PlayerConfig CreatePlayerConfig()
        {
            // Create config & give it an ID
            PlayerConfig newConfig = new();
            newConfig.Id = m_nextId;
            //newConfig.Player = new PlayerInput();
            //newConfig.Player.actions = m_playerActionAsset;

            // Increment id
            m_nextId++;

            // Add config to list of configs
            m_playerConfigs.Add(m_nextId, newConfig);

            return newConfig;
        }

        public void ResetManager()
        {
            m_nextId = 0;
            m_playerConfigs.Clear();
        }

        public void EnableSplitScreen()
        {
            m_inputManager.splitScreen = true;

            // To Do: input manager splits screen for player count

            //m_inputManager.player
        }

        public void DisableSplitScreen()
        {
            m_inputManager.splitScreen = true;
        }

        public PlayerConfig GetPlayerConfig(int id)
        {
            return m_playerConfigs[id];
        }



    }

}