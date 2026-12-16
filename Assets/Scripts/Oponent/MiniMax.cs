using System.Collections.Generic;
using UnityEngine;

public class MiniMax : MonoBehaviour
{
    public int FindBestMove(string[] board)
    {
        /*if (board[4] == "") // limit player's options by taking the middle square
            return 4;*/
        int bestMove = -1;
        float bestScore = Mathf.NegativeInfinity;

        string msg = "";
        foreach (string st in board)
            msg += st + ", ";
        Debug.Log(msg);

        for (int i = 0; i < board.Length; i++)
        {
            if (board[i] == "")
            {
                board[i] = "X";
                float score = MinMax(board, 0, false);
                board[i] = "";

                if (score > bestScore)
                {
                    bestScore = score;
                    bestMove = i;
                }
            }
        }

        Debug.Log(bestScore);
        Debug.Log(bestMove);

        return bestMove;
    }

    float MinMax(string[] board, int depth, bool isMaximizing)
    {
        GridPatterns grid = new GridPatterns();
        if (grid.ComparePatterns(board, "X") != 9) // I win
        {
            Debug.Log("Depth: " + depth + " Best Score: 1");
            return 10 - depth;
        }
        if (grid.ComparePatterns(board, "O") != 9) // Player wins
        {
            Debug.Log("Depth: " + depth + " Best Score: -1");
            return depth - 10;
        }

        if (grid.CheckForFilled(board)) // Draw
        {
            Debug.Log("Depth: " + depth + " Best Score: 0");
            return 0;
        }

        if (isMaximizing)
        {
            float bestScore = Mathf.NegativeInfinity;
            for (int i = 0; i < board.Length; i++)
            {
                if (board[i] == "")
                {
                    board[i] = "X";
                    float score = MinMax(board, depth + 1, false);
                    board[i] = "";
                    bestScore = Mathf.Max(score, bestScore);
                }
            }
            Debug.Log("Depth: " + depth + " Best Score: " + bestScore);
            return bestScore;
        }
        else
        {
            float bestScore = Mathf.Infinity;
            for (int i = 0; i < board.Length; i++)
            {
                if (board[i] == "")
                {
                    board[i] = "O";
                    float score = MinMax(board, depth + 1, true);
                    board[i] = "";
                    bestScore = Mathf.Min(score, bestScore);
                }
            }
            Debug.Log("Depth: " + depth + " Best Score: " + bestScore);
            return bestScore;
        }
    }
}
