using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;

public class PlayerFarmController : MonoBehaviour
{
    public Tilemap tm_ground;
    public Tilemap tm_grass;
    public Tilemap tm_plant;

    public TileBase tb_ground;
    public TileBase tb_grass;

    private Animator animator;

    public List<TileBase> lstTb_Rice;
    public List<TileBase> lstTb_Tomato;
    public List<TileBase> lstTb_Corn;
    public List<TileBase> lstTb_Carrot;
    public List<TileBase> lstTb_Ground;

    private PLayerController pLayerController;
    private DemoScript demoScipt;
    private InventoryManager inventoryManager;

    private bool Hoe = false;
    private bool Water = false;

    private Dictionary<Vector3Int, Coroutine> dryingCoroutines;
    private Dictionary<Vector3Int, Coroutine> growingCoroutines;
    private Dictionary<Vector3Int, Coroutine> dryingTreeCoroutines;
    private Dictionary<Vector3Int, Coroutine> wastelandCoroutines;

    private Audio audioManager;
    void Start()
    {
        demoScipt = FindAnyObjectByType<DemoScript>();
        animator = GetComponent<Animator>();
        pLayerController = GetComponent<PLayerController>();
        inventoryManager = FindAnyObjectByType<InventoryManager>();
        dryingCoroutines = new Dictionary<Vector3Int, Coroutine>();
        growingCoroutines = new Dictionary<Vector3Int, Coroutine>();
        dryingTreeCoroutines = new Dictionary<Vector3Int, Coroutine>();
        wastelandCoroutines = new Dictionary<Vector3Int, Coroutine>();
        audioManager = FindAnyObjectByType<Audio>();
    }

    void Update()
    {
        HandleFarmAction();
        UpdateAnimator();
    }

    public void HandleFarmAction()
    {
        if (Input.GetKeyDown(KeyCode.F) && !pLayerController.coolDown)
        {
            var selectedItem = inventoryManager.GetSelectedItem(false);
            if (selectedItem == null)
            {
                HandleCollectedAction();
                return;
            }

            switch (selectedItem)
            {
                case var _ when selectedItem == demoScipt.itemToPickUp[4]:
                    HandleHoeAction();
                    break;
                case var _ when selectedItem == demoScipt.itemToPickUp[5]:
                    HandleWaterAction();
                    break;
                case var _ when selectedItem == demoScipt.itemToPickUp[0]:
                    HandlePlantAction(lstTb_Rice);
                    break;
                case var _ when selectedItem == demoScipt.itemToPickUp[1]:
                    HandlePlantAction(lstTb_Tomato);
                    break;
                case var _ when selectedItem == demoScipt.itemToPickUp[2]:
                    HandlePlantAction(lstTb_Corn);
                    break;
                case var _ when selectedItem == demoScipt.itemToPickUp[3]:
                    HandlePlantAction(lstTb_Carrot);
                    break;
                default:
                    Debug.Log("Wrong tools");
                    break;
            }
        }
}

    IEnumerator GrowPlant(Vector3Int cellPos, Tilemap tileMap, List<TileBase> lstTileBase)
    {
        int crrStage = 0;
        while (crrStage < lstTileBase.Count)
        {
            tileMap.SetTile(cellPos, lstTileBase[crrStage]);
            yield return new WaitForSeconds(20);
            crrStage++;
        }
    }

    IEnumerator DryingDirt(Vector3Int cellPos)
    {
        for (int crrStage = lstTb_Ground.Count - 1; crrStage >= 0; crrStage--)
        {
            tm_ground.SetTile(cellPos, lstTb_Ground[crrStage]);
            Debug.Log(crrStage);
            yield return new WaitForSeconds(5);
        }

        // Sau khi đất khô, chạy DryingTree
        if (tm_plant != null)
        {
            RunDryingTree(cellPos);
        }
        else
        {
            RunWasteland(cellPos);
        }
    }
    void RunDryingDirt(Vector3Int cellPos)
    {
        if (dryingCoroutines.ContainsKey(cellPos))
        {
            StopCoroutine(dryingCoroutines[cellPos]);
            dryingCoroutines.Remove(cellPos);
        }
        Debug.Log("chạy dryingCoroutines");
        Coroutine dryingCoroutine = StartCoroutine(DryingDirt(cellPos));
        dryingCoroutines[cellPos] = dryingCoroutine;
    }

