using System.Collections.Generic;

public class PatternNode
{
    public string shape;
    public string[] pattern;
    public int changedIndex;

    public List<PatternNode> childNodes;

    public PatternNode(string _shape, string[] _pattern, int i)
    {
        shape = _shape;
        pattern = _pattern;
        changedIndex = i;
        childNodes = new List<PatternNode>();
    }
}
