using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SudokuCell : MonoBehaviour
{
    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private Image background;

    private SudokuGameManager gameManager;
    private int row;
    private int column;
    private bool isFixed;
    private bool ignoreChanges;

    public int Row => row;
    public int Column => column;
    public bool IsFixed => isFixed;

    public int Value
    {
        get
        {
            if (string.IsNullOrWhiteSpace(inputField.text))
                return 0;

            return int.TryParse(inputField.text, out int value)
                ? value
                : 0;
        }
    }

    public void Initialize(
        SudokuGameManager manager,
        int cellRow,
        int cellColumn,
        int value,
        bool fixedCell)
    {
        gameManager = manager;
        row = cellRow;
        column = cellColumn;
        isFixed = fixedCell;

        inputField.contentType = TMP_InputField.ContentType.IntegerNumber;
        inputField.characterLimit = 1;
        inputField.onValueChanged.RemoveAllListeners();

        SetValueWithoutNotification(value);

        inputField.readOnly = fixedCell;
        inputField.interactable = !fixedCell;

        TMP_Text textComponent = inputField.textComponent;

        if (fixedCell)
        {
            background.color = new Color32(214, 221, 235, 255);
            textComponent.color = new Color32(21, 33, 56, 255);
        }
        else
        {
            bool alternateBlock =
                ((row / 3) + (column / 3)) % 2 == 0;

            background.color = alternateBlock
                ? new Color32(246, 248, 255, 255)
                : new Color32(232, 238, 250, 255);

            textComponent.color = new Color32(23, 59, 117, 255);
        }

        inputField.onValueChanged.AddListener(OnValueChanged);
    }

    public void SetReferencesIfMissing()
    {
        if (inputField == null)
            inputField = GetComponent<TMP_InputField>();

        if (background == null)
            background = GetComponent<Image>();
    }

    public void SetValueWithoutNotification(int value)
    {
        ignoreChanges = true;
        inputField.SetTextWithoutNotify(value == 0 ? "" : value.ToString());
        ignoreChanges = false;
    }

    public void MarkIncorrect()
    {
        if (!isFixed)
            background.color = new Color32(255, 205, 210, 255);
    }

    public void MarkCorrect()
    {
        if (isFixed)
            return;

        bool alternateBlock =
            ((row / 3) + (column / 3)) % 2 == 0;

        background.color = alternateBlock
            ? new Color32(246, 248, 255, 255)
            : new Color32(232, 238, 250, 255);
    }

    public void LockCell()
    {
        inputField.readOnly = true;
        inputField.interactable = false;
    }

    private void OnValueChanged(string value)
    {
        if (ignoreChanges || isFixed || gameManager == null)
            return;

        if (string.IsNullOrEmpty(value))
        {
            MarkCorrect();
            gameManager.OnCellChanged(this, 0);
            return;
        }

        if (!int.TryParse(value, out int number) ||
            number < 1 ||
            number > 9)
        {
            SetValueWithoutNotification(0);
            return;
        }

        gameManager.OnCellChanged(this, number);
    }
}