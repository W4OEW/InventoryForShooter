using UnityEngine;

public class PickUp : MonoBehaviour
{
   [SerializeField] private GameObject canvas;
    [SerializeField] private GameObject item;

    private void OnMouseDown()
    {
Inventory inventory = canvas.GetComponent<Inventory>();
        for (int i = 0; i < inventory.slots.Length; i++)
        {
            if (inventory.isFull[i] == false)
            {
                GameObject Item = Instantiate(item, inventory.slots[i].transform.position, Quaternion.identity, inventory.slots[i].transform);
                Drop drop = Item.GetComponent<Drop>();
                drop.slotIndex = i;
                drop.inventory = inventory;
                inventory.isFull[i] = true;
                Destroy(gameObject);
                break;
            }
        }
        
    }
}
