using System.Collections.Generic;
using UnityEngine;

public class PlayerInteractionHandler : MonoBehaviour
{
    [SerializeField] GameObject interactBoard;
    public List<GameObject> tiles = new List<GameObject>();
    [SerializeField] Board board;
    ChessPiece selectedPiece;

    void Start()
    {
        BoardTile[] findTiles = FindObjectsByType<BoardTile>(FindObjectsSortMode.None);
        foreach (BoardTile tile in findTiles)
            tiles.Add(tile.gameObject);

        foreach (GameObject tile in tiles)
            tile.SetActive(false);

        interactBoard.SetActive(false);
    }

    public void SelectPlayerPiece(ChessPiece piecePos)
    {
        selectedPiece = piecePos;
        interactBoard.SetActive(true);
    }

    public void CancelSelectPlayerPiece()
    {
        selectedPiece = null;
        interactBoard.SetActive(false);
        ClosePossibleMoves();
    }

    public void SelectTile(Vector2 tilePos)
    {
        if (selectedPiece.owner == "player")
            board.MovePiece(board.theBoard, selectedPiece, tilePos);
        ClosePossibleMoves();
    }

    public void ShowPossibleMoves(List<Vector2> pos, List<Vector2> take)
    {
        foreach (Vector2 position in pos)
        {
            foreach (GameObject tile in tiles)
            {
                if (tile.transform.position.x == position.x &&
                    tile.transform.position.y == position.y)
                {
                    tile.SetActive(true);
                    tile.GetComponent<BoardTile>().UpdateColor(new Color32(0, 127, 255, 127));
                }
            }
        }

        foreach (Vector2 position in take)
        {
            foreach (GameObject tile in tiles)
            {
                if (tile.transform.position.x == position.x &&
                    tile.transform.position.y == position.y)
                {
                    tile.SetActive(true);
                    tile.GetComponent<BoardTile>().UpdateColor(new Color32(255, 0, 0, 127));
                }
            }
        }
    }

    public void ClosePossibleMoves()
    {
        foreach (GameObject tile in tiles)
        {
            tile.GetComponent<BoardTile>().UpdateColor(Color.white);
            tile.SetActive(false);
        }
    }
}
