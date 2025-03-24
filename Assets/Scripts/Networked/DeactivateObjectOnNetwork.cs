using Unity.Netcode;
using UnityEngine;
using System.Collections.Generic;

public class DeactivateObjectsOnNetwork : NetworkBehaviour
{
    [SerializeField]
    private List<GameObject> objectsToDeactivate = new List<GameObject>();
    
    private void Start()
    {
        // Subscribe to the NetworkManager's OnServerStarted event
        NetworkManager.Singleton.OnServerStarted += DeactivateObjects;
        
        // Check if the NetworkManager is already running
        if (NetworkManager.Singleton.IsListening)
        {
            DeactivateObjects();
        }
    }
    
    private void OnDestroy()
    {
        // Unsubscribe to prevent memory leaks
        if (NetworkManager.Singleton != null)
        {
            NetworkManager.Singleton.OnServerStarted -= DeactivateObjects;
        }
    }
    
    private void DeactivateObjects()
    {
        foreach (GameObject obj in objectsToDeactivate)
        {
            if (obj != null)
            {
                obj.SetActive(false);
            }
        }
    }
}