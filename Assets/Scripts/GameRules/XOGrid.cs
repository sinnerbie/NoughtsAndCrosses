using UnityEngine.UI;
using UnityEngine;

public class XOGrid : MonoBehaviour
{
    [SerializeField] WinningGrids winningGrids;
    [SerializeField] LosingGrids losingGrids;

    public string[] grid = new string[] { "", "", "", "", "", "", "", "", "" };
    public GridButton[] buttons;

    public void UpdateGrid(int id, string value)
    {
        grid[id] = value;
        buttons[id].button.interactable = false;
        buttons[id].value.text = value;

        if (value == "O")
            buttons[id].value.color = Color.blue;
        else
            buttons[id].value.color = Color.red;

        if (IsWin() || IsLose())
            FindAnyObjectByType<TurnManager>().DisplayResults();
    }

    public bool IsWin()
    {
        if (winningGrids.CompareGrids(grid))
            return true;
        return false;
    }

    public bool IsLose()
    {
        if (losingGrids.CompareGrids(grid))
            return true;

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
    }
}
