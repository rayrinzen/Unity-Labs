using UnityEngine;
using UnityEngine.UI;

public class CheckersCell : MonoBehaviour
{
    [SerializeField] private Image background;
    [SerializeField] private Button button;
    [SerializeField] private Image pieceImage;
    [SerializeField] private TMPro.TMP_Text kingText;

    private CheckersGameManager manager;

    private int row;
    private int column;

    public int Row => row;
    public int Column => column;

    public void SetReferencesIfMissing()
    {
        if (background == null)
            background = GetComponent<Image>();

        if (button == null)
            button = GetComponent<Button>();
    }

    public void Initialize(
        CheckersGameManager gameManager,
        int cellRow,
        int cellColumn)
    {
        SetReferencesIfMissing();

        manager = gameManager;
        row = cellRow;
        column = cellColumn;

        bool dark =
            (row + column) % 2 == 1;

        background.color =
            dark
            ? new Color32(118, 76, 52, 255)
            : new Color32(240, 217, 181, 255);

        button.interactable = dark;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(OnClicked);

        ClearHighlight();
    }

    public void SetPiece(
        int piece,
        bool isKing)
    {
        if (pieceImage == null)
            return;

        if (piece == 0)
        {
            pieceImage.gameObject.SetActive(false);

            if (kingText != null)
                kingText.gameObject.SetActive(false);

            return;
        }

        pieceImage.gameObject.SetActive(true);

        if (piece == 1)
        {
            pieceImage.color =
                new Color32(245, 245, 245, 255);
        }
        else
        {
            pieceImage.color =
                new Color32(239, 68, 68, 255);
        }

        if (kingText != null)
        {
            kingText.gameObject.SetActive(isKing);

            if (isKing)
            {
                kingText.text = "★";

                kingText.color =
                    piece == 1
                    ? new Color32(245, 158, 11, 255)
                    : new Color32(255, 215, 0, 255);
            }
        }
    }

    public void HighlightSelected()
    {
        background.color =
            new Color32(59, 130, 246, 255);
    }

    public void HighlightMove()
    {
        background.color =
            new Color32(34, 197, 94, 255);
    }

    public void ClearHighlight()
    {
        bool dark =
            (row + column) % 2 == 1;

        background.color =
            dark
            ? new Color32(118, 76, 52, 255)
            : new Color32(240, 217, 181, 255);
    }

    private void OnClicked()
    {
        if (manager != null)
            manager.CellClicked(row, column);
    }
}