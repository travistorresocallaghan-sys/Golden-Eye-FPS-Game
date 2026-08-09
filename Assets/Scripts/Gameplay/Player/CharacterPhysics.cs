using UnityEngine;

/////////////////////
// CharacterPhysics.cs
// Travis Torres-O'Callaghan
/////////////////////

// CharacterPhysics allow for characters to move w/ velocity every frame, and add acceleration to
// change velocty over time. Velocity on its own does not change.

[RequireComponent(typeof(CharacterController))]
public class CharacterPhysics : MonoBehaviour
{
    [Header("Physics")]
    [Tooltip("Velocity to move (in direction of forward vector)")]
    [SerializeField] private Vector3 m_velocity;
    [Tooltip("Acceleration to add to velocity")]
    [SerializeField] private Vector3 m_acceleration;
    // [Tooltip("Max accelaration on the X and Z axis per Update call")]
    // [SerializeField] private float m_maxAccelerationXZ = 1;
    // [Tooltip("Max accelaration on Y axis per Update call")]
    // [SerializeField] private float m_maxAccelerationY = 2;

    [Header("References")]
    [SerializeField] private CharacterController m_controller;
    [SerializeField] private Transform m_transform;

    public Vector3 Velocity { get; set; }
    public Vector3 Acceleration { get; set; }

    private void Update()
    {
        // Calculate acceleration to add
        // Add acceleration
        // Remove added acceleration from total acceleration


        // Move based on velocity
        Vector3 movement = m_velocity * Time.deltaTime;
        m_controller.Move(movement);
    }

    public void AddVelocity(Vector3 velocityToAdd)
    {
        m_velocity += velocityToAdd;
    }

    public void AddAcceleration(Vector3 accelerationToAdd)
    {
        m_acceleration += accelerationToAdd;
    }

    public void Stop()
    {
        // Stop all movement
        m_velocity = Vector3.zero;
        m_acceleration = Vector3.zero;
    }    


}
