using System;
using UnityEngine;
using UnityEngine.UI;

public class TurnManager : MonoBehaviour
{
    [SerializeField] XOGrid grid;
    public bool playerTurn = true;

    [SerializeField] GameObject resultWindow;
    [SerializeField] Text resultText;

    public void UpdateGrid(int id)
    {
        if (playerTurn)
            grid.UpdateGrid(id, "O");
        else
            grid.UpdateGrid(id, "X");

        playerTurn = !playerTurn;
    }

    public void DisplayResults()
    {
        resultWindow.SetActive(true);

        if (playerTurn)
        {
            resultText.color = Color.red;
            resultText.text = "You Win! :]";
        }
        else
        {
            resultText.color = Color.blue;
            resultText.text = "You Lose! :[";
        }

        if (grid.draw)
        {
            resultText.color = Color.purple;
            resultText.text = "Draw! :/";
        }
    }

    public void CloseResults()
    {
        resultWindow.SetActive(false);
        grid.ClearGrid();
        playerTurn = true;
    }
}
