using System;
using UnityEngine;
using UnityEngine.UI;

public class TurnManager : MonoBehaviour
{
    [SerializeField] XOGrid grid;
    public bool playerTurn = true;

    [SerializeField] GameObject resultWindow;
    [SerializeField] Text resultText;

    [SerializeField] Image[] connectedScores;

    [SerializeField] OponentActions AIOponent;
    public bool challengeOpponent = false;

    public void UpdateGrid(int id)
    {
        if (playerTurn)
            grid.UpdateGrid(id, "O");
        else
            grid.UpdateGrid(id, "X");

        playerTurn = !playerTurn;

        if (resultWindow.activeSelf) return;
        if (challengeOpponent && !playerTurn)
            AIOponent.Invoke("PlaceIcon", 1);
    }

    public void DisplayResults(int pattern)
    {
        resultWindow.SetActive(true);

        if (playerTurn)
        {
            resultText.color = Color.red;
            resultText.text = "You Win! :]";
            if (pattern != 9)
                connectedScores[pattern].color = new Color32(255, 0, 0, 255);
        }
        else
        {
            resultText.color = Color.blue;
            resultText.text = "You Lose! :[";
            if (pattern != 9)
                connectedScores[pattern].color = new Color32(0, 0, 255, 255);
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

        foreach (Image img in connectedScores)
            img.color = new Color32(0, 0, 0, 0);
    }
}
