using UnityEngine;
using Core;
using FSM;
using Player;

// To Do:
// [] Get walking working

namespace Gameplay
{
    [CreateAssetMenu(fileName = "FSM/State/PlayerMovement/Walk", menuName = "FSM/PlayerMovement/States/Walk")]
    public class State_Walk : State_PlayerMovement
    {
        [SerializeField] private float m_moveSpeed;

        public override void OnUpdate(FiniteStateMachine.Context context)
        {
            FSM_PlayerMovement.PlayerContext plrContext = context as FSM_PlayerMovement.PlayerContext;
            Move(plrContext, m_moveSpeed);

            Look(plrContext);
        }        
    }
}
