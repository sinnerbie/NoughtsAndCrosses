using UnityEngine;

public class WinningGrids : MonoBehaviour
{
    public string[][] examples = new string[8][];
    
    void Awake()
    {
        examples[0] = new string[] { "O", "O", "O", 
                                      "", "", "", 
                                      "", "", "" };
        examples[1] = new string[] { "", "", "", 
                                    "O", "O", "O", 
                                     "", "", "" };
        examples[2] = new string[] { "", "", "", 
                                     "", "", "", 
                                   "O", "O", "O" };
        examples[3] = new string[] { "O", "", "", 
                                     "O", "", "", 
                                     "O", "", "" };
        examples[4] = new string[] { "", "O", "", 
                                     "", "O", "", 
                                     "", "O", "" };
        examples[5] = new string[] { "", "", "O", 
                                     "", "", "O", 
                                     "", "", "O" };
        examples[6] = new string[] { "O", "", "", 
                                      "", "O", "", 
                                      "", "", "O" };
        examples[7] = new string[] { "", "", "O", 
                                     "", "O", "", 
                                     "O", "", "" };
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
