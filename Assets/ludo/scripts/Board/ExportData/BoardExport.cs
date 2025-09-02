using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
namespace Niksan.CardGame
{

    public class BoardExport : MonoBehaviour
    {
        [SerializeField] Transform rootBoard;
        [SerializeField] Transform rootHomeBoard;
        private List<Tile> allTiles;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            allTiles = rootBoard.GetComponentsInChildren<Tile>(true).ToList();
            PathData pathData = new PathData();
            pathData.boardType = BoardType.FullBoard;

            PlayerPath pPathData = new PlayerPath();
            for (int i = 0; i < 4; i++)
            {
                Debug.Log($"i ===========>>>> {i}");
                pPathData = new PlayerPath();
                for (int j = 0; j < allTiles.Count * 2; j++)
                {
                    if (pPathData.tileDatas.Count < allTiles.Count)
                        pPathData.tileDatas.Add(GetTileDataFromGlobalPath(i, j));
                    else
                        break;
                }
                pathData.playersPath.Add(pPathData);
            }
            pPathData = new PlayerPath();
            for (int i = 0; i < 4; i++)
            {
                int currentId = pathData.playersPath[i].tileDatas.Count - 1;
                for (int j = 0; j < rootHomeBoard.GetChild(i).childCount; j++)
                {
                    // int currentId = pathData.playersPath[i].tileDatas.Count;
                    pPathData.tileDatas.Add(GetTileDataFromHomePath(i, j, currentId - 1));
                    currentId++;
                }
                pathData.playersPath[i].tileDatas.AddRange(pPathData.tileDatas);
            }

            /// add HomeSafe and Home to the players path

            // Debug.Log($"Tile Type: ::: {_tile.type} pos : {pos}");


            Debug.Log($"Path Data : {JsonUtility.ToJson(pathData)}");

            SaveDataManager.SaveWithoutBinary(pathData, "fullBoardData");
        }
        TileData GetTileDataFromHomePath(int pId, int tId, int currentId)
        {

            TileData tileData = new TileData();
            Position position = new Position();
            var _tile = rootHomeBoard.GetChild(pId).GetChild(tId).GetComponent<Tile>();
            Vector2 pos = _tile.GetComponent<RectTransform>().anchoredPosition;

            position.posX = ConvertToFixedPoint(pos.x);
            position.posY = ConvertToFixedPoint(pos.y);
            tileData.position = new Position();
            tileData.position = position;
            tileData.type = _tile.type;
            tileData.id = currentId + 1;
            return tileData;
        }
        TileData GetTileDataFromGlobalPath(int player, int index)
        {
            TileData tileData = new TileData();
            Position position = new Position();
            var _tile = allTiles[(player * 13 + index) % allTiles.Count].GetComponent<Tile>();
            Vector2 pos = _tile.GetComponent<RectTransform>().anchoredPosition;

            position.posX = ConvertToFixedPoint(pos.x);
            position.posY = ConvertToFixedPoint(pos.y);
            tileData.position = new Position();
            tileData.position = position;
            tileData.type = _tile.type;
            tileData.id = (player * 13 + index) % allTiles.Count;
            return tileData;
        }

        double ConvertToFixedPoint(float num)
        {
            double roundedX = (float)Math.Round(num, 2);

            double safeValueX = Math.Floor(roundedX * 100) / 100.0; // 69.80 exactly
            return safeValueX;
        }
    }
}


[System.Serializable]
public class PathData
{
    public BoardType boardType;
    public List<PlayerPath> playersPath = new List<PlayerPath>();

    public string ToJson()
    {
        return JsonUtility.ToJson(this);
    }

    public void LoadFromJson(string a_Json)
    {
        JsonUtility.FromJsonOverwrite(a_Json, this);
    }
}

[System.Serializable]
public class PlayerPath
{
    public List<TileData> tileDatas = new List<TileData>();
}
[System.Serializable]
public class TileData
{
    public int id;
    public TileType type;
    public Position position;
}

[System.Serializable]
public class Position
{
    public double posX;
    public double posY;
}