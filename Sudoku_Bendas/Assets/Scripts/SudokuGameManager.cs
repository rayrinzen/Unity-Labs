using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SudokuGameManager : MonoBehaviour
{
    [Header("Поле")]
    [SerializeField] private Transform gridParent;
    [SerializeField] private SudokuCell cellPrefab;

    [Header("Интерфейс")]
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private TMP_Dropdown difficultyDropdown;
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private Button newGameButton;
    [SerializeField] private Button checkButton;

    private readonly int[,] solution = new int[9, 9];
    private readonly int[,] puzzle = new int[9, 9];
    private readonly SudokuCell[,] cells = new SudokuCell[9, 9];

    private int mistakes;
    private const int MaxMistakes = 3;
    private bool gameEnded;

    private void Start()
    {
        newGameButton.onClick.AddListener(NewGame);
        checkButton.onClick.AddListener(CheckBoard);

        CreateCells();
        NewGame();
    }

    private void CreateCells()
    {
        foreach (Transform child in gridParent)
            Destroy(child.gameObject);

        for (int row = 0; row < 9; row++)
        {
            for (int column = 0; column < 9; column++)
            {
                SudokuCell cell =
                    Instantiate(cellPrefab, gridParent);

                cell.name =
                    $"Cell_{row + 1}_{column + 1}";

                cell.SetReferencesIfMissing();
                cells[row, column] = cell;
            }
        }
    }

    public void NewGame()
    {
        gameEnded = false;
        mistakes = 0;

        resultPanel.SetActive(false);
        statusText.text = $"Помилки: {mistakes}/{MaxMistakes}";

        GenerateSolvedBoard();

        CopyBoard(solution, puzzle);

        int cellsToRemove = GetRemovalCount();
        RemoveCellsWithUniqueSolution(cellsToRemove);

        for (int row = 0; row < 9; row++)
        {
            for (int column = 0; column < 9; column++)
            {
                int value = puzzle[row, column];
                bool fixedCell = value != 0;

                cells[row, column].Initialize(
                    this,
                    row,
                    column,
                    value,
                    fixedCell);
            }
        }
    }

    private int GetRemovalCount()
    {
        switch (difficultyDropdown.value)
        {
            case 0:
                return 35;

            case 1:
                return 43;

            case 2:
                return 50;

            default:
                return 35;
        }
    }

    private void GenerateSolvedBoard()
    {
        ClearBoard(solution);

        FillDiagonalBlocks();

        if (!SolveBoardRandom(solution))
        {
            Debug.LogError(
                "Не вдалося створити заповнене поле судоку.");
        }
    }

    private void FillDiagonalBlocks()
    {
        FillBlock(0, 0);
        FillBlock(3, 3);
        FillBlock(6, 6);
    }

    private void FillBlock(int startRow, int startColumn)
    {
        List<int> numbers = new List<int>
        {
            1, 2, 3, 4, 5, 6, 7, 8, 9
        };

        Shuffle(numbers);

        int index = 0;

        for (int row = 0; row < 3; row++)
        {
            for (int column = 0; column < 3; column++)
            {
                solution[startRow + row, startColumn + column] =
                    numbers[index];

                index++;
            }
        }
    }

    private bool SolveBoardRandom(int[,] board)
    {
        if (!FindEmptyCell(board, out int row, out int column))
            return true;

        List<int> numbers = new List<int>
        {
            1, 2, 3, 4, 5, 6, 7, 8, 9
        };

        Shuffle(numbers);

        foreach (int number in numbers)
        {
            if (!IsSafe(board, row, column, number))
                continue;

            board[row, column] = number;

            if (SolveBoardRandom(board))
                return true;

            board[row, column] = 0;
        }

        return false;
    }

    private void RemoveCellsWithUniqueSolution(int targetRemovalCount)
    {
        List<int> positions = new List<int>();

        for (int i = 0; i < 81; i++)
            positions.Add(i);

        Shuffle(positions);

        int removed = 0;

        foreach (int position in positions)
        {
            if (removed >= targetRemovalCount)
                break;

            int row = position / 9;
            int column = position % 9;
            int backup = puzzle[row, column];

            if (backup == 0)
                continue;

            puzzle[row, column] = 0;

            int[,] copy = new int[9, 9];
            CopyBoard(puzzle, copy);

            int solutionCount = 0;
            CountSolutions(copy, ref solutionCount, 2);

            if (solutionCount == 1)
            {
                removed++;
            }
            else
            {
                puzzle[row, column] = backup;
            }
        }

        Debug.Log(
            $"Створено карту. Прибрано клітинок: {removed}");
    }

    private void CountSolutions(
        int[,] board,
        ref int solutionCount,
        int limit)
    {
        if (solutionCount >= limit)
            return;

        if (!FindEmptyCell(board, out int row, out int column))
        {
            solutionCount++;
            return;
        }

        for (int number = 1; number <= 9; number++)
        {
            if (!IsSafe(board, row, column, number))
                continue;

            board[row, column] = number;

            CountSolutions(
                board,
                ref solutionCount,
                limit);

            board[row, column] = 0;

            if (solutionCount >= limit)
                return;
        }
    }

    private bool FindEmptyCell(
        int[,] board,
        out int resultRow,
        out int resultColumn)
    {
        for (int row = 0; row < 9; row++)
        {
            for (int column = 0; column < 9; column++)
            {
                if (board[row, column] == 0)
                {
                    resultRow = row;
                    resultColumn = column;
                    return true;
                }
            }
        }

        resultRow = -1;
        resultColumn = -1;
        return false;
    }

    private bool IsSafe(
        int[,] board,
        int row,
        int column,
        int number)
    {
        for (int i = 0; i < 9; i++)
        {
            if (board[row, i] == number)
                return false;

            if (board[i, column] == number)
                return false;
        }

        int blockStartRow = row - row % 3;
        int blockStartColumn = column - column % 3;

        for (int localRow = 0; localRow < 3; localRow++)
        {
            for (int localColumn = 0;
                 localColumn < 3;
                 localColumn++)
            {
                if (board[
                    blockStartRow + localRow,
                    blockStartColumn + localColumn] == number)
                {
                    return false;
                }
            }
        }

        return true;
    }

    public void OnCellChanged(SudokuCell cell, int number)
    {
        if (gameEnded || number == 0)
            return;

        int row = cell.Row;
        int column = cell.Column;

        if (number == solution[row, column])
        {
            cell.MarkCorrect();

            if (IsBoardCompleted())
                WinGame();

            return;
        }

        cell.MarkIncorrect();
        mistakes++;

        statusText.text =
            $"Помилки: {mistakes}/{MaxMistakes}";

        if (mistakes >= MaxMistakes)
            LoseGame();
    }

    public void CheckBoard()
    {
        if (gameEnded)
            return;

        bool hasEmptyCells = false;
        bool hasIncorrectCells = false;

        for (int row = 0; row < 9; row++)
        {
            for (int column = 0; column < 9; column++)
            {
                SudokuCell cell = cells[row, column];

                if (cell.Value == 0)
                {
                    hasEmptyCells = true;
                    continue;
                }

                if (cell.Value != solution[row, column])
                {
                    hasIncorrectCells = true;
                    cell.MarkIncorrect();
                }
                else
                {
                    cell.MarkCorrect();
                }
            }
        }

        if (!hasEmptyCells && !hasIncorrectCells)
        {
            WinGame();
        }
        else if (hasIncorrectCells)
        {
            resultText.text =
                "Є неправильні числа.\nСпробуйте ще раз.";

            resultText.color =
                new Color32(239, 83, 80, 255);

            resultPanel.SetActive(true);
            Invoke(nameof(HideResultPanel), 1.5f);
        }
        else
        {
            resultText.text =
                "Поле ще не заповнене.";

            resultText.color =
                new Color32(247, 201, 72, 255);

            resultPanel.SetActive(true);
            Invoke(nameof(HideResultPanel), 1.5f);
        }
    }

    private bool IsBoardCompleted()
    {
        for (int row = 0; row < 9; row++)
        {
            for (int column = 0; column < 9; column++)
            {
                if (cells[row, column].Value !=
                    solution[row, column])
                {
                    return false;
                }
            }
        }

        return true;
    }

    private void WinGame()
    {
        gameEnded = true;

        resultText.text =
            "ПЕРЕМОГА!\nСудоку розв'язано правильно.";

        resultText.color =
            new Color32(102, 187, 106, 255);

        resultPanel.SetActive(true);
        LockAllCells();
    }

    private void LoseGame()
    {
        gameEnded = true;

        resultText.text =
            "ПОРАЗКА!\nВи зробили три помилки.";

        resultText.color =
            new Color32(239, 83, 80, 255);

        resultPanel.SetActive(true);
        LockAllCells();
    }

    private void HideResultPanel()
    {
        if (!gameEnded)
            resultPanel.SetActive(false);
    }

    private void LockAllCells()
    {
        for (int row = 0; row < 9; row++)
        {
            for (int column = 0; column < 9; column++)
            {
                cells[row, column].LockCell();
            }
        }
    }

    private void CopyBoard(int[,] source, int[,] destination)
    {
        for (int row = 0; row < 9; row++)
        {
            for (int column = 0; column < 9; column++)
            {
                destination[row, column] =
                    source[row, column];
            }
        }
    }

    private void ClearBoard(int[,] board)
    {
        for (int row = 0; row < 9; row++)
        {
            for (int column = 0; column < 9; column++)
            {
                board[row, column] = 0;
            }
        }
    }

    private void Shuffle(List<int> values)
    {
        for (int i = values.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);

            int temporary = values[i];
            values[i] = values[randomIndex];
            values[randomIndex] = temporary;
        }
    }
}