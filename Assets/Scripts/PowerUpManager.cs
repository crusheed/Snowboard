using System;
using System.Collections;
using UnityEngine;

public class PowerUpManager : MonoBehaviour
{
    
    [SerializeField] PowerUpSO powerUp;
    [SerializeField] PlayerController playerController;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("OnTriggerEnter2D");
        if (other.CompareTag("Player"))
        {
            spriteRenderer.enabled = false;
            playerController.ActivatePowerUp(powerUp);
            StartCoroutine(DesactivatePowerUpWithCooldown(powerUp.PowerUpDuration));
        }
    }

    private IEnumerator DesactivatePowerUpWithCooldown(float cooldown)
    {
        yield return new WaitForSeconds(cooldown);
        playerController.DesactivatePowerUp(powerUp);
    }
    
    
}
