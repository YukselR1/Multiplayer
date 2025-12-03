using UnityEngine;
using Unity.Netcode; // Netcode kütüphanesini kullanmak için
using UnityEngine.UI;

public class NetworkBootstrap : MonoBehaviour
{
    // Bu script'i UI Canvas'a ekleyeceðiz.

    public void StartHost()
    {
        // Host, hem Sunucu hem de Ýstemci olarak çalýþýr.
        NetworkManager.Singleton.StartHost();
        Debug.Log("Host baþlatýldý.");
        // Baðlantý baþarýlý olduðunda butonlarý gizleyebiliriz
        GetComponent<Canvas>().enabled = false;
    }

    public void StartClient()
    {
        // Client, sadece bir istemci olarak çalýþýr ve Host'a baðlanýr.
        NetworkManager.Singleton.StartClient();
        Debug.Log("Client baþlatýldý.");
        GetComponent<Canvas>().enabled = false;
    }

    public void StartServer()
    {
        // Server, sadece Sunucu olarak çalýþýr (görünür bir oyuncusu yoktur).
        NetworkManager.Singleton.StartServer();
        Debug.Log("Server baþlatýldý.");
        GetComponent<Canvas>().enabled = false;
    }
}