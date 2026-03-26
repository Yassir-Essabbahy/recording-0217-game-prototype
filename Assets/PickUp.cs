using UnityEngine;

public class PickupToInventory : MonoBehaviour
{
    public float pickupRange = 1.5f;

    Inventory inventory;

    void Start()
    {
        inventory = GetComponent<Inventory>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            TryPickup();
        }
    }

    void TryPickup()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, pickupRange);

        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Pickable"))
            {
                string itemName = hit.gameObject.name;

                inventory.AddItem(itemName);
                Destroy(hit.gameObject);

                return; // pick only one
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, pickupRange);
    }
}
