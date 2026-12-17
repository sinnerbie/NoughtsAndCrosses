using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class BoardRow
{
    public List<ChessPiece> column = new List<ChessPiece>();
}

public class Board : MonoBehaviour
{
    [SerializeField] public List<BoardRow> ChessBoard = new List<BoardRow>();

    [SerializeField] ChessPiece[] pieces;

    [SerializeField] Transform pieceParent;

    void Start()
    {
        InitializeBoard();
    }

    void InitializeBoard()
    {
        foreach (BoardRow column in ChessBoard)
        {
            foreach (ChessPiece piece in column.column)
            {
                Destroy(piece.model);
                Destroy(piece);
            }
        }
        ChessBoard.Clear();
        for (int i = 0; i < 8; i++)
        {
            BoardRow newRow = new BoardRow();
            for (int j = 0; j < 8; j++)
                newRow.column.Add(null);
            ChessBoard.Add(newRow);
        }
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
                    ChessBoard[(int)chessPiece.currentPosition.x].column[(int)chessPiece.currentPosition.y] = chessPiece;
                    chessPiece.SetUpModel(pieceParent);
                }
                break;
            case ChessPiece.Type.Rook:
                if (piece.owner == "player")
                {
                    ChessPiece chessPiece = Instantiate(piece);
                    chessPiece.currentPosition = new Vector2(0, 0);
                    ChessBoard[(int)chessPiece.currentPosition.x].column[(int)chessPiece.currentPosition.y] = chessPiece;
                    chessPiece.SetUpModel(pieceParent);
                    chessPiece = Instantiate(piece);
                    chessPiece.currentPosition = new Vector2(7, 0);
                    ChessBoard[(int)chessPiece.currentPosition.x].column[(int)chessPiece.currentPosition.y] = chessPiece;
                    chessPiece.SetUpModel(pieceParent);
                }
                else
                {
                    ChessPiece chessPiece = Instantiate(piece);
                    chessPiece.currentPosition = new Vector2(0, 7);
                    ChessBoard[(int)chessPiece.currentPosition.x].column[(int)chessPiece.currentPosition.y] = chessPiece;
                    chessPiece.SetUpModel(pieceParent);
                    chessPiece = Instantiate(piece);
                    chessPiece.currentPosition = new Vector2(7, 7);
                    ChessBoard[(int)chessPiece.currentPosition.x].column[(int)chessPiece.currentPosition.y] = chessPiece;
                    chessPiece.SetUpModel(pieceParent);
                }
                break;
            case ChessPiece.Type.Knight:
                if (piece.owner == "player")
                {
                    ChessPiece chessPiece = Instantiate(piece);
                    chessPiece.currentPosition = new Vector2(1, 0);
                    ChessBoard[(int)chessPiece.currentPosition.x].column[(int)chessPiece.currentPosition.y] = chessPiece;
                    chessPiece.SetUpModel(pieceParent);
                    chessPiece = Instantiate(piece);
                    chessPiece.currentPosition = new Vector2(6, 0);
                    ChessBoard[(int)chessPiece.currentPosition.x].column[(int)chessPiece.currentPosition.y] = chessPiece;
                    chessPiece.SetUpModel(pieceParent);
                }
                else
                {
                    ChessPiece chessPiece = Instantiate(piece);
                    chessPiece.currentPosition = new Vector2(1, 7);
                    ChessBoard[(int)chessPiece.currentPosition.x].column[(int)chessPiece.currentPosition.y] = chessPiece;
                    chessPiece.SetUpModel(pieceParent);
                    chessPiece = Instantiate(piece);
                    chessPiece.currentPosition = new Vector2(6, 7);
                    ChessBoard[(int)chessPiece.currentPosition.x].column[(int)chessPiece.currentPosition.y] = chessPiece;
                    chessPiece.SetUpModel(pieceParent);
                }
                break;
            case ChessPiece.Type.Bishop:
                if (piece.owner == "player")
                {
                    ChessPiece chessPiece = Instantiate(piece);
                    chessPiece.currentPosition = new Vector2(2, 0);
                    ChessBoard[(int)chessPiece.currentPosition.x].column[(int)chessPiece.currentPosition.y] = chessPiece;
                    chessPiece.SetUpModel(pieceParent);
                    chessPiece = Instantiate(piece);
                    chessPiece.currentPosition = new Vector2(5, 0);
                    ChessBoard[(int)chessPiece.currentPosition.x].column[(int)chessPiece.currentPosition.y] = chessPiece;
                    chessPiece.SetUpModel(pieceParent);
                }
                else
                {
                    ChessPiece chessPiece = Instantiate(piece);
                    chessPiece.currentPosition = new Vector2(2, 7);
                    ChessBoard[(int)chessPiece.currentPosition.x].column[(int)chessPiece.currentPosition.y] = chessPiece;
                    chessPiece.SetUpModel(pieceParent);
                    chessPiece = Instantiate(piece);
                    chessPiece.currentPosition = new Vector2(5, 7);
                    ChessBoard[(int)chessPiece.currentPosition.x].column[(int)chessPiece.currentPosition.y] = chessPiece;
                    chessPiece.SetUpModel(pieceParent);
                }
                break;
            case ChessPiece.Type.Queen:
                if (piece.owner == "player")
                {
                    ChessPiece chessPiece = Instantiate(piece);
                    chessPiece.currentPosition = new Vector2(3, 0);
                    ChessBoard[(int)chessPiece.currentPosition.x].column[(int)chessPiece.currentPosition.y] = chessPiece;
                    chessPiece.SetUpModel(pieceParent);
                }
                else
                {
                    ChessPiece chessPiece = Instantiate(piece);
                    chessPiece.currentPosition = new Vector2(3, 7);
                    ChessBoard[(int)chessPiece.currentPosition.x].column[(int)chessPiece.currentPosition.y] = chessPiece;
                    chessPiece.SetUpModel(pieceParent);
                }
                break;
            case ChessPiece.Type.King:
                if (piece.owner == "player")
                {
                    ChessPiece chessPiece = Instantiate(piece);
                    chessPiece.currentPosition = new Vector2(4, 0);
                    ChessBoard[(int)chessPiece.currentPosition.x].column[(int)chessPiece.currentPosition.y] = chessPiece;
                    chessPiece.SetUpModel(pieceParent);
                }
                else
                {
                    ChessPiece chessPiece = Instantiate(piece);
                    chessPiece.currentPosition = new Vector2(4, 7);
                    ChessBoard[(int)chessPiece.currentPosition.x].column[(int)chessPiece.currentPosition.y] = chessPiece;
                    chessPiece.SetUpModel(pieceParent);
                }
                break;
        }
    }

    public void MovePiece(ChessPiece piece, Vector2 newPos)
    {
        if (ChessBoard[(int)newPos.x].column[(int)newPos.y] != null)
        {
            Destroy(ChessBoard[(int)newPos.x].column[(int)newPos.y].model);
            Destroy(ChessBoard[(int)newPos.x].column[(int)newPos.y]);
        }
        ChessBoard[(int)newPos.x].column[(int)newPos.y] = piece;
        ChessBoard[(int)piece.currentPosition.x].column[(int)piece.currentPosition.y] = null;

        piece.MoveToSelectedPosition(newPos);
    }
}
