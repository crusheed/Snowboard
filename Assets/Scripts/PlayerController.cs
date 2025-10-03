using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private InputAction moveAction;
    private Rigidbody2D rb;
    private SurfaceEffector2D surfEffector;
    Vector2 moveVector;
    
    [SerializeField] private float torqueAmount = 1f;
    [SerializeField] private ParticleSystem particle;
    [SerializeField] private float baseSpeed = 20f;
    [SerializeField] private float boostSpeed = 40f;
    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        rb = GetComponent<Rigidbody2D>();
        surfEffector = FindAnyObjectByType<SurfaceEffector2D>();
    }
    void Update()
    {
        RotatePlayer();
        RespondToBoost();
    }


    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Floor"))
        {
            particle.Play();
        }

    }
    
    private void OnCollisionExit2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Floor"))
        {
            particle.Stop();
        }
    }

    private void RotatePlayer()
    {
        moveVector = moveAction.ReadValue<Vector2>();
        if (moveVector.x < 0)
        {
            rb.AddTorque(torqueAmount);
        }
        else if (moveVector.x > 0)
        {
            rb.AddTorque(-torqueAmount);
        }
    }

    private void RespondToBoost()
    {
        
        if (moveVector.y > 0)
        {
            surfEffector.speed = boostSpeed;
        }else if (moveVector.y == 0)
        {
            surfEffector.speed = baseSpeed;
        }
    }

}
