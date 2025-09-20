using UnityEngine;

public class DemoScript : MonoBehaviour
{
    public InventoryManager inventoryManager;
    public Item[] itemToPickUp;

    public void PickUpItem(int id)
    {
        bool result = inventoryManager.AddItem(itemToPickUp[id]);
        if (result)
        {
            Debug.Log("item picked up");
        }
        else
        {
            Debug.Log("item didnt picked up");
        }
    }

    public void GetSelectedItem()
    {
        Item receivedItem = inventoryManager.GetSelectedItem(false);
        if (receivedItem != null)
        {
            Debug.Log("Received item = " +  receivedItem);
        }
        else
        {
            Debug.Log("NO item received");
        }
    }

    public void UseSelectedItem()
    {
        Item receivedItem = inventoryManager.GetSelectedItem(true);
        if (receivedItem != null)
        {
            Debug.Log("used item = " + receivedItem);
        }
        else
        {
            Debug.Log("NO item used");
        }
    }
}
