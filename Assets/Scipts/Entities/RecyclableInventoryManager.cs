//using UnityEngine;
//using System.Collections;
//using System.Collections.Generic;
//using PolyAndCode.UI;

//public class RecyclableInventoryManager : MonoBehaviour, IRecyclableScrollRectDataSource 
//{
//    [SerializeField] RecyclableScrollRect _recyclableScrollRect;
//    [SerializeField] private int _dataLength;

//    public GameObject inventoryGameObject;

//    //Dummy data list
//    private List<Invenitems> _invenItems = new List<Invenitems>();

//    private void Awake()
//    {
//        _recyclableScrollRect.DataSource = this;
//    }

//    public int GetItemCount()
//    {
//        return _invenItems.Count;
//    }

//    public void SetCell(ICell cell, int index)
//    {
//        var item = cell as CellItemData;
//        item.ConfigureCell(_invenItems[index], index);
//    }

//    private void Start()
//    {
//        List<Invenitems> lstItem = new List<Invenitems>();
//        for (int i = 0; i < _dataLength; i++)
//        {
//            Invenitems invenItem = new Invenitems();
//            invenItem.name = "Name_" + i.ToString();
//            invenItem.description = "Description_" + i.ToString();
//            lstItem.Add(invenItem);
//        }
//        SetLstItem(lstItem);
//        _recyclableScrollRect.ReloadData();
//    }

//    private void Update()
//    {
//        if (Input.GetKeyDown(KeyCode.L))
//        {
//            Invenitems invenItemDemo = new Invenitems("Ca", "Fodd");
//            _invenItems.Add(invenItemDemo);
//            _recyclableScrollRect.ReloadData();
//        }

//        if (Input.GetKeyDown(KeyCode.B))
//        {
//            //inventoryGameObject.SetActive(!inventoryGameObject.activeSelf);
//            Vector3 crrPosInven = inventoryGameObject.GetComponent<RectTransform>().anchoredPosition;
//            inventoryGameObject.GetComponent<RectTransform>().anchoredPosition = crrPosInven.y == 1000 ? Vector3.zero : new Vector3(0, 1000, 0);
//        }
//    }

//    public void SetLstItem(List<Invenitems> lst)
//    {
//        _invenItems = lst;
//    }

//    public void AddInventoryItem(Invenitems invenItem)
//    {
//        _invenItems.Add(invenItem);
//        _recyclableScrollRect.ReloadData();
//    }
//}
