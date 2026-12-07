using UnityEngine;

public class LosingGrids : MonoBehaviour
{
    public string[][] examples = new string[8][];
    
    void Awake()
    {
        examples[0] = new string[] { "X", "X", "X", 
                                      "", "", "", 
                                      "", "", "" };
        examples[1] = new string[] { "", "", "", 
                                    "X", "X", "X", 
                                     "", "", "" };
        examples[2] = new string[] { "", "", "", 
                                     "", "", "", 
                                   "X", "X", "X" };
        examples[3] = new string[] { "X", "", "", 
                                     "X", "", "", 
                                     "X", "", "" };
        examples[4] = new string[] { "", "X", "", 
                                     "", "X", "", 
                                     "", "X", "" };
        examples[5] = new string[] { "", "", "X", 
                                     "", "", "X", 
                                     "", "", "X" };
        examples[6] = new string[] { "X", "", "", 
                                      "", "X", "", 
                                      "", "", "X" };
        examples[7] = new string[] { "", "", "X", 
                                     "", "X", "", 
                                     "X", "", "" };
    }

    public bool CompareGrids(string[] grid)
    {
        foreach (string[] ex in examples)
        {
            int matches = 0;
            for (int i = 0; i < ex.Length; i++)
            {
                if (ex[i] == grid[i] && ex[i] != "")
                    matches++;
            }
            if (matches == 3) return true;
        }

        return false;
    }
}
