using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public int maxStackItem = 4;
    public InventorySlot[] inventorySlots;
    public GameObject inventoryItemPrefabs;
    public GameObject SlotPrefabs;
    public Transform backPack;

    int selectedSlot = -1;

    private void Start()
    {
        ChageSelectedSlot(0);
    }

    private void Update()
    {
        if (Input.inputString != null)
        {
            bool isNumber = int.TryParse(Input.inputString, out int number);
            if (isNumber && number > 0 && number < 6)
            {
                ChageSelectedSlot(number - 1);
            }
        }
    }

    void ChageSelectedSlot(int newValue)
    {
        if (selectedSlot >= 0)
        {
            inventorySlots[selectedSlot].NotSelect();
        }
        inventorySlots[newValue].Select();
        selectedSlot = newValue;
    }
    public bool AddItem(Item item)
    {
        //check if any slot has the same item with count lower than max
        for (int i = 0; i < inventorySlots.Length; i++)
        {
            InventorySlot slot = inventorySlots[i];
            InventoryItem itemInSlot = slot.GetComponentInChildren<InventoryItem>();
            if (itemInSlot != null && itemInSlot.item == item && itemInSlot.count < maxStackItem && itemInSlot.item.stackable == true)
            {
                itemInSlot.count++;
                itemInSlot.RefreshCount();
                return true;
            }
        }

        //find any empty slot
        for (int i = 0; i < inventorySlots.Length; i++)
        {
            InventorySlot slot = inventorySlots[i];
            InventoryItem itemInSlot = slot.GetComponentInChildren<InventoryItem>();
            if (itemInSlot == null)
            {
                SpawnNewItem(item, slot);
                return true;
            }
        }
        return false;
    }

    public bool MinusItem(Item item)
    {
        for (int i = 0; i < inventorySlots.Length; i++)
        {
            InventorySlot slot = inventorySlots[i];
            InventoryItem itemInSlot = slot.GetComponentInChildren<InventoryItem>();

            // Nếu tìm thấy item trong inventory và số lượng đủ để bán
            if (itemInSlot != null && itemInSlot.item == item && itemInSlot.count >= 1)
            {
                itemInSlot.count -= 1; // Trừ số lượng khi bán

                // Nếu số lượng về 0, xóa item khỏi inventory
                if (itemInSlot.count <= 0)
                {
                    Destroy(itemInSlot.gameObject);
                }
                else
                {
                    itemInSlot.RefreshCount(); // Cập nhật UI số lượng
                }

                return true; // Bán thành công
            }
        }

        Debug.Log("Không đủ item để bán!");
        return false; // Không đủ item để bán
    }

    void SpawnNewItem(Item item, InventorySlot slot)
    {
        GameObject newItemGo = Instantiate(inventoryItemPrefabs, slot.transform);
        InventoryItem inventoryItem = newItemGo.GetComponentInChildren<InventoryItem>();
        inventoryItem.InitialiseItem(item);
    }

    public Item GetSelectedItem(bool used)
    {
        InventorySlot slot = inventorySlots[selectedSlot];
        InventoryItem itemInSlot = slot.GetComponentInChildren<InventoryItem>();
        if (itemInSlot != null)
        {
            Item item  = itemInSlot.item;
            if (used)
            {
                itemInSlot.count--;
                if (itemInSlot.count <= 0)
                {
                    Destroy(itemInSlot.gameObject);
                }
                else
                {
                    itemInSlot.RefreshCount();
                }
            }
            return item;
        }
        return null;
    }

    public void AddSlot(int amout)
    {
        GameObject temp;
        for (int i = 0; i < amout; i++)
        {
            temp = Instantiate(SlotPrefabs, backPack);
        }
    }
}
