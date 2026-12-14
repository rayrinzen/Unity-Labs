using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Game2048Manager : MonoBehaviour
{
    [Header("Поле")]
    [SerializeField] private Transform boardParent;
    [SerializeField] private Tile2048 tilePrefab;

    [Header("Інтерфейс")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text bestText;
    [SerializeField] private Button newGameButton;
    [SerializeField] private Button undoButton;
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private TMP_Text resultText;

    private readonly int[,] board = new int[4, 4];
    private readonly int[,] previousBoard = new int[4, 4];

    private readonly Tile2048[,] tiles =
        new Tile2048[4, 4];

    private readonly bool[,] mergedCells =
        new bool[4, 4];

    private int score;
    private int previousScore;

    private bool hasUndo;
    private bool gameEnded;
    private bool won;

    private Vector2Int lastSpawnPosition =
        new Vector2Int(-1, -1);

    private void Start()
    {
        newGameButton.onClick.AddListener(NewGame);
        undoButton.onClick.AddListener(Undo);

        CreateVisualBoard();
        NewGame();
    }

    private void Update()
    {
        if (gameEnded)
            return;

        if (Input.GetKeyDown(KeyCode.LeftArrow) ||
            Input.GetKeyDown(KeyCode.A))
        {
            PerformMove(Vector2Int.left);
        }
        else if (
            Input.GetKeyDown(KeyCode.RightArrow) ||
            Input.GetKeyDown(KeyCode.D))
        {
            PerformMove(Vector2Int.right);
        }
        else if (
            Input.GetKeyDown(KeyCode.UpArrow) ||
            Input.GetKeyDown(KeyCode.W))
        {
            PerformMove(Vector2Int.up);
        }
        else if (
            Input.GetKeyDown(KeyCode.DownArrow) ||
            Input.GetKeyDown(KeyCode.S))
        {
            PerformMove(Vector2Int.down);
        }
    }

    private void CreateVisualBoard()
    {
        foreach (Transform child in boardParent)
        {
            Destroy(child.gameObject);
        }

        for (int row = 0; row < 4; row++)
        {
            for (int column = 0; column < 4; column++)
            {
                Tile2048 tile =
                    Instantiate(tilePrefab, boardParent);

                tile.name =
                    $"Tile_{row + 1}_{column + 1}";

                tile.SetReferencesIfMissing();

                tiles[row, column] = tile;
            }
        }
    }

    public void NewGame()
    {
        ClearBoard();

        score = 0;
        previousScore = 0;

        hasUndo = false;
        gameEnded = false;
        won = false;

        resultPanel.SetActive(false);

        AddRandomTile();
        AddRandomTile();

        UpdateVisuals();
        UpdateScore();

        PlaySpawnAnimation();
    }

    private void ClearBoard()
    {
        for (int row = 0; row < 4; row++)
        {
            for (int column = 0; column < 4; column++)
            {
                board[row, column] = 0;
                previousBoard[row, column] = 0;
                mergedCells[row, column] = false;
            }
        }
    }

    private void ClearMergeFlags()
    {
        for (int row = 0; row < 4; row++)
        {
            for (int column = 0; column < 4; column++)
            {
                mergedCells[row, column] = false;
            }
        }
    }

    private void PerformMove(Vector2Int direction)
    {
        SavePreviousState();
        ClearMergeFlags();

        int scoreBeforeMove = score;

        bool moved = false;

        if (direction == Vector2Int.left)
            moved = MoveLeft();

        else if (direction == Vector2Int.right)
            moved = MoveRight();

        else if (direction == Vector2Int.up)
            moved = MoveUp();

        else if (direction == Vector2Int.down)
            moved = MoveDown();

        if (!moved)
        {
            // Если реального хода не произошло,
            // возвращаем счёт на всякий случай.
            score = scoreBeforeMove;
            hasUndo = false;

            if (!CanMakeAnyMove())
                LoseGame();

            return;
        }

        hasUndo = true;

        AddRandomTile();

        UpdateVisuals();
        UpdateScore();

        PlayMergeAnimations();
        PlaySpawnAnimation();

        if (!won && Contains2048())
        {
            won = true;
            WinGame();
            return;
        }

        if (!CanMakeAnyMove())
        {
            LoseGame();
        }
    }

    private bool MoveLeft()
    {
        bool moved = false;

        for (int row = 0; row < 4; row++)
        {
            int[] oldLine = GetRow(row);

            bool[] mergePositions;

            int[] newLine =
                MergeLine(oldLine, out mergePositions);

            if (!LinesEqual(oldLine, newLine))
                moved = true;

            SetRow(row, newLine);

            for (int i = 0; i < 4; i++)
            {
                if (mergePositions[i])
                    mergedCells[row, i] = true;
            }
        }

        return moved;
    }

    private bool MoveRight()
    {
        bool moved = false;

        for (int row = 0; row < 4; row++)
        {
            int[] originalLine = GetRow(row);

            int[] reversedLine =
                (int[])originalLine.Clone();

            System.Array.Reverse(reversedLine);

            bool[] mergePositions;

            int[] mergedLine =
                MergeLine(
                    reversedLine,
                    out mergePositions);

            System.Array.Reverse(mergedLine);
            System.Array.Reverse(mergePositions);

            if (!LinesEqual(
                originalLine,
                mergedLine))
            {
                moved = true;
            }

            SetRow(row, mergedLine);

            for (int i = 0; i < 4; i++)
            {
                if (mergePositions[i])
                    mergedCells[row, i] = true;
            }
        }

        return moved;
    }

    private bool MoveUp()
    {
        bool moved = false;

        for (int column = 0; column < 4; column++)
        {
            int[] oldLine = GetColumn(column);

            bool[] mergePositions;

            int[] newLine =
                MergeLine(oldLine, out mergePositions);

            if (!LinesEqual(oldLine, newLine))
                moved = true;

            SetColumn(column, newLine);

            for (int i = 0; i < 4; i++)
            {
                if (mergePositions[i])
                    mergedCells[i, column] = true;
            }
        }

        return moved;
    }

    private bool MoveDown()
    {
        bool moved = false;

        for (int column = 0; column < 4; column++)
        {
            int[] originalLine =
                GetColumn(column);

            int[] reversedLine =
                (int[])originalLine.Clone();

            System.Array.Reverse(reversedLine);

            bool[] mergePositions;

            int[] mergedLine =
                MergeLine(
                    reversedLine,
                    out mergePositions);

            System.Array.Reverse(mergedLine);
            System.Array.Reverse(mergePositions);

            if (!LinesEqual(
                originalLine,
                mergedLine))
            {
                moved = true;
            }

            SetColumn(column, mergedLine);

            for (int i = 0; i < 4; i++)
            {
                if (mergePositions[i])
                    mergedCells[i, column] = true;
            }
        }

        return moved;
    }

    private int[] MergeLine(
        int[] line,
        out bool[] mergePositions)
    {
        List<int> numbers =
            new List<int>();

        foreach (int value in line)
        {
            if (value != 0)
                numbers.Add(value);
        }

        List<int> result =
            new List<int>();

        List<bool> mergeFlags =
            new List<bool>();

        int index = 0;

        while (index < numbers.Count)
        {
            if (
                index < numbers.Count - 1 &&
                numbers[index] ==
                numbers[index + 1])
            {
                int mergedValue =
                    numbers[index] * 2;

                result.Add(mergedValue);
                mergeFlags.Add(true);

                // Очки начисляются за созданную плитку.
                score += mergedValue;

                index += 2;
            }
            else
            {
                result.Add(numbers[index]);
                mergeFlags.Add(false);

                index++;
            }
        }

        while (result.Count < 4)
        {
            result.Add(0);
            mergeFlags.Add(false);
        }

        mergePositions =
            mergeFlags.ToArray();

        return result.ToArray();
    }

    private void AddRandomTile()
    {
        List<Vector2Int> emptyCells =
            new List<Vector2Int>();

        for (int row = 0; row < 4; row++)
        {
            for (int column = 0;
                 column < 4;
                 column++)
            {
                if (board[row, column] == 0)
                {
                    emptyCells.Add(
                        new Vector2Int(
                            column,
                            row));
                }
            }
        }

        if (emptyCells.Count == 0)
        {
            lastSpawnPosition =
                new Vector2Int(-1, -1);

            return;
        }

        Vector2Int selected =
            emptyCells[
                Random.Range(
                    0,
                    emptyCells.Count)];

        // 90% = 2, 10% = 4.
        int newValue =
            Random.value < 0.9f ? 2 : 4;

        board[selected.y, selected.x] =
            newValue;

        lastSpawnPosition = selected;
    }

    private void UpdateVisuals()
    {
        for (int row = 0; row < 4; row++)
        {
            for (int column = 0;
                 column < 4;
                 column++)
            {
                tiles[row, column]
                    .SetValue(
                        board[row, column]);
            }
        }
    }

    private void PlaySpawnAnimation()
    {
        if (
            lastSpawnPosition.x < 0 ||
            lastSpawnPosition.y < 0)
        {
            return;
        }

        tiles[
            lastSpawnPosition.y,
            lastSpawnPosition.x]
            .PlaySpawnAnimation();

        lastSpawnPosition =
            new Vector2Int(-1, -1);
    }

    private void PlayMergeAnimations()
    {
        for (int row = 0; row < 4; row++)
        {
            for (int column = 0;
                 column < 4;
                 column++)
            {
                if (mergedCells[row, column])
                {
                    tiles[row, column]
                        .PlayMergeAnimation();
                }
            }
        }
    }

    private bool CanMakeAnyMove()
    {
        for (int row = 0; row < 4; row++)
        {
            for (int column = 0;
                 column < 4;
                 column++)
            {
                if (board[row, column] == 0)
                    return true;

                if (
                    column < 3 &&
                    board[row, column] ==
                    board[row, column + 1])
                {
                    return true;
                }

                if (
                    row < 3 &&
                    board[row, column] ==
                    board[row + 1, column])
                {
                    return true;
                }
            }
        }

        return false;
    }

    private bool Contains2048()
    {
        for (int row = 0; row < 4; row++)
        {
            for (int column = 0;
                 column < 4;
                 column++)
            {
                if (board[row, column] >= 2048)
                    return true;
            }
        }

        return false;
    }

    private void SavePreviousState()
    {
        for (int row = 0; row < 4; row++)
        {
            for (int column = 0;
                 column < 4;
                 column++)
            {
                previousBoard[row, column] =
                    board[row, column];
            }
        }

        previousScore = score;
    }

    public void Undo()
    {
        if (!hasUndo)
            return;

        for (int row = 0; row < 4; row++)
        {
            for (int column = 0;
                 column < 4;
                 column++)
            {
                board[row, column] =
                    previousBoard[row, column];
            }
        }

        score = previousScore;

        hasUndo = false;
        gameEnded = false;

        resultPanel.SetActive(false);

        ClearMergeFlags();

        lastSpawnPosition =
            new Vector2Int(-1, -1);

        UpdateVisuals();
        UpdateScore();
    }

    private int[] GetRow(int row)
    {
        int[] result = new int[4];

        for (int column = 0;
             column < 4;
             column++)
        {
            result[column] =
                board[row, column];
        }

        return result;
    }

    private void SetRow(
        int row,
        int[] values)
    {
        for (int column = 0;
             column < 4;
             column++)
        {
            board[row, column] =
                values[column];
        }
    }

    private int[] GetColumn(int column)
    {
        int[] result = new int[4];

        for (int row = 0;
             row < 4;
             row++)
        {
            result[row] =
                board[row, column];
        }

        return result;
    }

    private void SetColumn(
        int column,
        int[] values)
    {
        for (int row = 0;
             row < 4;
             row++)
        {
            board[row, column] =
                values[row];
        }
    }

    private bool LinesEqual(
        int[] first,
        int[] second)
    {
        for (int i = 0; i < 4; i++)
        {
            if (first[i] != second[i])
                return false;
        }

        return true;
    }

    private void UpdateScore()
    {
        // ТЕКУЩИЙ СЧЁТ.
        scoreText.text =
            score.ToString();

        int bestScore =
            PlayerPrefs.GetInt(
                "2048BestScore",
                0);

        if (score > bestScore)
        {
            bestScore = score;

            PlayerPrefs.SetInt(
                "2048BestScore",
                bestScore);

            PlayerPrefs.Save();
        }

        bestText.text =
            bestScore.ToString();
    }

    private void WinGame()
    {
        gameEnded = true;

        resultText.text =
            "ПЕРЕМОГА!\nВи отримали плитку 2048!";

        resultText.color =
            new Color32(
                237,
                194,
                46,
                255);

        resultPanel.SetActive(true);
    }

    private void LoseGame()
    {
        gameEnded = true;

        resultText.text =
            "ГРУ ЗАВЕРШЕНО\nНемає доступних ходів.";

        resultText.color =
            new Color32(
                119,
                110,
                101,
                255);

        resultPanel.SetActive(true);
    }
}