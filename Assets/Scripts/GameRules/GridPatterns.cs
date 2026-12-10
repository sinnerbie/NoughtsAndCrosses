using UnityEngine;

public class GridPatterns
{
    public string character = "O";
    public string[][] examples = new string[8][];

    public bool ComparePatterns(string[] grid, string newCharacter)
    {
        character = newCharacter;
        SetUpExamples();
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
