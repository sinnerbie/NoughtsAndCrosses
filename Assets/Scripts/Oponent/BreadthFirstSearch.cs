using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class BreadthFirstSearch : MonoBehaviour
{
    private PatternNode goalNode;
    public List<PatternNode> CreateGraph(string[] start)
    {
        Queue<PatternNode> queue = new Queue<PatternNode>();
        HashSet<PatternNode> visited = new HashSet<PatternNode>();
        List<PatternNode> graph = new List<PatternNode>();
        PatternNode firstNode = new PatternNode("O", start, 9);
        queue.Enqueue(firstNode);
        visited.Add(firstNode);
        graph.Add(firstNode);

        while (queue.Count > 0)
        {
            PatternNode currentNode = queue.Dequeue();

            GridPatterns grid = new GridPatterns();
            if (grid.CheckForFilled(currentNode.pattern) || grid.ComparePatterns(currentNode.pattern, currentNode.shape) < 9)
                continue;

            List<PatternNode> branch = new List<PatternNode>();
            if (currentNode.shape == "O")
                branch = ExpandNode(currentNode.pattern, "X");
            else
                branch = ExpandNode(currentNode.pattern, "O");

            currentNode.childNodes = branch;

            foreach (PatternNode pn in currentNode.childNodes)
            {
                PatternNode next = pn;
                if (!visited.Contains(next))
                {
                    queue.Enqueue(next);
                    visited.Add(next);
                    graph.Add(next);
                }
            }
        }

        return graph;
    }

    public Dictionary<PatternNode, PatternNode> BFS(List<PatternNode> graph)
    {
        goalNode = null;
        Queue<PatternNode> queue = new Queue<PatternNode>();
        List<PatternNode> visited = new List<PatternNode>();
        Dictionary<PatternNode, PatternNode> predecessor = new Dictionary<PatternNode, PatternNode>();

        queue.Enqueue(graph[0]);
        visited.Add(graph[0]);

        GridPatterns grid = new GridPatterns();
        while (queue.Count > 0)
        {
            PatternNode currentNode = queue.Dequeue();
            
            if (grid.CheckForFilled(currentNode.pattern) || grid.ComparePatterns(currentNode.pattern, currentNode.shape) < 9)
            {
                if (currentNode.shape == "X")
                {
                    goalNode = currentNode;
                    return predecessor;
                }

                continue;
            }

            foreach (PatternNode node in currentNode.childNodes)
            {
                PatternNode next = node;
                if (!visited.Contains(next))
                {
                    queue.Enqueue(next);
                    visited.Add(next);
                    predecessor[next] = currentNode;
                }
            }
        }

        return predecessor;
    }

    public int FindPath(string[] start, Dictionary<PatternNode, PatternNode> predecessor)
    {
        List<PatternNode> path = new List<PatternNode>();
        PatternNode currentNode = goalNode;
        path.Add(currentNode);

        Debug.Log("currentNode is null: " + (currentNode == null));
        Debug.Log("currentNode.pattern is null: " + (currentNode.pattern == null));
        Debug.Log("start is null: " + (start == null));

        while (predecessor.ContainsKey(currentNode))
        {
            PatternNode parentNode = predecessor[currentNode];
            if (parentNode.pattern.SequenceEqual(start))
            {
                return currentNode.changedIndex;
            }
            currentNode = parentNode;
        }
        
        return currentNode.changedIndex;
    }

    List<PatternNode> ExpandNode(string[] pattern, string shape)
    {
        List<PatternNode> expandedNodes = new List<PatternNode>();

        for (int i = 0; i < pattern.Length; i++)
        {
            if (pattern[i] == "")
            {
                string[] newPattern = (string[])pattern.Clone();
                newPattern[i] = shape;
                expandedNodes.Add(new PatternNode(shape, newPattern, i));
            }
        }

        return expandedNodes;
    }
}
