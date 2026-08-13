using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;

[System.Serializable]
public class PlayerConfigManager : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionAsset m_playerActionAsset;
    [SerializeField] private PlayerInputManager m_inputManager;

    [Header("Player Configs")]
    [SerializeField] private GameObject m_playerConfigPrefab; //  Prefab of player config
    [SerializeField] private List<PlayerConfig> m_playerConfigs; // List of all player configurations
    private int m_nextId = 0; // Id to assign to next config

    private static PlayerConfigManager m_instance; // Singleton
    public static PlayerConfigManager Instance => m_instance; // Singleton Property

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
        newConfig.Player = new PlayerInput();
        newConfig.Player.actions = m_playerActionAsset;

        // Increment id
        m_nextId++;

        // Add config to list of configs
        m_playerConfigs.Add(newConfig);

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
        //m_inputManager.player

    }

    public void DisableSplitScreen()
    {
        m_inputManager.splitScreen = true;

    }


}
