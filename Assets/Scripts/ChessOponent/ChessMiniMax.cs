using System.Collections.Generic;
using UnityEngine;

public class ChessMiniMax : MonoBehaviour
{
    [SerializeField] Board chessBoard;

    public void EnemyTurn()
    {
        List<Vector2> moveToMake = FindBestMove(chessBoard.theBoard);
        chessBoard.MovePiece(chessBoard.theBoard, chessBoard.theBoard[(int)moveToMake[0].x, (int)moveToMake[0].y], moveToMake[1]);
    }

    public List<Vector2> FindBestMove(ChessPiece[,] board)
    {
        List<Vector2> bestMove = new List<Vector2>(2);
        float bestScore = Mathf.NegativeInfinity;

        for (int y = 0; y < 8; y++)
        {
            for (int x = 0; x < 8; x++)
            {
                if (board[x,y] != null && board[x,y].owner == "enemy")
                {
                    List<Vector2> possibleMoves = board[x, y].PossiblePositions(board);
                    List<Vector2> takeMoves = board[x, y].PossibleTakePositions(board);
                    foreach (Vector2 tm in takeMoves)
                        possibleMoves.Add(tm);

                    ChessPiece[,] newBoard = Utility.Clone2DArray(board);
                    foreach (Vector2 pos in possibleMoves)
                    {
                        chessBoard.MovePiece(newBoard, newBoard[x,y], pos);
                        float score = MiniMax(newBoard, 0, false);
                        newBoard = Utility.Clone2DArray(board);
                        if (score > bestScore)
                        {
                            bestScore = score;
                            bestMove[0] = new Vector2(x, y);
                            bestMove[1] = pos;
                        }
                    }
                }
            }
        }
        chessBoard.ReturnAllPiecesToOriginalPosition();
        Debug.Log("Found a move");
        return bestMove;
    }

    public float MiniMax(ChessPiece[,] board, int depth, bool isMaximizing)
    {
        if (chessBoard.WasOtherKingTaken("enemy"))
            return 10 - depth;
        if (chessBoard.WasOtherKingTaken("player"))
            return depth - 10;
        
        if (isMaximizing)
        {
            float bestScore = Mathf.NegativeInfinity;
            for (int y = 0; y < 8; y++)
            {
                for (int x = 0; x < 8; x++)
                {
                    if (board[x, y] != null && board[x,y].owner == "enemy")
                    {
                        List<Vector2> possibleMoves = board[x, y].PossiblePositions(board);
                        List<Vector2> takeMoves = board[x, y].PossibleTakePositions(board);
                        foreach (Vector2 tm in takeMoves)
                            possibleMoves.Add(tm);

                        ChessPiece[,] newBoard = Utility.Clone2DArray(board);
                        foreach (Vector2 pos in possibleMoves)
                        {
                            chessBoard.MovePiece(newBoard, newBoard[x, y], pos);
                            float score = MiniMax(newBoard, depth + 1, false);
                            newBoard = Utility.Clone2DArray(board);
                            bestScore = Mathf.Max(score, bestScore);
                        }
                    }
                }
            }
            return bestScore;
        }
        else
        {
            float bestScore = Mathf.Infinity;
            for (int y = 0; y < 8; y++)
            {
                for (int x = 0; x < 8; x++)
                {
                    if (board[x, y] != null && board[x, y].owner == "player")
                    {
                        List<Vector2> possibleMoves = board[x, y].PossiblePositions(board);
                        List<Vector2> takeMoves = board[x, y].PossibleTakePositions(board);
                        foreach (Vector2 tm in takeMoves)
                            possibleMoves.Add(tm);

                        ChessPiece[,] newBoard = Utility.Clone2DArray(board);
                        foreach (Vector2 pos in possibleMoves)
                        {
                            chessBoard.MovePiece(newBoard, newBoard[x, y], pos);
                            float score = MiniMax(newBoard, depth + 1, false);
                            newBoard = Utility.Clone2DArray(board); ;
                            bestScore = Mathf.Min(score, bestScore);
                        }
                    }
                }
            }
            return bestScore;
        }
    }
}
