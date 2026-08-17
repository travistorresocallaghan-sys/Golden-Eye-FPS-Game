using UnityEngine;
using System.Collections.Generic;

/////////////////////////////////////
// Spawner.cs
// Travis Torres-O'Callaghan
/////////////////////////////////////
//
// - Base class of spawner classes
// - Spawners spawn in instances of a prefab, and have a list of possible spawn locations
//
//////////////////////////////////////////

namespace Gameplay
{
    public class Spawner : MonoBehaviour
    {
        [SerializeField] private List<Transform> m_spawnLocations;
        private Transform GetRandomSpawn()
        {
            int randomIndex = Random.Range(0, m_spawnLocations.Count);
            return m_spawnLocations[randomIndex];
        }

        ///////////////////////
        // SpawnObjectAtRandomLocation()
        // - Spawn object at random spawn's pos & rot.
        ///////////////////////
        public GameObject SpawnObjectAtRandomLocation(GameObject prefabToSpawn)
        {
            Transform randomSpawn = GetRandomSpawn();
            GameObject spawnedObj = Instantiate(prefabToSpawn, randomSpawn.position, randomSpawn.rotation);

            return spawnedObj;
        }
    }
}
