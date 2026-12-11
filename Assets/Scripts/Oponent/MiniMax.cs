using System.Collections.Generic;
using UnityEngine;

public class MiniMax : MonoBehaviour
{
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
    
    void MinMax()
    {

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
