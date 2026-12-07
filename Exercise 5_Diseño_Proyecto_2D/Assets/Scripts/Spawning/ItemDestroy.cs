using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class ItemDestroy : MonoBehaviour
{
    private Collider2D triggerCollider;

    private void Awake()
    {
        triggerCollider = GetComponent<Collider2D>();
        triggerCollider.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Item item = other.GetComponentInParent<Item>();

        if (item != null)
            Destroy(item.gameObject);
    }
}
