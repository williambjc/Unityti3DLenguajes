using UnityEngine;

public class RockDamage : MonoBehaviour
{
    public int damage = 20;
    private bool hasDamagedCar = false;

    void OnCollisionEnter(Collision collision)
    {
        if (hasDamagedCar) return;

        CarIntegrity carIntegrity = collision.gameObject.GetComponent<CarIntegrity>();
        if (carIntegrity == null)
        {
            carIntegrity = collision.gameObject.GetComponentInParent<CarIntegrity>();
        }

        if (carIntegrity != null)
        {
            hasDamagedCar = true;
            carIntegrity.TakeDamage(damage);
        }
    }
}