using TMPro;
using Unity.Netcode;
using UnityEngine;

public class LocalPlayerHealthUI : NetworkBehaviour
{
    private TMP_Text healthText;
    private NetworkPlayerHealth playerHealth;

    private bool initialized = false;

    public override void OnNetworkSpawn()
    {
        if (!IsOwner)
        {
            return;
        }

        playerHealth = GetComponent<NetworkPlayerHealth>();
    }

    private void Update()
    {
        if (!IsOwner || initialized)
        {
            return;
        }

        GameObject healthObject = GameObject.Find("HealthText");

        if (healthObject != null)
        {
            healthText = healthObject.GetComponent<TMP_Text>();

            playerHealth.CurrentHealth.OnValueChanged += UpdateHealthText;

            UpdateHealthText(
                playerHealth.CurrentHealth.Value,
                playerHealth.CurrentHealth.Value
            );

            initialized = true;

            Debug.Log("Health UI connected.");
        }
    }

    public override void OnNetworkDespawn()
    {
        if (playerHealth != null)
        {
            playerHealth.CurrentHealth.OnValueChanged -= UpdateHealthText;
        }
    }

    private void UpdateHealthText(int previousHealth, int newHealth)
    {
        if (healthText != null)
        {
            healthText.text = "HP: " + newHealth;
        }
    }
}