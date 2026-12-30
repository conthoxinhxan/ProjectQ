using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float Speed = 1;
    public float Damage = 2;
    private Vector3 _direction = Vector3.forward;

    public void Fire(Vector3 direction, float speed)
    {
        _direction = direction.normalized;
        Speed = speed;
    }

    void Update()
    {
        transform.Translate(_direction * Speed);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<IDamageable>() != null)
        {
            other.GetComponent<IDamageable>().TakeDamage(Damage);
        }

        Destroy(gameObject);
    }
}