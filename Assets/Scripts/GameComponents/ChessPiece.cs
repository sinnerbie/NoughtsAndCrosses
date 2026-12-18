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

    [SerializeField] private Vector2[] directions;
    [SerializeField] private Vector2[] takeDirections;
    [SerializeField] private int maxDistance;

    public bool isBlocked = false;
    public string owner = "";

    public ChessPiece(ChessPiece other)
    {
        pieceType = other.pieceType;
        currentPosition = other.currentPosition;
        directions = other.directions;
        takeDirections = other.takeDirections;
        maxDistance = other.maxDistance;
        isBlocked = other.isBlocked;
        owner = other.owner;
    }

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

        model.GetComponent<PlayerPiece>().piece = this;
    }

    public List<Vector2> PossiblePositions(List<BoardRow> board)
    {
        List<Vector2> adjustedPositions = new List<Vector2>();
        List<Vector2> canMoveTo = new List<Vector2>();
        List<Vector2> canceledDirection = new List<Vector2>();
        for (int i = 0; i < maxDistance; i++)
        {
            for (int j = 0; j < directions.Length; j++)
            {
                Vector2 newPos = directions[j] * (i + 1) + currentPosition;
                if (newPos.x < 8 && newPos.y < 8 && newPos.x > -1 && newPos.y > -1)
                {
                    if (board[(int)newPos.x].column[(int)newPos.y] == null)
                    {
                        if (!canceledDirection.Contains(directions[j]))
                            canMoveTo.Add(newPos);
                    }
                    else
                        canceledDirection.Add(directions[j]);
                }
            }
        }
        return canMoveTo;
    }

    public List<Vector2> PossibleTakePositions(List<BoardRow> board)
    {
        List<Vector2> canMoveTo = new List<Vector2>();
        List<Vector2> canceledDirection = new List<Vector2>();
        for (int i = 0; i < maxDistance; i++)
        {
            for (int j = 0; j < takeDirections.Length; j++)
            {
                Vector2 newPos = takeDirections[j] * (i + 1) + currentPosition;
                if (newPos.x < 8 && newPos.y < 8 && newPos.x > -1 && newPos.y > -1)
                {
                    if (board[(int)newPos.x].column[(int)newPos.y] != null)
                    {
                        if (board[(int)newPos.x].column[(int)newPos.y].owner != this.owner &&
                            !canceledDirection.Contains(takeDirections[j]))
                        {
                            canMoveTo.Add(newPos);
                            canceledDirection.Add(takeDirections[j]);
                        }
                        else
                            canceledDirection.Add(takeDirections[j]);
                    }
                }
            }
        }
        return canMoveTo;
    }

    public void MoveToSelectedPosition(Vector2 newPos)
    {
        currentPosition = newPos;
        model.transform.position = newPos;
        Board board = FindAnyObjectByType<Board>();
        if (board.CheckForCheck(owner, board.ChessBoard))
            Debug.LogWarning("YOU Win");
    }
}
