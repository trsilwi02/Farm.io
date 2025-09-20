using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;

[CreateAssetMenu(menuName = "Scriptable object/Item")]
public class Item : ScriptableObject
{
    [Header("Only Gameplay")]
    public TileBase Tile;
    public ItemType type;
    public int price;
    public ActionType actionType;
    public Vector2Int range = new Vector2Int(5, 4);

    [Header("only UI")]
    public bool stackable = true;

    [Header("both")]
    public Sprite image;
}

public enum ItemType
{
    Tool,
    BuildingBlock,
    seed,
    food
}

public enum ActionType
{
    water,
    dig,
    plant,
}
