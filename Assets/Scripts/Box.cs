using UnityEngine;

public class Box : MonoBehaviour, IDamageable
{
    public float Health = 0.1f;
    public GameObject RewardPrefab;

    public void TakeDamage(float damage)
    {
        Health -= damage;
        if (Health <= 0)
        {
            Instantiate(RewardPrefab, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}