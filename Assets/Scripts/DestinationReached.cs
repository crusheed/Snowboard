using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DestinationReached : MonoBehaviour
{
    [SerializeField] private float delay = 1f;
    [SerializeField] private ParticleSystem particle;
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            particle.Play();
            Invoke(nameof(Win),delay);
        }
    }

    private void Win()
    {
        Debug.Log("You Win!");
        SceneManager.LoadScene(0); 
    }
}
