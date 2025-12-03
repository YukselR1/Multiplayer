using UnityEngine;
using Unity.Netcode;

public class DualPlayerSpawner : MonoBehaviour
{
    [SerializeField] private GameObject leblebiPlayerPrefab;
    [SerializeField] private GameObject kajuPlayerPrefab;

    private void Start()
    {
        NetworkManager.Singleton.OnServerStarted += OnServerStarted;
    }

    private void OnServerStarted()
    {
        NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
    }

    private void OnClientConnected(ulong clientId)
    {
        // Host = Leblebi (clientId 0)
        // Client = Kaju (clientId 1+)
        GameObject prefabToSpawn = (clientId == 0) ? leblebiPlayerPrefab : kajuPlayerPrefab;

        // Spawn pozisyonu
        Vector3 spawnPos = new Vector3(Random.Range(-3f, 3f), 2f, Random.Range(-3f, 3f));

        // Player spawn
        GameObject player = Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);
        NetworkObject netObj = player.GetComponent<NetworkObject>();
        netObj.SpawnAsPlayerObject(clientId, true);

        Debug.Log($"Spawned {prefabToSpawn.name} for client {clientId}");
    }

    private void OnDestroy()
    {
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
        }
    }
}