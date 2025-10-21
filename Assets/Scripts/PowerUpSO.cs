using UnityEngine;

[CreateAssetMenu(fileName = "PowerUpSO", menuName = "Scriptable Objects/PowerUpSO")]
public class PowerUpSO : ScriptableObject
{
    [SerializeField] string powerUpName;
    [SerializeField] float powerUpValue;
    [SerializeField] float powerUpDuration;

    public string PowerUpName
    {
        get => powerUpName;
        set => powerUpName = value;
    }

    public float PowerUpValue
    {
        get => powerUpValue;
        set => powerUpValue = value;
    }

    public float PowerUpDuration
    {
        get => powerUpDuration;
        set => powerUpDuration = value;
    }
}
