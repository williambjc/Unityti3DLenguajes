using UnityEngine;
using TMPro;

public class CarIntegrity : MonoBehaviour
{
    [Header("Integridad")]
    public int maxIntegrity = 100;
    public int currentIntegrity = 100;

    [Header("Interfaz")]
    public TMP_Text integrityText;

    [Header("Protección contra doble golpe")]
    public float hitCooldown = 0.4f;
    private float lastHitTime = -10f;

    void Awake()
    {
        currentIntegrity = maxIntegrity;
        UpdateUI();
    }

    public void TakeDamage(int amount)
    {
        if (Time.time - lastHitTime < hitCooldown) return;
        lastHitTime = Time.time;

        currentIntegrity = Mathf.Max(0, currentIntegrity - amount);
        UpdateUI();

        if (currentIntegrity <= 0)
        {
            Debug.Log("¡Integridad del carro agotada!");
        }
    }

    void UpdateUI()
    {
        if (integrityText != null)
        {
            integrityText.text = $"Integridad del carro: {currentIntegrity}%";
        }
    }
}