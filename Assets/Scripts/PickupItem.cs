using UnityEngine;

public enum ItemType
{
    Money,
    Bullet,
    Buff,
}

public class PickupItem : MonoBehaviour
{
    public ItemSO ItemSO;


    void OnCollisionEnter(Collision collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            collision.transform.GetComponent<PlayerController>().CollectItem(ItemSO);
            Destroy(gameObject);
        }
    }
}