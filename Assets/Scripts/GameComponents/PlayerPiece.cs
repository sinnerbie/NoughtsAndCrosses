using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerPiece : MonoBehaviour
{
    public ChessPiece piece;

    public void Selected()
    {
        if (piece != null)
        {
            Debug.Log("Clicked");
            FindAnyObjectByType<PlayerInteractionHandler>().ClosePossibleMoves();
            FindAnyObjectByType<PlayerInteractionHandler>().SelectPlayerPiece(piece);
            Board board = FindAnyObjectByType<Board>();
            List<Vector2> positions = piece.PossiblePositions(board.ChessBoard);
            List<Vector2> takePositions = piece.PossibleTakePositions(board.ChessBoard);
            FindAnyObjectByType<PlayerInteractionHandler>().ShowPossibleMoves(positions, takePositions);
        }
    }
}
