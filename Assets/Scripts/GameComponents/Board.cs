using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class Board : MonoBehaviour
{
    public ChessPiece[,] theBoard = new ChessPiece[8, 8];

    [SerializeField] ChessPiece[] pieces;

    [SerializeField] Transform pieceParent;

    void Start()
    {
        InitializeBoard();
    }

    void InitializeBoard()
    {
        foreach (ChessPiece piece in pieces)
        {
            GameObject newPiece = piece.model;
            CreatePiece(newPiece, piece);
        }
    }

    void CreatePiece(GameObject newPiece, ChessPiece piece)
    {
        switch (piece.pieceType)
        {
            case ChessPiece.Type.Pawn:
                for (int i = 0; i < 8; i++)
                {
                    ChessPiece chessPiece = Instantiate(piece);
                    if (chessPiece.owner == "player")
                        chessPiece.currentPosition = new Vector2(i, 1);
                    else
                        chessPiece.currentPosition = new Vector2(i, 6);
                    theBoard[(int)chessPiece.currentPosition.x, (int)chessPiece.currentPosition.y] = chessPiece;
                    chessPiece.SetUpModel(pieceParent);
                }
                break;
            case ChessPiece.Type.Rook:
                if (piece.owner == "player")
                {
                    ChessPiece chessPiece = Instantiate(piece);
                    chessPiece.currentPosition = new Vector2(0, 0);
                    theBoard[(int)chessPiece.currentPosition.x, (int)chessPiece.currentPosition.y] = chessPiece;
                    chessPiece.SetUpModel(pieceParent);
                    chessPiece = Instantiate(piece);
                    chessPiece.currentPosition = new Vector2(7, 0);
                    theBoard[(int)chessPiece.currentPosition.x, (int)chessPiece.currentPosition.y] = chessPiece;
                    chessPiece.SetUpModel(pieceParent);
                }
                else
                {
                    ChessPiece chessPiece = Instantiate(piece);
                    chessPiece.currentPosition = new Vector2(0, 7);
                    theBoard[(int)chessPiece.currentPosition.x, (int)chessPiece.currentPosition.y] = chessPiece;
                    chessPiece.SetUpModel(pieceParent);
                    chessPiece = Instantiate(piece);
                    chessPiece.currentPosition = new Vector2(7, 7);
                    theBoard[(int)chessPiece.currentPosition.x, (int)chessPiece.currentPosition.y] = chessPiece;
                    chessPiece.SetUpModel(pieceParent);
                }
                break;
            case ChessPiece.Type.Knight:
                if (piece.owner == "player")
                {
                    ChessPiece chessPiece = Instantiate(piece);
                    chessPiece.currentPosition = new Vector2(1, 0);
                    theBoard[(int)chessPiece.currentPosition.x, (int)chessPiece.currentPosition.y] = chessPiece;
                    chessPiece.SetUpModel(pieceParent);
                    chessPiece = Instantiate(piece);
                    chessPiece.currentPosition = new Vector2(6, 0);
                    theBoard[(int)chessPiece.currentPosition.x, (int)chessPiece.currentPosition.y] = chessPiece;
                    chessPiece.SetUpModel(pieceParent);
                }
                else
                {
                    ChessPiece chessPiece = Instantiate(piece);
                    chessPiece.currentPosition = new Vector2(1, 7);
                    theBoard[(int)chessPiece.currentPosition.x, (int)chessPiece.currentPosition.y] = chessPiece;
                    chessPiece.SetUpModel(pieceParent);
                    chessPiece = Instantiate(piece);
                    chessPiece.currentPosition = new Vector2(6, 7);
                    theBoard[(int)chessPiece.currentPosition.x, (int)chessPiece.currentPosition.y] = chessPiece;
                    chessPiece.SetUpModel(pieceParent);
                }
                break;
            case ChessPiece.Type.Bishop:
                if (piece.owner == "player")
                {
                    ChessPiece chessPiece = Instantiate(piece);
                    chessPiece.currentPosition = new Vector2(2, 0);
                    theBoard[(int)chessPiece.currentPosition.x, (int)chessPiece.currentPosition.y] = chessPiece;
                    chessPiece.SetUpModel(pieceParent);
                    chessPiece = Instantiate(piece);
                    chessPiece.currentPosition = new Vector2(5, 0);
                    theBoard[(int)chessPiece.currentPosition.x, (int)chessPiece.currentPosition.y] = chessPiece;
                    chessPiece.SetUpModel(pieceParent);
                }
                else
                {
                    ChessPiece chessPiece = Instantiate(piece);
                    chessPiece.currentPosition = new Vector2(2, 7);
                    theBoard[(int)chessPiece.currentPosition.x, (int)chessPiece.currentPosition.y] = chessPiece;
                    chessPiece.SetUpModel(pieceParent);
                    chessPiece = Instantiate(piece);
                    chessPiece.currentPosition = new Vector2(5, 7);
                    theBoard[(int)chessPiece.currentPosition.x, (int)chessPiece.currentPosition.y] = chessPiece;
                    chessPiece.SetUpModel(pieceParent);
                }
                break;
            case ChessPiece.Type.Queen:
                if (piece.owner == "player")
                {
                    ChessPiece chessPiece = Instantiate(piece);
                    chessPiece.currentPosition = new Vector2(3, 0);
                    theBoard[(int)chessPiece.currentPosition.x, (int)chessPiece.currentPosition.y] = chessPiece;
                    chessPiece.SetUpModel(pieceParent);
                }
                else
                {
                    ChessPiece chessPiece = Instantiate(piece);
                    chessPiece.currentPosition = new Vector2(3, 7);
                    theBoard[(int)chessPiece.currentPosition.x, (int)chessPiece.currentPosition.y] = chessPiece;
                    chessPiece.SetUpModel(pieceParent);
                }
                break;
            case ChessPiece.Type.King:
                if (piece.owner == "player")
                {
                    ChessPiece chessPiece = Instantiate(piece);
                    chessPiece.currentPosition = new Vector2(4, 0);
                    theBoard[(int)chessPiece.currentPosition.x, (int)chessPiece.currentPosition.y] = chessPiece;
                    chessPiece.SetUpModel(pieceParent);
                }
                else
                {
                    ChessPiece chessPiece = Instantiate(piece);
                    chessPiece.currentPosition = new Vector2(4, 7);
                    theBoard[(int)chessPiece.currentPosition.x, (int)chessPiece.currentPosition.y] = chessPiece;
                    chessPiece.SetUpModel(pieceParent);
                }
                break;
        }
    }

    public void MovePiece(ChessPiece[,] board, ChessPiece piece, Vector2 newPos)
    {
        if (board[(int)newPos.x, (int)newPos.y] != null)
        {
            if (board[(int)newPos.x, (int)newPos.y].model != null)
                Destroy(board[(int)newPos.x, (int)newPos.y].model);
            Destroy(board[(int)newPos.x, (int)newPos.y]);
        }
        board[(int)newPos.x, (int)newPos.y] = piece;
        board[(int)piece.currentPosition.x, (int)piece.currentPosition.y] = null;

        piece.MoveToSelectedPosition(newPos);
    }

    public bool WasOtherKingTaken(string owner)
    {
        bool found = false;
        foreach (ChessPiece piece in theBoard)
        {
            if (piece != null)
            {
                if (piece.owner != owner &&
                    piece.pieceType == ChessPiece.Type.King)
                    found = true;
            }
        }
        return !found;
    }

    public void ReturnAllPiecesToOriginalPosition()
    {
        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                if (theBoard[x,y].currentPosition != new Vector2(x, y))
                {
                    theBoard[x, y].currentPosition = new Vector2(x, y);
                    theBoard[x, y].model.transform.position = new Vector2(x, y);
                }
            }
        }
    }
}