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
