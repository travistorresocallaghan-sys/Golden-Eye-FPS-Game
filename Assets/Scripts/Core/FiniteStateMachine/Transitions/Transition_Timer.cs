using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//////////////////////////////
// TransitionTimer.cs
// Transition when a timer has completed.
//////////////////////////////

namespace FSM
{
    [CreateAssetMenu(fileName = "FSM/Transitions/Timer", menuName = "FSM/DefaultTransitions/Timer")]

    public class Trasition_Timer : Transition
    {
        [SerializeField] private float m_duration;

        //Dictionary of objects with timers, so we can reuse this transition
        private Dictionary<GameObject, Coroutine> m_objectsWithTimers = new();

        public override bool Initialize(FiniteStateMachine.Context context)
        {
            StartTimer(context.m_owner);

            m_isInitialized = true;
            return true;
        }

        //Start timer is how you actually use this transition.
        private void StartTimer(GameObject obj)
        {
            if (m_objectsWithTimers.ContainsKey(obj))
            {
                Debug.LogError("Dictionary already contains object: " + obj.name);
                return;
            }

            MonoBehaviour monoBehavior = obj.GetComponent<MonoBehaviour>();
            if (monoBehavior == null)
            {
                Debug.LogError("Object has no monobehavior");
                return;
            }

            Coroutine coroutine = monoBehavior.StartCoroutine(WaitDuration(m_duration));
            m_objectsWithTimers.Add(obj, coroutine);
        }

        public void RemoveObjectFromDictionary(GameObject obj)
        {
            MonoBehaviour monoBehavior = obj.GetComponent<MonoBehaviour>();
            if (monoBehavior == null)
            {
                Debug.LogError("Object has no monobehavior");
                return;
            }

            m_objectsWithTimers.Remove(obj);
        }

        public override bool CheckForTransition(FiniteStateMachine.Context context)
        {
            if (m_objectsWithTimers.ContainsKey(context.m_owner) == false)
                return true;

            // If timer is still going, return false
            if (m_objectsWithTimers[context.m_owner] != null)
                return false;

            // Remove dictionary entry for obj and return true
            m_objectsWithTimers.Remove(context.m_owner);
            return true;
        }

        private IEnumerator WaitDuration(float duration)
        {
            yield return new WaitForSeconds(duration);
            yield return null; //return null once duration is over
        }

        override protected void OnEnable()
        {
            base.OnEnable();
            m_objectsWithTimers.Clear();
        }
    }


}