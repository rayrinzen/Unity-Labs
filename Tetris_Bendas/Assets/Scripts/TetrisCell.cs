using UnityEngine;
using UnityEngine.UI;

public class TetrisCell : MonoBehaviour
{
    [SerializeField] private Image cellImage;

    private static readonly Color32 EmptyColor =
        new Color32(21, 34, 56, 255);

    public void SetReferencesIfMissing()
    {
        if (cellImage == null)
            cellImage = GetComponent<Image>();
    }

    public void SetEmpty()
    {
        SetReferencesIfMissing();
        cellImage.color = EmptyColor;
    }

    public void SetColor(Color32 color)
    {
        SetReferencesIfMissing();
        cellImage.color = color;
    }
}