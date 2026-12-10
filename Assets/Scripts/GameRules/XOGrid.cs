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

        if (IsWin() || IsLose())
            FindAnyObjectByType<TurnManager>().DisplayResults();

        if (IsDraw())
        {
            draw = true;
            FindAnyObjectByType<TurnManager>().DisplayResults();
        }
    }

    public bool IsWin()
    {
        GridPatterns pattern = new GridPatterns();
        if (pattern.ComparePatterns(grid, "O"))
            return true;
        return false;
    }

    public bool IsLose()
    {
        GridPatterns pattern = new GridPatterns();
        if (pattern.ComparePatterns(grid, "X"))
            return true;

        return false;
    }

    public bool IsDraw()
    {
        int matches = 0;
        for (int i = 0; i < grid.Length; i++)
            if (grid[i] != "") matches++;

        if (!IsWin() && !IsLose() && matches == grid.Length) return true;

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
