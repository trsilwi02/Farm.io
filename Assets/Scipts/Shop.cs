using System.Collections.Generic;
using JetBrains.Annotations;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using Image = UnityEngine.UI.Image;

public class Shop : MonoBehaviour
{

    [HideInInspector] public GameObject itemTemplate;
    [HideInInspector] public GameObject temp;
    public InventorySlot[] inventorySlots;
    public Transform ShopScrollView;
    private InventoryManager inventoryManager;

    public int money = 100;
    public Text moneyText; // Hiển thị số tiền của người chơi
    private DemoScript demoScript;
    public GameObject shopPanel;

    private void Start()
    {
        demoScript = FindAnyObjectByType<DemoScript>();
        inventoryManager = FindAnyObjectByType<InventoryManager>();
    }

    private void Update()
    {
        UpdatePlayerMoneyUI();
    }
    public void TurnShopHandle()
    {
        shopPanel.SetActive(!shopPanel.activeSelf);
    }

    // mua các đồ trong shop
    public void BuyRiceSeed()
    {
        if (money > 0 && money >= 30)
        {
            demoScript.PickUpItem(0);
            money = money - 30;
        }
        else
        {
            Debug.Log("khong du lua");
        }
        
    }
    public void BuyTomatoSeed()
    {
        if (money > 0 && money >= 100)
        {
            demoScript.PickUpItem(1);
            money = money - 100;
        }
        else
        {
            Debug.Log("khong du lua");
        }
    }
    public void BuyCarrotSeed()
    {
        if (money > 0 && money >= 200)
        {
            demoScript.PickUpItem(3);
            money = money - 200;
        }
        else
        {
            Debug.Log("khong du lua");
        }
        
    }
    public void BuyRadishSeed()
    {
        if (money > 0 && money >= 150)
        {
            demoScript.PickUpItem(2);
            money = money - 150;
        }
        else
        {
            Debug.Log("khong du lua");
        }
        
    }

    // Bán đồ trong shop
    public void SellRiceItem(Item rice)
    {
        if (inventoryManager.MinusItem(rice))
        {
            money += rice.price;
        }
    }
    public void SellTomatoItem(Item tomato)
    {
        if (inventoryManager.MinusItem(tomato))
        {
            money += tomato.price;
        }
    }
    public void SellCarrotItem(Item carrot)
    {
        if (inventoryManager.MinusItem(carrot))
        {
            money += carrot.price;
        }
    }
    public void SellRadishItem(Item radish)
    {
        if (inventoryManager.MinusItem(radish) == true)
        {
            money += radish.price;
        }
    }

    public void MinusMoney(int amount)
    {
        if (money >= amount)
        {
            money -= amount;
        }
        else
        {
            Debug.Log("Bạn không đủ tiền");
        }
    }


    public void UpdatePlayerMoneyUI()
    {
        moneyText.text = money.ToString();
    }
}
