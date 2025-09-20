using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.EventSystems;

public class Builder : MonoBehaviour
{
    public Tilemap map;
    public Tilemap overlayMap;
    [HideInInspector] public TileBase tile;
    public bool isPlacing = false;

    private Dictionary<Vector3Int, List<Vector3Int>> buildingTiles = new Dictionary<Vector3Int, List<Vector3Int>>(); // Lưu các công trình

    private PLayerController playerController;
    void Start()
    {
        playerController = FindAnyObjectByType<PLayerController>();
    }

    void Update()
    {
        // Make placeholder for tile placement
        if (Input.GetAxis("Mouse X") != 0 || Input.GetAxis("Mouse Y") != 0)
        {
            if (this.isPlacing == true)
            {
                overlayMap.ClearAllTiles();
                Vector2 screenPosition = new Vector2(Input.mousePosition.x, Input.mousePosition.y);
                Vector2 worldPosition = Camera.main.ScreenToWorldPoint(screenPosition);

                Vector3Int currentCell = map.WorldToCell(worldPosition);
                currentCell.z = 0;

                overlayMap.SetTile(currentCell, tile);
            }
            else
            {
                overlayMap.ClearAllTiles();
                Time.timeScale = 1;
                return;
            }
        }

        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            if (this.isPlacing == true)
            {
                if (EventSystem.current.IsPointerOverGameObject()) // ✅ Kiểm tra nếu chuột đang trên UI
                {
                    return; // 👉 Nếu bấm vào UI thì không đặt công trình
                }

                else 
                { 
                    PlaceBuilding(); 
                }
            }
        }
        if (Input.GetMouseButtonDown(1) && this.isPlacing == true) // Nhấn chuột phải để xóa công trình
        {
            RemoveBuilding();
        }
    }

    public void EnablePlacingMode()
    {
        this.isPlacing = true;
    }

    public void DisablePlacingMode()
    {
        this.isPlacing = false;
    }

    private void PlaceBuilding()
    {
        Vector3 worldPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector3Int cellPosition = map.WorldToCell(worldPosition);
        cellPosition.z = 0;

        List<Vector3Int> occupiedTiles = new List<Vector3Int>() { cellPosition };

        if (CanPlaceBuilding(occupiedTiles))
        {
            foreach (var tilePos in occupiedTiles)
            {
                map.SetTile(tilePos, tile);
            }
            RegisterBuilding(cellPosition, occupiedTiles);
        }
    }


    private void RegisterBuilding(Vector3Int origin, List<Vector3Int> occupiedTile)
    {
        foreach (var tile in occupiedTile)
        {
            buildingTiles[tile] = occupiedTile;
        }
    }

    private void RemoveBuilding()
    {
        Vector3 worldPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector3Int cellPosition = map.WorldToCell(worldPosition);
        cellPosition.z = 0;

        if (buildingTiles.ContainsKey(cellPosition))
        {
            List<Vector3Int> tileToRemove = buildingTiles[cellPosition];
            foreach (var tilePos in tileToRemove)
            {
                map.SetTile(tilePos, null);
                buildingTiles.Remove(tilePos);
            }
            Debug.Log("cong trinh da bi xoa ");
        }
    }

    private bool CanPlaceBuilding(List<Vector3Int> occupiedTiles)
    {
        // Kiểm tra xem tất cả các ô có trống không
        foreach (var tilePos in occupiedTiles)
        {
            if (map.HasTile(tilePos)) // Nếu tile đã có công trình thì không đặt được
            {
                Debug.Log("da co cong trinh");
                return false;
            }
        }
        return true;
    }

    public void TurnoffBuilder()
    {
        DisablePlacingMode();
        playerController.coolDown = false;
    }

    public void TurnOnBuilder()
    {
        tile = null;
        Time.timeScale = 0;
        playerController.coolDown = true;
        EnablePlacingMode();
    }
}