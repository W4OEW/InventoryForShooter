using UnityEngine;

public class Drop : MonoBehaviour
{
    public Inventory inventory;
    public int slotIndex;

    public void DropItem()
    {
        inventory.isFull[slotIndex] = false;
        Destroy(gameObject);
    }
}
