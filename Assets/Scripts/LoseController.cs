using UnityEngine;
using UnityEngine.SceneManagement;

public class LoseController : MonoBehaviour
{
    [SerializeField] private float delay = 1f;
    [SerializeField] private ParticleSystem particle;
    public PlayerController playerController;
    
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Floor"))
        {
            playerController.BlockMovement();
            particle.Play();
            Invoke(nameof(Lose),delay);
        }
    }

    private void Lose()
    {
        Debug.Log("You lose!");
        SceneManager.LoadScene(0);
        playerController.UnblockMovement();
    }
}
