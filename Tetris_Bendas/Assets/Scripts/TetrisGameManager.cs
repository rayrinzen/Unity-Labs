using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TetrisGameManager : MonoBehaviour
{
    private const int Width = 10;
    private const int Height = 20;

    [Header("Поле")]
    [SerializeField] private Transform boardParent;
    [SerializeField] private TetrisCell cellPrefab;

    [Header("Наступна фігура")]
    [SerializeField] private Transform nextParent;

    [Header("Інтерфейс")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button pauseButton;
    [SerializeField] private TMP_Text pauseButtonText;
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private TMP_Text resultText;

    [Header("Швидкість")]
    [SerializeField] private float startFallInterval = 1f;
    [SerializeField] private float minimumFallInterval = 0.12f;

    private readonly int[,] board = new int[Width, Height];

    private readonly TetrisCell[,] boardCells =
        new TetrisCell[Width, Height];

    private readonly TetrisCell[,] nextCells =
        new TetrisCell[4, 4];

    private enum PieceType
    {
        I,
        O,
        T,
        S,
        Z,
        J,
        L
    }

    private readonly Dictionary<PieceType, Vector2Int[]> shapes =
        new Dictionary<PieceType, Vector2Int[]>
        {
            {
                PieceType.I,
                new[]
                {
                    new Vector2Int(-1, 0),
                    new Vector2Int(0, 0),
                    new Vector2Int(1, 0),
                    new Vector2Int(2, 0)
                }
            },
            {
                PieceType.O,
                new[]
                {
                    new Vector2Int(0, 0),
                    new Vector2Int(1, 0),
                    new Vector2Int(0, 1),
                    new Vector2Int(1, 1)
                }
            },
            {
                PieceType.T,
                new[]
                {
                    new Vector2Int(-1, 0),
                    new Vector2Int(0, 0),
                    new Vector2Int(1, 0),
                    new Vector2Int(0, 1)
                }
            },
            {
                PieceType.S,
                new[]
                {
                    new Vector2Int(-1, 0),
                    new Vector2Int(0, 0),
                    new Vector2Int(0, 1),
                    new Vector2Int(1, 1)
                }
            },
            {
                PieceType.Z,
                new[]
                {
                    new Vector2Int(-1, 1),
                    new Vector2Int(0, 1),
                    new Vector2Int(0, 0),
                    new Vector2Int(1, 0)
                }
            },
            {
                PieceType.J,
                new[]
                {
                    new Vector2Int(-1, 1),
                    new Vector2Int(-1, 0),
                    new Vector2Int(0, 0),
                    new Vector2Int(1, 0)
                }
            },
            {
                PieceType.L,
                new[]
                {
                    new Vector2Int(1, 1),
                    new Vector2Int(-1, 0),
                    new Vector2Int(0, 0),
                    new Vector2Int(1, 0)
                }
            }
        };

    private readonly Color32[] pieceColors =
    {
        new Color32(0, 188, 212, 255),
        new Color32(255, 235, 59, 255),
        new Color32(156, 39, 176, 255),
        new Color32(76, 175, 80, 255),
        new Color32(244, 67, 54, 255),
        new Color32(33, 150, 243, 255),
        new Color32(255, 152, 0, 255)
    };

    private PieceType currentType;
    private PieceType nextType;

    private Vector2Int[] currentBlocks;
    private Vector2Int currentPosition;

    private float fallTimer;
    private float fallInterval;

    private int score;
    private int clearedLines;
    private int level;

    private bool gameOver;
    private bool paused;

    private void Start()
    {
        restartButton.onClick.AddListener(NewGame);
        pauseButton.onClick.AddListener(TogglePause);

        CreateBoardCells();
        CreateNextCells();

        NewGame();
    }

    private void Update()
    {
        if (gameOver)
            return;

        if (Input.GetKeyDown(KeyCode.P))
        {
            TogglePause();
            return;
        }

        if (paused)
            return;

        if (Input.GetKeyDown(KeyCode.LeftArrow))
            TryMove(Vector2Int.left);

        if (Input.GetKeyDown(KeyCode.RightArrow))
            TryMove(Vector2Int.right);

        if (Input.GetKeyDown(KeyCode.UpArrow))
            TryRotate();

        if (Input.GetKeyDown(KeyCode.Space))
            HardDrop();

        float currentInterval =
            Input.GetKey(KeyCode.DownArrow)
                ? 0.05f
                : fallInterval;

        fallTimer += Time.deltaTime;

        if (fallTimer >= currentInterval)
        {
            fallTimer = 0f;

            if (!TryMove(Vector2Int.down))
                LockCurrentPiece();
        }

        RenderBoard();
    }

    private void CreateBoardCells()
    {
        foreach (Transform child in boardParent)
            Destroy(child.gameObject);

        for (int visualRow = 0;
             visualRow < Height;
             visualRow++)
        {
            for (int x = 0; x < Width; x++)
            {
                TetrisCell cell =
                    Instantiate(cellPrefab, boardParent);

                int boardY =
                    Height - 1 - visualRow;

                cell.name =
                    $"Cell_{x}_{boardY}";

                cell.SetReferencesIfMissing();
                cell.SetEmpty();

                boardCells[x, boardY] = cell;
            }
        }
    }

    private void CreateNextCells()
    {
        foreach (Transform child in nextParent)
            Destroy(child.gameObject);

        for (int visualRow = 0;
             visualRow < 4;
             visualRow++)
        {
            for (int x = 0; x < 4; x++)
            {
                TetrisCell cell =
                    Instantiate(cellPrefab, nextParent);

                int y = 3 - visualRow;

                cell.name =
                    $"NextCell_{x}_{y}";

                cell.SetReferencesIfMissing();
                cell.SetEmpty();

                nextCells[x, y] = cell;
            }
        }
    }

    public void NewGame()
    {
        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
                board[x, y] = 0;
        }

        score = 0;
        clearedLines = 0;
        level = 1;

        fallInterval = startFallInterval;
        fallTimer = 0f;

        gameOver = false;
        paused = false;

        resultPanel.SetActive(false);

        pauseButtonText.text = "ПАУЗА";

        nextType = RandomPiece();

        SpawnNextPiece();
        UpdateInterface();
        RenderBoard();
    }

    private void SpawnNextPiece()
    {
        currentType = nextType;
        nextType = RandomPiece();

        currentBlocks =
            CloneBlocks(shapes[currentType]);

        currentPosition =
            new Vector2Int(4, 18);

        fallTimer = 0f;

        DrawNextPiece();

        if (!IsValidPosition(
            currentPosition,
            currentBlocks))
        {
            EndGame();
        }
    }

    private PieceType RandomPiece()
    {
        return (PieceType)Random.Range(0, 7);
    }

    private Vector2Int[] CloneBlocks(
        Vector2Int[] source)
    {
        Vector2Int[] result =
            new Vector2Int[source.Length];

        for (int i = 0; i < source.Length; i++)
            result[i] = source[i];

        return result;
    }

    private bool TryMove(Vector2Int direction)
    {
        Vector2Int targetPosition =
            currentPosition + direction;

        if (!IsValidPosition(
            targetPosition,
            currentBlocks))
        {
            return false;
        }

        currentPosition = targetPosition;
        return true;
    }

    private void TryRotate()
    {
        if (currentType == PieceType.O)
            return;

        Vector2Int[] rotated =
            new Vector2Int[currentBlocks.Length];

        for (int i = 0;
             i < currentBlocks.Length;
             i++)
        {
            Vector2Int block =
                currentBlocks[i];

            rotated[i] =
                new Vector2Int(
                    block.y,
                    -block.x);
        }

        Vector2Int[] kickOffsets =
        {
            Vector2Int.zero,
            Vector2Int.left,
            Vector2Int.right,
            Vector2Int.up,
            new Vector2Int(-2, 0),
            new Vector2Int(2, 0)
        };

        foreach (Vector2Int kick in kickOffsets)
        {
            Vector2Int testPosition =
                currentPosition + kick;

            if (IsValidPosition(
                testPosition,
                rotated))
            {
                currentPosition = testPosition;
                currentBlocks = rotated;
                return;
            }
        }
    }

    private bool IsValidPosition(
        Vector2Int position,
        Vector2Int[] blocks)
    {
        foreach (Vector2Int block in blocks)
        {
            Vector2Int cell =
                position + block;

            if (cell.x < 0 ||
                cell.x >= Width ||
                cell.y < 0 ||
                cell.y >= Height)
            {
                return false;
            }

            if (board[cell.x, cell.y] != 0)
                return false;
        }

        return true;
    }

    private void HardDrop()
    {
        while (TryMove(Vector2Int.down))
        {
            score += 2;
        }

        LockCurrentPiece();
    }

    private void LockCurrentPiece()
    {
        int colorIndex =
            (int)currentType + 1;

        foreach (Vector2Int block in currentBlocks)
        {
            Vector2Int cell =
                currentPosition + block;

            if (cell.x >= 0 &&
                cell.x < Width &&
                cell.y >= 0 &&
                cell.y < Height)
            {
                board[cell.x, cell.y] =
                    colorIndex;
            }
        }

        int lines = ClearFullLines();

        AddScoreForLines(lines);
        UpdateLevelAndSpeed();

        SpawnNextPiece();
        UpdateInterface();
        RenderBoard();
    }

    private int ClearFullLines()
    {
        int removed = 0;

        for (int y = 0; y < Height;)
        {
            if (IsLineFull(y))
            {
                RemoveLine(y);
                removed++;
            }
            else
            {
                y++;
            }
        }

        clearedLines += removed;
        return removed;
    }

    private bool IsLineFull(int y)
    {
        for (int x = 0; x < Width; x++)
        {
            if (board[x, y] == 0)
                return false;
        }

        return true;
    }

    private void RemoveLine(int lineY)
    {
        for (int y = lineY;
             y < Height - 1;
             y++)
        {
            for (int x = 0;
                 x < Width;
                 x++)
            {
                board[x, y] =
                    board[x, y + 1];
            }
        }

        for (int x = 0; x < Width; x++)
            board[x, Height - 1] = 0;
    }

    private void AddScoreForLines(int lines)
    {
        int multiplier = level;

        switch (lines)
        {
            case 1:
                score += 100 * multiplier;
                break;

            case 2:
                score += 300 * multiplier;
                break;

            case 3:
                score += 500 * multiplier;
                break;

            case 4:
                score += 800 * multiplier;
                break;
        }
    }

    private void UpdateLevelAndSpeed()
    {
        level = clearedLines / 10 + 1;

        fallInterval =
            Mathf.Max(
                minimumFallInterval,
                startFallInterval -
                (level - 1) * 0.08f);
    }

    private void RenderBoard()
    {
        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                int value = board[x, y];

                if (value == 0)
                {
                    boardCells[x, y].SetEmpty();
                }
                else
                {
                    boardCells[x, y]
                        .SetColor(
                            pieceColors[value - 1]);
                }
            }
        }

        if (gameOver)
            return;

        Color32 activeColor =
            pieceColors[(int)currentType];

        foreach (Vector2Int block in currentBlocks)
        {
            Vector2Int cell =
                currentPosition + block;

            if (cell.x >= 0 &&
                cell.x < Width &&
                cell.y >= 0 &&
                cell.y < Height)
            {
                boardCells[cell.x, cell.y]
                    .SetColor(activeColor);
            }
        }
    }

    private void DrawNextPiece()
    {
        for (int x = 0; x < 4; x++)
        {
            for (int y = 0; y < 4; y++)
                nextCells[x, y].SetEmpty();
        }

        Vector2Int[] preview =
            shapes[nextType];

        Color32 previewColor =
            pieceColors[(int)nextType];

        foreach (Vector2Int block in preview)
        {
            int previewX = block.x + 1;
            int previewY = block.y + 1;

            if (previewX >= 0 &&
                previewX < 4 &&
                previewY >= 0 &&
                previewY < 4)
            {
                nextCells[previewX, previewY]
                    .SetColor(previewColor);
            }
        }
    }

    private void UpdateInterface()
    {
        scoreText.text =
            $"РАХУНОК: {score}\n" +
            $"ЛІНІЇ: {clearedLines}    " +
            $"РІВЕНЬ: {level}";
    }

    public void TogglePause()
    {
        if (gameOver)
            return;

        paused = !paused;

        pauseButtonText.text =
            paused ? "ПРОДОВЖИТИ" : "ПАУЗА";

        if (paused)
        {
            resultText.text =
                "ПАУЗА\nНатисніть P або кнопку";

            resultText.color =
                new Color32(91, 192, 235, 255);

            resultPanel.SetActive(true);
        }
        else
        {
            resultPanel.SetActive(false);
        }
    }

    private void EndGame()
    {
        gameOver = true;

        resultText.text =
            $"ГРУ ЗАВЕРШЕНО\nРахунок: {score}";

        resultText.color =
            new Color32(244, 67, 54, 255);

        resultPanel.SetActive(true);
    }
}