    IEnumerator DryingTree(Vector3Int cellPos)
    {
        TileBase crrTileBaseTree = tm_plant.GetTile(cellPos);
        if (crrTileBaseTree != null)
        {
            yield return new WaitForSeconds(5);
            Debug.Log("cây bị khô r");
            StopGrowingCoroutine(cellPos);
            tm_plant.SetTile(cellPos, null);
        }

        // Sau khi cây khô, chạy Wasteland
        RunWasteland(cellPos);
    }
    void RunDryingTree(Vector3Int cellPos)
    {
        if (dryingTreeCoroutines.ContainsKey(cellPos))
        {
            Debug.Log("dừng dryingTreeCoroutines");
            StopCoroutine(dryingTreeCoroutines[cellPos]);
            dryingTreeCoroutines.Remove(cellPos);
        }
        Debug.Log("chạy dryingTreeCoroutines");
        Coroutine treeCoroutine = StartCoroutine(DryingTree(cellPos));
        dryingTreeCoroutines[cellPos] = treeCoroutine;
    }

    IEnumerator Wasteland(Vector3Int cellPos)
    {
        TileBase crrTileBaseGrass = tm_grass.GetTile(cellPos);
        if (crrTileBaseGrass == null)
        {
            yield return new WaitForSeconds(5);
            Debug.Log("mọc đầy cỏ rồi");
            tm_grass.SetTile(cellPos, tb_grass);
            yield break;
        }
    }
    void RunWasteland(Vector3Int cellPos)
    {
        if (wastelandCoroutines.ContainsKey(cellPos))
        {
            Debug.Log("chạy wastelandCoroutines");
            StopCoroutine(wastelandCoroutines[cellPos]);
            wastelandCoroutines.Remove(cellPos);
        }
        Debug.Log("dừng wastelandCoroutines");
        Coroutine wastelandCoroutine = StartCoroutine(Wasteland(cellPos));
        wastelandCoroutines[cellPos] = wastelandCoroutine;
    }
    IEnumerator ResetHoe(float delay) // cooldown để thực hiện animation đào
    {
        pLayerController.coolDown = true;
        yield return new WaitForSeconds(delay);
        Hoe = false;
        pLayerController.coolDown = false;
    }

    IEnumerator ResetWater(float delay) // cooldown để thực hiện animation tưới nước
    {
        pLayerController.coolDown = true;
        yield return new WaitForSeconds(delay);
        Water = false;
        pLayerController.coolDown = false;
    }

    private void ResetDrying(Vector3Int cellPos)// reset lại quá trình khô đất, gọi resetWater()
    {
        if (dryingCoroutines.ContainsKey(cellPos))
        {
            StopCoroutine(dryingCoroutines[cellPos]);
            dryingCoroutines.Remove(cellPos);
        }
        StartCoroutine(ResetWater(0.5f));
        Coroutine dryingCoroutine = StartCoroutine(DryingDirt(cellPos));
        dryingCoroutines[cellPos] = dryingCoroutine;
    }

    private void StartGrowingCoroutine(Vector3Int cellPos, List<TileBase> lstTileBase)
    {
        if (growingCoroutines.ContainsKey(cellPos))
        {
            StopCoroutine(growingCoroutines[cellPos]);
            growingCoroutines.Remove(cellPos);
        }
        Coroutine growingCoroutien = StartCoroutine(GrowPlant(cellPos, tm_plant, lstTileBase));
        growingCoroutines[cellPos] = growingCoroutien;
    }
    private void StopGrowingCoroutine(Vector3Int cellPos)
    {
        if (growingCoroutines.ContainsKey(cellPos))
        {
            StopCoroutine(growingCoroutines[cellPos]);
            growingCoroutines.Remove(cellPos);
        }
    }

