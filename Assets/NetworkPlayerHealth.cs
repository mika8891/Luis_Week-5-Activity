using UnityEngine;
using Unity.Netcode;
using Unity.VisualScripting;
public class NetworkPlayerHealth : NetworkBehaviour
{
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private GameObject floatingDamageTextPrefab;
    public NetworkVariable <int> CurrentHealth = new NetworkVariable<int>(   //Network-synced health variable
        100,
        NetworkVariableReadPermission.Everyone, // network variable can be read by everyone
        NetworkVariableWritePermission.Server   // only the server can write to this variable
        ); 
    
    public override void OnNetworkSpawn() // called when the ibject spawned from the network
    {
        if (IsServer) // only the server initializes the health variable
        {
            CurrentHealth.Value = maxHealth;
        }
        CurrentHealth.OnValueChanged += OnHealthChanged; // subscribe to health change evvent to update health on clients when it changes on the server
    }

    public override void OnNetworkDespawn() // called when the object is despawned from the network
    {
        CurrentHealth.OnValueChanged -= OnHealthChanged; // unsubscribe from health change event to prevent memory leaks
    }

    private void OnHealthChanged(int previousValue, int newValue) // checking the health value, for damage and for power up
    {
        Debug.Log($"{gameObject.name} Health Change: {previousValue} -> {newValue}");

    }

    public void TakeDamage(int damageAmount)
    {
        if (!IsServer) {return;}
        ShowDamageTextClientRpc(damageAmount);
        CurrentHealth.Value -= damageAmount;
        CurrentHealth.Value = Mathf.Clamp(CurrentHealth.Value, 0, maxHealth); // ensure health does not go below 0 or above maxHealth
        if (CurrentHealth.Value <= 0)
        {
            Respawn();
        }
    }

    [ClientRpc]
    private void ShowDamageTextClientRpc(int damage)
    {
        if (floatingDamageTextPrefab == null)
        {
            Debug.LogError("Floating Damage Text Prefab is missing!");
            return;
        }

        Vector3 spawnPosition = transform.position + Vector3.up * 2f;

        GameObject damagePopup = Instantiate(
            floatingDamageTextPrefab,
            spawnPosition,
            Quaternion.identity
        );

        FloatingDamageText floatingText =
            damagePopup.GetComponent<FloatingDamageText>();

        if (floatingText != null)
        {
        floatingText.SetDamage(damage);
        }
    }

    public void Respawn()
    {
        CurrentHealth.Value = maxHealth; // reset health to max
        GameObject[] spawnPointObjects = GameObject.FindGameObjectsWithTag("SpawnPoint");
        int randomIndex = Random.Range(0, spawnPointObjects.Length);
        Transform selectedSpawnPoint = spawnPointObjects[randomIndex].transform;

        CharacterController characterController = GetComponent<CharacterController>();

        if (characterController != null)
        {
            characterController.enabled = false;

        }
        transform.position = selectedSpawnPoint.position;
        transform.rotation = selectedSpawnPoint.rotation;

        if(characterController != null)
        {
            characterController.enabled = true;

        }
    }
}
