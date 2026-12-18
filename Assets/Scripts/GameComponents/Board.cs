using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

[System.Serializable]
public class BoardRow
{
    public List<ChessPiece> column = new List<ChessPiece>();

    public BoardRow Clone()
    {
        return new BoardRow
        {
            column = this.column.Select(obj => obj != null
                ? Object.Instantiate(obj) : null)
            .ToList()
        };
    }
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

    public bool CheckForCheck(string owner, List<BoardRow> board)
    {
        // is King threatened?
        List<Vector2> playersTakePositions = TakeKingPositions(owner, board);
        if (playersTakePositions.Count == 0) return false;
        // can King escape?
        if (CanKingEscape(owner, board)) return true;
        // is threatening piece not capturable?
        if (CanCaptureThreateningPiece(owner, board)) return false;


        return true;
    }

    public List<Vector2> TakeKingPositions(string owner, List<BoardRow> board)
    {
        List<Vector2> playersTakePositions = new List<Vector2>();
        foreach (BoardRow column in board)
        {
            foreach (ChessPiece piece in column.column)
            {
                if (piece != null)
                {
                    if (piece.owner == owner)
                    {
                        List<Vector2> piecePositions = piece.PossibleTakePositions(board);
                        foreach (Vector2 pos in piecePositions)
                        {
                            if (board[(int)pos.x].column[(int)pos.y].pieceType == ChessPiece.Type.King &&
                                board[(int)pos.x].column[(int)pos.y].owner != owner)
                                playersTakePositions.Add(pos);
                        }
                    }
                }
            }
        }
        return playersTakePositions;
    }

    public bool CanKingEscape(string owner, List<BoardRow> board)
    {
        // find possible moves
        ChessPiece king = null;
        foreach (BoardRow column in board)
            foreach (ChessPiece piece in column.column)
                if (piece != null && piece.pieceType == ChessPiece.Type.King && piece.owner != owner) king = piece;
        List<Vector2> newPositions = king.PossiblePositions(board);
        List<Vector2> newTakePositions = king.PossibleTakePositions(board);
        foreach (Vector2 pos in newTakePositions) newPositions.Add(pos);
        if (newPositions.Count == 0) return false;

        // check for and validate escape route
        List<Vector2> validEscape = new List<Vector2>();
        foreach (Vector2 pos in newPositions)
        {
            List<BoardRow> newBoard = board.Select(item => item.Clone()).ToList();
            newBoard[(int)king.currentPosition.x].column[(int)king.currentPosition.y] = null;
            newBoard[(int)pos.x].column[(int)pos.y] = king;
            List<Vector2> kingTakePositions = TakeKingPositions(owner, newBoard);
            foreach (Vector2 tp in kingTakePositions) validEscape.Add(tp);
        }
        if (validEscape.Count == 0) return true;
        return false;
    }

    public bool CanCaptureThreateningPiece(string owner, List<BoardRow> board)
    {
        List<ChessPiece> threats = new List<ChessPiece>();
        foreach (BoardRow column in board)
        {
            foreach (ChessPiece piece in column.column)
            {
                if (piece != null)
                {
                    if (piece.owner == owner)
                    {
                        List<Vector2> piecePositions = piece.PossibleTakePositions(board);
                        foreach (Vector2 pos in piecePositions)
                        {
                            if (board[(int)pos.x].column[(int)pos.y].pieceType == ChessPiece.Type.King &&
                                board[(int)pos.x].column[(int)pos.y].owner != owner)
                                threats.Add(piece);
                        }
                    }
                }
            }
        }
        if (threats.Count > 1) return false;
        List<ChessPiece> takenThreats = new List<ChessPiece>();
        foreach (BoardRow column in board)
        {
            foreach (ChessPiece piece in column.column)
            {
                if (piece != null)
                {
                    if (piece.owner != owner)
                    {
                        List<Vector2> newPos = piece.PossibleTakePositions(board);
                        foreach (Vector2 pos in newPos)
                        {
                            foreach (ChessPiece threat in threats)
                            {
                                if (threat.currentPosition == pos)
                                {
                                    if (!takenThreats.Contains(threat))
                                        takenThreats.Add(threat);
                                }
                            }
                        }
                    }
                }
            }
        }
        if (takenThreats.Count >= threats.Count) return true;
        else
            return false;
    }
}