    private void Watering(Vector3Int cellPos, Tilemap tileMap, List<TileBase> lstTileBase) // dừng các Couroutine lại để tưới nước
    {
        if (dryingCoroutines.ContainsKey(cellPos))
        {
            StopCoroutine(dryingCoroutines[cellPos]);
            dryingCoroutines.Remove(cellPos);
        }
        if (dryingTreeCoroutines.ContainsKey(cellPos))
        {
            StopCoroutine(dryingTreeCoroutines[cellPos]);
            dryingTreeCoroutines.Remove(cellPos);
        }
        if (wastelandCoroutines.ContainsKey(cellPos))
        {
            StopCoroutine(wastelandCoroutines[cellPos]);
            wastelandCoroutines.Remove(cellPos);
        }
        Debug.Log("reset lại các ô đất và khô");
        tileMap.SetTile(cellPos, lstTileBase[0]);
        ResetDrying(cellPos);
        //StartCoroutine(ResetWater(0.5f));
    }

    public void HandleHoeAction()
    {
        
            Vector3Int cellPos = tm_ground.WorldToCell(transform.position);

            TileBase crrTileBase = tm_grass.GetTile(cellPos);
            if (crrTileBase == tb_grass)
            {
                tm_grass.SetTile(cellPos, null);
                Hoe = true;
                StartCoroutine(ResetHoe(0.5f));
                RunDryingDirt(cellPos);
            }
    }

    private void HandleWaterAction()
    {
        Vector3Int cellPos = tm_ground.WorldToCell(transform.position);
        TileBase crrTileBase = tm_grass.GetTile(cellPos);
        if (crrTileBase == null)
        {
            Watering(cellPos, tm_ground, lstTb_Ground);
            Water = true;
        }
    }

    private void HandleCollectedAction()
    {
        Vector3Int cellPos = tm_ground.WorldToCell(transform.position);

        TileBase crrTileBase = tm_plant.GetTile(cellPos);

        if (crrTileBase == lstTb_Rice[4])
        {
            demoScipt.PickUpItem(6);
            tm_grass.SetTile(cellPos, tb_grass);
            tm_plant.SetTile(cellPos, null);
        }
        else if (crrTileBase == lstTb_Tomato[4])
        {
            demoScipt.PickUpItem(7);
            tm_grass.SetTile(cellPos, tb_grass);
            tm_plant.SetTile(cellPos, null);
        }
        else if (crrTileBase == lstTb_Carrot[4])
        {
            demoScipt.PickUpItem(9);
            tm_grass.SetTile(cellPos, tb_grass);
            tm_plant.SetTile(cellPos, null);
        }
        else if (crrTileBase == lstTb_Corn[4])
        {
            demoScipt.PickUpItem(8);
            tm_grass.SetTile(cellPos, tb_grass);
            tm_plant.SetTile(cellPos, null);
        }
    }

    private void HandlePlantAction(List<TileBase> plantTiles)
    {
        Vector3Int cellPos = tm_ground.WorldToCell(transform.position);
        TileBase crrTileBase = tm_grass.GetTile(cellPos);

        if (crrTileBase == null)
        {
            StartGrowingCoroutine(cellPos, plantTiles);
            inventoryManager.GetSelectedItem(true);
            audioManager.PlayPlantSound();
        }
    }
    private void UpdateAnimator()
    {

        if (Hoe)
        {
            animator.SetFloat("X", pLayerController.x);
            animator.SetFloat("Y", pLayerController.y);
        }
        if (Water)
        {
            animator.SetFloat("X", pLayerController.x);
            animator.SetFloat("Y", pLayerController.y);
        }
        animator.SetBool("Hoe", Hoe);
        animator.SetBool("Water", Water);
    }
}
