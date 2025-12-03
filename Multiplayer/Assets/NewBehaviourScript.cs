using UnityEngine;
using Unity.Netcode;

public class SimplePlayerSpawner : MonoBehaviour
{
    public GameObject playerPrefab;

    void Start()
    {
        NetworkManager.Singleton.OnServerStarted += OnServerStarted;
    }

    void OnServerStarted()
    {
        NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
    }

    void OnClientConnected(ulong clientId)
    {
        // Player spawn et
        Vector3 spawnPos = new Vector3(Random.Range(-3f, 3f), 2f, Random.Range(-3f, 3f));
        GameObject player = Instantiate(playerPrefab, spawnPos, Quaternion.identity);

        NetworkObject netObj = player.GetComponent<NetworkObject>();
        netObj.SpawnAsPlayerObject(clientId, true);

        Debug.Log($"Player spawned for client {clientId}");
    }

    void OnDestroy()
    {
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
        }
    }
}