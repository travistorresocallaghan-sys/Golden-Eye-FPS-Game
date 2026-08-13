using UnityEngine;
using UnityEngine.InputSystem;

[System.Serializable]
public class PlayerConfig
{
    [SerializeField] private int m_id;
    [SerializeField] private bool m_isConnected = false;
    [SerializeField] private PlayerInput m_player;

    // Properties
    public int Id { get { return m_id; } set { m_id = value; } }
    public bool IsConnected { get { return m_isConnected; } set { m_isConnected = value; } }
    public PlayerInput Player { get { return m_player; } set { m_player = value; } }

}
