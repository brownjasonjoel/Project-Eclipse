using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    public int damage = 10;

    private void OnCollisionEnter(Collision collision)
    {
        Health playerHealth = collision.gameObject.GetComponentInParent<Health>();

        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damage);
            Debug.Log("Player hit! Damage received: " + damage);
        }

        Destroy(gameObject);
    }
}