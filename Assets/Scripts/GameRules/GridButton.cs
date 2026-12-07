using UnityEngine.UI;
using UnityEngine;

public class GridButton : MonoBehaviour
{
    public Text value;
    public Button button;

    [SerializeField] int position;

    void Awake()
    {
        position = int.Parse(gameObject.name[17].ToString());
    }

    public void ChangeValue()
    {
        FindFirstObjectByType<TurnManager>().UpdateGrid(position);
    }
}
