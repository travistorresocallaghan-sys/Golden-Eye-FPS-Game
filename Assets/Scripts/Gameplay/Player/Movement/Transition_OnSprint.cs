using FSM;
using UnityEngine;

namespace Player
{
    [CreateAssetMenu(fileName = "FSM/Transitions/OnSprint", menuName = "FSM/PlayerMovement/Transitions/OnSprint")]
    class Transition_OnSprint : Transition
    {
        public override bool CheckForTransition(FiniteStateMachine.Context context)
        {
            // Cast Context to PlayerContext
            FSM_PlayerMovement.PlayerContext plrContext = context as FSM_PlayerMovement.PlayerContext;
            if (plrContext == null)
            {
                Debug.LogError("Player context required");
                return false;
            }

            // Return value of IsSprinting
            return plrContext.m_player.IsSprinting;
        }
    }
}
