using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using NUnit.Framework;

public class OponentActions : MonoBehaviour
{
    [SerializeField] XOGrid _grid;
    [SerializeField] BreadthFirstSearch _BFS;
    [SerializeField] MiniMax _miniMax;
    [SerializeField] Button[] gridPositions;

    public bool perfectFoe = false;

    void Start()
    {
        string[] board = new string[]
        {
            "X", "O", "X",
            "O", "X", "O",
            "O", "O", "X"
        };

        string[] board2 = new string[]
        {
            "X", "O", "X",
            "O", "X", "O",
            "O", "O", "O"
        };

        GridPatterns grid = new GridPatterns();
        Debug.Log("X wins with pattern " + grid.ComparePatterns(board, "X"));
        Debug.Log("O wins with pattern " + grid.ComparePatterns(board2, "O"));
    }

    public void PlaceIcon()
    {
        if (!perfectFoe)
        {
            List<PatternNode> graph = new List<PatternNode>();
            graph = _BFS.CreateGraph(_grid.grid);
            int index = _BFS.FindPath(_grid.grid, _BFS.BFS(graph));
            gridPositions[index].onClick.Invoke();
        }
        else
        {
            int index = _miniMax.FindBestMove(_grid.grid);
            gridPositions[index].onClick.Invoke();
        }
    }
}
