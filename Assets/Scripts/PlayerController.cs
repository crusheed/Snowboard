using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private InputAction moveAction;
    private Rigidbody2D rb;
    private SurfaceEffector2D surfEffector;
    private Vector2 moveVector;

    private float turns = 0f;

    [SerializeField] private float torqueAmount = 1f;
    [SerializeField] private ParticleSystem particle;
    [SerializeField] private float baseSpeed = 20f;
    [SerializeField] private float boostSpeed = 40f;
    [SerializeField] LoseController loseController;

    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        rb = GetComponent<Rigidbody2D>();
        surfEffector = FindAnyObjectByType<SurfaceEffector2D>();
    }

    void Update()
    {
        RespondToBoost();
        CalculateTurns();
    }

    private void FixedUpdate()
    {
        RotatePlayer();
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
            rb.AddTorque(torqueAmount * Time.deltaTime, ForceMode2D.Impulse);
        }
        else if (moveVector.x > 0)
        {
            rb.AddTorque(-torqueAmount * Time.deltaTime, ForceMode2D.Impulse);
        }
    }

    private void RespondToBoost()
    {
        if (moveVector.y > 0)
        {
            surfEffector.speed = boostSpeed;
        }
        else
        {
            surfEffector.speed = baseSpeed;
        }
    }

    public void BlockMovement()
    {
        moveAction.Disable();
    }

    public void UnblockMovement()
    {
        moveAction.Enable();
    }

    private void CalculateTurns()
    {
        if (Mathf.Abs(rb.rotation) >= 360f)
        {
            turns++;
            rb.rotation = 0f;
            Debug.Log("Vueltas: " + turns);
        }
    }

    public void ActivatePowerUp(PowerUpSO powerUp)
    {
        if (powerUp.PowerUpName == "HyperSpeed")
        {
            baseSpeed += powerUp.PowerUpValue;
            boostSpeed += powerUp.PowerUpValue;
        }
        else if (powerUp.PowerUpName == "HyperTorque")
        {
            torqueAmount += powerUp.PowerUpValue;
        }
    }

    public void DesactivatePowerUp(PowerUpSO powerUp)
    {
        if (powerUp.PowerUpName == "HyperSpeed")
        {
            baseSpeed -= powerUp.PowerUpValue;
            boostSpeed -= powerUp.PowerUpValue;
        }
        else if (powerUp.PowerUpName == "HyperTorque")
        {
            torqueAmount -= powerUp.PowerUpValue;
        } 
    }

    public float Turns
    {
        get => turns;
        set => turns = value;
    }
}