using System.Collections.Generic;
using UnityEngine;

public class PlayerPiece : MonoBehaviour
{
    public ChessPiece piece;

    public void Selected()
    {
        if (piece != null)
        {
            FindAnyObjectByType<PlayerInteractionHandler>().ClosePossibleMoves();
            FindAnyObjectByType<PlayerInteractionHandler>().SelectPlayerPiece(piece);
            Board board = FindAnyObjectByType<Board>();
            List<Vector2> positions = piece.PossiblePositions(board.theBoard);
            List<Vector2> takePositions = piece.PossibleTakePositions(board.theBoard);
            FindAnyObjectByType<PlayerInteractionHandler>().ShowPossibleMoves(positions, takePositions);
        }
    }
}
