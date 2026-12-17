using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;

[CreateAssetMenu(fileName = "ChessPiece", menuName = "Chess/ChessPiece")]
public class ChessPiece : ScriptableObject
{
    public enum Type { Pawn, Rook, Knight, Bishop, Queen, King };
    public Type pieceType;
    public Vector2 currentPosition;
    public GameObject modelPrefab;
    public GameObject model;

    [TextArea(1, 15)] [SerializeField] private string positions =
        "0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 \n" +
        "0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 \n" +
        "0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 \n" +
        "0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 \n" +
        "0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 \n" +
        "0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 \n" +
        "0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 \n" +
        "0, 0, 0, 0, 0, 0, 0, 2, 0, 0, 0, 0, 0, 0, 0 \n" +
        "0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 \n" +
        "0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 \n" +
        "0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 \n" +
        "0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 \n" +
        "0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 \n" +
        "0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 \n" +
        "0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0";
    [TextArea(1, 15)] [SerializeField] private string takePositions =
        "0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 \n" +
        "0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 \n" +
        "0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 \n" +
        "0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 \n" +
        "0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 \n" +
        "0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 \n" +
        "0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 \n" +
        "0, 0, 0, 0, 0, 0, 0, 2, 0, 0, 0, 0, 0, 0, 0 \n" +
        "0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 \n" +
        "0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 \n" +
        "0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 \n" +
        "0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 \n" +
        "0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 \n" +
        "0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 \n" +
        "0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0";

    public bool isBlocked = false;
    public string owner = "";

    public void SetUpModel(Transform newParent)
    {
        model = Instantiate(modelPrefab);
        model.transform.position = currentPosition;
        model.transform.rotation = Quaternion.identity;
        model.transform.SetParent(newParent);
        if (owner == "player")
            model.GetComponent<SpriteRenderer>().color = Color.beige;
        else
            model.GetComponent<SpriteRenderer>().color = new Color(0.26f, 0.26f, 0.26f);

        if (owner == "player")
            model.GetComponent<PlayerPiece>().piece = this;
    }

    public List<Vector2> PossiblePositions(List<BoardRow> board)
    {
        int[,] pos = ConvertStringToGrid(positions);
        Debug.Log(pos.Length);
        List<Vector2> adjustedPositions = new List<Vector2>();
        for (int x = 0; x < pos.GetLength(0); x++)
        {
            for (int y = 0; y < pos.GetLength(1); y++)
            {
                if (pos[x, y] == 1)
                {
                    Debug.Log("Found a 1");
                    Vector2 newPos = new Vector2((x - 6) + currentPosition.x, (y - 6) + currentPosition.y);
                    if (newPos.x < 8 && newPos.y < 8 && newPos.x > -1 && newPos.y > -1)
                    {
                        Debug.Log("x." + newPos.x + " y." + newPos.y);
                        adjustedPositions.Add(newPos);
                    }
                }
            }
        }
        List<Vector2> canMoveTo = new List<Vector2>();
        foreach (Vector2 nPos in adjustedPositions)
        {
            if (board[(int)nPos.x].column[(int)nPos.y] == null)
                canMoveTo.Add(nPos);
        }
        return canMoveTo;
    }

    public List<Vector2> PossibleTakePositions(List<BoardRow> board)
    {
        int[,] pos = ConvertStringToGrid(takePositions);
        Debug.Log(pos.Length);
        List<Vector2> adjustedTakePositions = new List<Vector2>();
        for (int x = 0; x < pos.GetLength(0); x++)
        {
            for (int y = 0; y < pos.GetLength(1); y++)
            {
                if (pos[x, y] == 1)
                {
                    Vector2 newPos = new Vector2((x - 7) + currentPosition.x, (y - 7) + currentPosition.y);
                    if (newPos.x < 8 && newPos.y < 8 && newPos.x > -1 && newPos.y > -1)
                        adjustedTakePositions.Add(newPos);
                }
            }
        }
        List<Vector2> canMoveTo = new List<Vector2>();
        foreach (Vector2 nPos in adjustedTakePositions)
        {
            if (board[(int)nPos.x].column[(int)nPos.y] != null && board[(int)nPos.x].column[(int)nPos.y].owner != this.owner)
                canMoveTo.Add(nPos);
        }
        return canMoveTo;
    }

    public void MoveToSelectedPosition(Vector2 newPos)
    {
        currentPosition = newPos;
        model.transform.position = newPos;
    }

    public int[,] ConvertStringToGrid(string input)
    {
        string[] rows = input.Trim().Split('\n');

        int rowCount = rows.Length;
        int colCount = rows[0].Split(',').Length;

        int[,] grid = new int[rowCount, colCount];

        for (int y = 0; y < rowCount; y++)
        {
            string[] values = rows[y].Trim().Split(',');

            for (int x = 0; x < colCount; x++)
            {
                grid[y, x] = int.Parse(values[x].Trim());
            }
        }

        return grid;
    }
}
