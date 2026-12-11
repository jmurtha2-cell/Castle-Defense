using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private int _health = 5;

    public void Hurt(int damage)
    {
        _health -= damage;
        Debug.Log(_health);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("turretItemPickup"))
        {
            Inventory.Instance.getNewTurret();
            Destroy(collision.gameObject);
        }
    }

    public void activatePowerUp()
    {
        Debug.Log("Activate Power up!");
    }
}