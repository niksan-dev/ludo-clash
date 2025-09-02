using UnityEngine;

public enum TileType
{
    Normal,
    Safe,
    StartSafe,
    HomeEntrance,
    Home
}

[System.Serializable]
public class Tile : MonoBehaviour
{
    public int index;              // step index in the path
    public TileType type;          // type of tile
    public int ownerPlayerIndex;   // used for home/home entrance tiles

    public void Initialize(int index, TileType type, int owner = -1)
    {
        this.index = index;
        this.type = type;

        name = $"{type}_P{(owner >= 0 ? owner.ToString() : "X")}_Idx{index}";
    }

    public bool IsNormalTile => type == TileType.Normal;
    public bool IsSafeTile => type == TileType.Safe;
    public bool IsStartSafeTile => type == TileType.StartSafe;
    public bool IsHomeSafeTile => type == TileType.HomeEntrance;
    public bool IsHomeTile => type == TileType.Home;
}
