using UnityEngine.UI;
using UnityEngine;

public class XOGrid : MonoBehaviour
{
    public string[] grid = new string[] { "", "", "", "", "", "", "", "", "" };
    public GridButton[] buttons;

    public bool draw = false;

    public void UpdateGrid(int id, string value)
    {
        grid[id] = value;
        buttons[id].button.interactable = false;
        buttons[id].value.text = value;

        if (value == "O")
            buttons[id].value.color = Color.red;
        else
            buttons[id].value.color = Color.blue;

        int gridPat = IsWin();

        int windex = IsWin();
        int losdex = IsLose();
        if (windex < 9)
            FindAnyObjectByType<TurnManager>().DisplayResults(windex);

        if (losdex < 9)
            FindAnyObjectByType<TurnManager>().DisplayResults(losdex);

        if (IsDraw())
        {
            draw = true;
            FindAnyObjectByType<TurnManager>().DisplayResults(9);
        }
    }

    public int IsWin()
    {
        GridPatterns pattern = new GridPatterns();
        return pattern.ComparePatterns(grid, "O");
    }

    public int IsLose()
    {
        GridPatterns pattern = new GridPatterns();
        return pattern.ComparePatterns(grid, "X");
    }

    public bool IsDraw()
    {
        int matches = 0;
        for (int i = 0; i < grid.Length; i++)
            if (grid[i] != "") matches++;
        if (IsWin() == 9 && IsLose() == 9)
            if (matches == grid.Length) return true;

        return false;
    }

    public void ClearGrid()
    {
        foreach (GridButton gb in buttons)
        {
            gb.value.text = "";
            gb.button.interactable = true;
        }

        for (int i = 0; i < grid.Length; i++)
            grid[i] = "";

        draw = false;
    }
}
