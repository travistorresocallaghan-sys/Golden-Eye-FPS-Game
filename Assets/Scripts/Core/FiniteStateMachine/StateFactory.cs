using System.Collections.Generic;
using UnityEngine;
using static FSM.FSM_State;

namespace FSM
{
    public class StateFactory : MonoBehaviour
    {
        [Header("Shared References")]
        [SerializeField] private List<FSM_State> m_sharedStatesList;

        // Dictionary of State id : State ref
        private Dictionary<int, FSM_State> m_sharedStateMap;

        private void Awake()
        {
            //NEED TO SEED RNG SOMEWHERE ELSE (Main menu probably)
            //this only gets called once, so we can seed rng with the current time
            //UnityEngine.Random.InitState((int)System.DateTime.Now.Ticks);

            //add all shared states from list to hash set
            foreach (FSM_State state in m_sharedStatesList)
            {
                m_sharedStateMap.Add(state.GetStateId(), state);
            }

            return;

        }

        ///////////////////
        // Create State
        ///////////////////
        public virtual FSM_State CreateState(int stateId, FiniteStateMachine.Context context)
        {
            if (m_sharedStateMap.ContainsKey(stateId))
                return m_sharedStateMap[stateId];

            // If the state isn't a shared state, return null
            // Other FSM's can create their own state machines & override this to create states

            return null;
        }

    }


}