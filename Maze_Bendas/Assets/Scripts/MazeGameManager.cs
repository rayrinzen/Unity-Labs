using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MazeGameManager : MonoBehaviour
{
    [Header("Розмір лабіринту")]
    [SerializeField] private int columns = 12;
    [SerializeField] private int rows = 8;
    [SerializeField] private float cellSize = 1f;
    [SerializeField, Range(0f, 1f)]
    private float rightWallChance = 0.5f;
    [SerializeField, Range(0f, 1f)]
    private float bottomWallChance = 0.5f;

    [Header("Об'єкти")]
    [SerializeField] private Transform mazeRoot;
    [SerializeField] private GameObject wallPrefab;
    [SerializeField] private Transform player;
    [SerializeField] private Transform goal;
    [SerializeField] private PlayerController playerController;

    [Header("Інтерфейс")]
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private Button newMazeButton;
    [SerializeField] private Button restartButton;

    [Header("Гра")]
    [SerializeField] private float gameTime = 30f;

    private bool[,] rightWalls;
    private bool[,] bottomWalls;

    private Vector3 playerStartPosition;
    private Vector3 goalPosition;

    private float timeRemaining;
    private bool gameEnded;

    private int nextSetId = 1;

    private void Start()
    {
        newMazeButton.onClick.AddListener(GenerateNewMaze);
        restartButton.onClick.AddListener(RestartCurrentMaze);

        GenerateNewMaze();
    }

    private void Update()
    {
        if (gameEnded)
            return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining < 0f)
            timeRemaining = 0f;

        timerText.text =
            $"Час: {Mathf.CeilToInt(timeRemaining)}";

        if (timeRemaining <= 0f)
            LoseGame();
    }

    public void GenerateNewMaze()
    {
        gameEnded = false;
        resultPanel.SetActive(false);
        playerController.SetMovementEnabled(true);

        timeRemaining = gameTime;
        timerText.text =
            $"Час: {Mathf.CeilToInt(timeRemaining)}";

        ClearMaze();
        GenerateMazeWithEller();
        DrawMaze();
        PlacePlayerAndGoal();
    }

    public void RestartCurrentMaze()
    {
        gameEnded = false;
        resultPanel.SetActive(false);
        playerController.SetMovementEnabled(true);

        timeRemaining = gameTime;
        timerText.text =
            $"Час: {Mathf.CeilToInt(timeRemaining)}";

        player.position = playerStartPosition;
    }

    private void GenerateMazeWithEller()
    {
        rightWalls = new bool[rows, columns];
        bottomWalls = new bool[rows, columns];

        int[] currentSets = new int[columns];
        nextSetId = 1;

        for (int row = 0; row < rows; row++)
        {
            AssignMissingSets(currentSets);

            bool isLastRow = row == rows - 1;

            CreateRightWalls(
                row,
                currentSets,
                isLastRow);

            if (isLastRow)
            {
                for (int column = 0;
                     column < columns;
                     column++)
                {
                    bottomWalls[row, column] = true;
                }

                break;
            }

            CreateBottomWalls(row, currentSets);

            int[] nextRowSets = new int[columns];

            for (int column = 0;
                 column < columns;
                 column++)
            {
                if (!bottomWalls[row, column])
                    nextRowSets[column] = currentSets[column];
                else
                    nextRowSets[column] = 0;
            }

            currentSets = nextRowSets;
        }
    }

    private void AssignMissingSets(int[] sets)
    {
        for (int column = 0;
             column < columns;
             column++)
        {
            if (sets[column] == 0)
            {
                sets[column] = nextSetId;
                nextSetId++;
            }
        }
    }

    private void CreateRightWalls(
        int row,
        int[] sets,
        bool isLastRow)
    {
        for (int column = 0;
             column < columns - 1;
             column++)
        {
            bool sameSet =
                sets[column] == sets[column + 1];

            if (isLastRow)
            {
                if (sameSet)
                {
                    rightWalls[row, column] = true;
                }
                else
                {
                    rightWalls[row, column] = false;

                    MergeSets(
                        sets,
                        sets[column + 1],
                        sets[column]);
                }

                continue;
            }

            bool createWall =
                Random.value < rightWallChance;

            if (sameSet || createWall)
            {
                rightWalls[row, column] = true;
            }
            else
            {
                rightWalls[row, column] = false;

                MergeSets(
                    sets,
                    sets[column + 1],
                    sets[column]);
            }
        }

        rightWalls[row, columns - 1] = true;
    }

    private void CreateBottomWalls(
        int row,
        int[] sets)
    {
        Dictionary<int, List<int>> groups =
            new Dictionary<int, List<int>>();

        for (int column = 0;
             column < columns;
             column++)
        {
            int setId = sets[column];

            if (!groups.ContainsKey(setId))
                groups[setId] = new List<int>();

            groups[setId].Add(column);
        }

        foreach (KeyValuePair<int, List<int>> group
                 in groups)
        {
            List<int> members = group.Value;

            int guaranteedOpening =
                members[Random.Range(0, members.Count)];

            foreach (int column in members)
            {
                if (column == guaranteedOpening)
                {
                    bottomWalls[row, column] = false;
                }
                else
                {
                    bottomWalls[row, column] =
                        Random.value < bottomWallChance;
                }
            }
        }
    }

    private void MergeSets(
        int[] sets,
        int oldSet,
        int newSet)
    {
        for (int column = 0;
             column < columns;
             column++)
        {
            if (sets[column] == oldSet)
                sets[column] = newSet;
        }
    }

    private void DrawMaze()
    {
        float mazeWidth = columns * cellSize;
        float mazeHeight = rows * cellSize;

        Vector2 bottomLeft =
            new Vector2(
                -mazeWidth / 2f,
                -mazeHeight / 2f);

        CreateHorizontalWall(
            bottomLeft.x + mazeWidth / 2f,
            bottomLeft.y + mazeHeight,
            mazeWidth);

        CreateVerticalWall(
            bottomLeft.x,
            bottomLeft.y + mazeHeight / 2f,
            mazeHeight);

        for (int row = 0;
             row < rows;
             row++)
        {
            for (int column = 0;
                 column < columns;
                 column++)
            {
                float cellLeft =
                    bottomLeft.x + column * cellSize;

                float cellBottom =
                    bottomLeft.y +
                    (rows - 1 - row) * cellSize;

                if (rightWalls[row, column])
                {
                    CreateVerticalWall(
                        cellLeft + cellSize,
                        cellBottom + cellSize / 2f,
                        cellSize);
                }

                if (bottomWalls[row, column])
                {
                    CreateHorizontalWall(
                        cellLeft + cellSize / 2f,
                        cellBottom,
                        cellSize);
                }
            }
        }
    }

    private void CreateHorizontalWall(
        float x,
        float y,
        float length)
    {
        GameObject wall =
            Instantiate(
                wallPrefab,
                new Vector3(x, y, 0f),
                Quaternion.identity,
                mazeRoot);

        wall.transform.localScale =
            new Vector3(length, 0.12f, 1f);
    }

    private void CreateVerticalWall(
        float x,
        float y,
        float length)
    {
        GameObject wall =
            Instantiate(
                wallPrefab,
                new Vector3(x, y, 0f),
                Quaternion.identity,
                mazeRoot);

        wall.transform.localScale =
            new Vector3(0.12f, length, 1f);
    }

    private void PlacePlayerAndGoal()
    {
        float mazeWidth = columns * cellSize;
        float mazeHeight = rows * cellSize;

        float left = -mazeWidth / 2f;
        float bottom = -mazeHeight / 2f;

        playerStartPosition =
            new Vector3(
                left + cellSize / 2f,
                bottom + mazeHeight -
                    cellSize / 2f,
                0f);

        goalPosition =
            new Vector3(
                left + mazeWidth -
                    cellSize / 2f,
                bottom + cellSize / 2f,
                0f);

        player.position = playerStartPosition;
        goal.position = goalPosition;
    }

    private void ClearMaze()
    {
        for (int i = mazeRoot.childCount - 1;
             i >= 0;
             i--)
        {
            Destroy(mazeRoot.GetChild(i).gameObject);
        }
    }

    public void PlayerReachedGoal()
    {
        if (gameEnded)
            return;

        gameEnded = true;
        playerController.SetMovementEnabled(false);

        resultText.text =
            "ПЕРЕМОГА!\nВи знайшли вихід із лабіринту.";

        resultText.color =
            new Color32(102, 187, 106, 255);

        resultPanel.SetActive(true);
    }

    private void LoseGame()
    {
        gameEnded = true;
        playerController.SetMovementEnabled(false);

        resultText.text =
            "ПОРАЗКА!\nЧас завершився.";

        resultText.color =
            new Color32(239, 83, 80, 255);

        resultPanel.SetActive(true);
    }
}