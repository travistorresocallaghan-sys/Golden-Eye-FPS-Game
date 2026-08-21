using System.Collections.Generic;
using UnityEngine;

namespace FSM
{
    [CreateAssetMenu(fileName = "FSM/State/StateReferenceDictionary", menuName = "FSM/StatesReferenceDictionary")]
    public class StateReferenceDictionary : ScriptableObject
    {
        // List of states to fill out in editor
        [SerializeField] private List<FSM_State> m_stateReferenceList;

        // Public dictionary property for other scripts to access
        public Dictionary<int, FSM_State> StateDictionary { get; } = new();

        //Initialize Dictionary
        public void InitializeDictionary()
        {
            foreach (FSM_State s in m_stateReferenceList)
            {
                // Add state to dictionary if not already in dictionary
                if (StateDictionary.ContainsKey(s.GetStateId()) == false)
                {
                    StateDictionary.Add(s.GetStateId(), s);
                }
            }
        }
    }
}


