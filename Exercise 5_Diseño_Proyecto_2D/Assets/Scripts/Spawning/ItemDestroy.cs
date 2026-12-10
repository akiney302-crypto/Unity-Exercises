using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class ItemDestroy : MonoBehaviour
{
    private Collider2D _triggerCollider;

    private void Awake()
    {
        _triggerCollider = GetComponent<Collider2D>();
        _triggerCollider.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Item item = other.GetComponentInParent<Item>();

        if (item != null)
            Destroy(item.gameObject);
    }
}
