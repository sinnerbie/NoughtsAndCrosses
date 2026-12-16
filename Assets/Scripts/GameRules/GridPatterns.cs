using UnityEngine;

public class GridPatterns
{
    public string character = "O";
    public string[][] examples = new string[8][];

    public int ComparePatterns(string[] grid, string newCharacter)
    {
        character = newCharacter;
        SetUpExamples();
        
        for (int j = 0; j < examples.Length; j++)
        {
            bool match = true;
            for (int i = 0; i < examples[j].Length; i++)
            {
                if (examples[j][i] != "" && grid[i] != examples[j][i])
                {
                    match = false;
                    break;
                }
            }

            if (match)
                return j;
        }

        return 9;
    }

    public bool CheckForFilled(string[] grid)
    {
        for (int i = 0; i < grid.Length; i++)
        {
            if (grid[i] == "")
                return false;
        }

        return true;
    }

    void SetUpExamples()
    {
        examples[0] = new string[] { character, character, character,
                                      "", "", "",
                                      "", "", "" };
        examples[1] = new string[] { "", "", "",
                                    character, character, character,
                                     "", "", "" };
        examples[2] = new string[] { "", "", "",
                                     "", "", "",
                                   character, character, character };
        examples[3] = new string[] { character, "", "",
                                     character, "", "",
                                     character, "", "" };
        examples[4] = new string[] { "", character, "",
                                     "", character, "",
                                     "", character, "" };
        examples[5] = new string[] { "", "", character,
                                     "", "", character,
                                     "", "", character };
        examples[6] = new string[] { character, "", "",
                                      "", character, "",
                                      "", "", character };
        examples[7] = new string[] { "", "", character,
                                     "", character, "",
                                     character, "", "" };
    }
}
