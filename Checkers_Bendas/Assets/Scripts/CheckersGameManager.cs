using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CheckersGameManager : MonoBehaviour
{
    private const int Size = 8;

    [Header("Поле")]
    [SerializeField] private Transform boardParent;
    [SerializeField] private CheckersCell cellPrefab;

    [Header("Інтерфейс")]
    [SerializeField] private TMP_Text turnText;
    [SerializeField] private TMP_Text whiteCountText;
    [SerializeField] private TMP_Text redCountText;
    [SerializeField] private TMP_Text hintText;
    [SerializeField] private Button newGameButton;
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private TMP_Text resultText;

    private readonly int[,] pieces =
        new int[Size, Size];

    private readonly bool[,] kings =
        new bool[Size, Size];

    private readonly CheckersCell[,] cells =
        new CheckersCell[Size, Size];

    // 1 = белые
    // 2 = красные
    private int currentPlayer = 1;

    private Vector2Int selected =
        new Vector2Int(-1, -1);

    private List<MoveData> selectedMoves =
        new List<MoveData>();

    private bool gameOver;

    private class MoveData
    {
        public Vector2Int From;
        public Vector2Int To;
        public bool IsCapture;
        public Vector2Int Captured;
    }

    private void Start()
    {
        newGameButton.onClick.AddListener(NewGame);

        CreateBoard();
        NewGame();
    }

    private void CreateBoard()
    {
        foreach (Transform child in boardParent)
            Destroy(child.gameObject);

        for (int row = 0; row < Size; row++)
        {
            for (int column = 0;
                 column < Size;
                 column++)
            {
                CheckersCell cell =
                    Instantiate(
                        cellPrefab,
                        boardParent);

                cell.name =
                    $"Cell_{row}_{column}";

                cell.Initialize(
                    this,
                    row,
                    column);

                cells[row, column] = cell;
            }
        }
    }

    public void NewGame()
    {
        ClearArrays();

        currentPlayer = 1;
        gameOver = false;

        selected =
            new Vector2Int(-1, -1);

        selectedMoves.Clear();

        resultPanel.SetActive(false);

        // Красные сверху.
        for (int row = 0; row < 3; row++)
        {
            for (int column = 0;
                 column < Size;
                 column++)
            {
                if ((row + column) % 2 == 1)
                    pieces[row, column] = 2;
            }
        }

        // Белые снизу.
        for (int row = 5;
             row < Size;
             row++)
        {
            for (int column = 0;
                 column < Size;
                 column++)
            {
                if ((row + column) % 2 == 1)
                    pieces[row, column] = 1;
            }
        }

        RefreshBoard();
        UpdateInterface();
    }

    private void ClearArrays()
    {
        for (int row = 0; row < Size; row++)
        {
            for (int column = 0;
                 column < Size;
                 column++)
            {
                pieces[row, column] = 0;
                kings[row, column] = false;
            }
        }
    }

    public void CellClicked(
        int row,
        int column)
    {
        if (gameOver)
            return;

        Vector2Int clicked =
            new Vector2Int(column, row);

        if (selected.x >= 0)
        {
            foreach (MoveData move in selectedMoves)
            {
                if (move.To == clicked)
                {
                    ExecuteMove(move);
                    return;
                }
            }
        }

        if (pieces[row, column] ==
            currentPlayer)
        {
            SelectPiece(row, column);
        }
    }

    private void SelectPiece(
        int row,
        int column)
    {
        List<MoveData> allCaptures =
            GetAllCaptures(currentPlayer);

        List<MoveData> moves;

        if (allCaptures.Count > 0)
        {
            moves =
                GetCapturesForPiece(
                    row,
                    column);

            if (moves.Count == 0)
            {
                hintText.text =
                    "Бій обов'язковий!\n" +
                    "Оберіть шашку, яка може бити.";

                return;
            }
        }
        else
        {
            moves =
                GetNormalMovesForPiece(
                    row,
                    column);
        }

        selected =
            new Vector2Int(column, row);

        selectedMoves = moves;

        RefreshBoard();

        cells[row, column]
            .HighlightSelected();

        foreach (MoveData move in moves)
        {
            cells[move.To.y, move.To.x]
                .HighlightMove();
        }

        hintText.text =
            moves.Count > 0
            ? "Оберіть зелену клітинку"
            : "Для цієї шашки немає ходу";
    }

    private void ExecuteMove(MoveData move)
    {
        int fromRow = move.From.y;
        int fromColumn = move.From.x;

        int toRow = move.To.y;
        int toColumn = move.To.x;

        int movingPiece =
            pieces[fromRow, fromColumn];

        bool movingKing =
            kings[fromRow, fromColumn];

        pieces[fromRow, fromColumn] = 0;
        kings[fromRow, fromColumn] = false;

        pieces[toRow, toColumn] =
            movingPiece;

        kings[toRow, toColumn] =
            movingKing;

        if (move.IsCapture)
        {
            pieces[
                move.Captured.y,
                move.Captured.x] = 0;

            kings[
                move.Captured.y,
                move.Captured.x] = false;
        }

        // Превращение в дамку.
        if (!kings[toRow, toColumn])
        {
            if (movingPiece == 1 &&
                toRow == 0)
            {
                kings[toRow, toColumn] = true;
            }

            if (movingPiece == 2 &&
                toRow == Size - 1)
            {
                kings[toRow, toColumn] = true;
            }
        }

        if (move.IsCapture)
        {
            List<MoveData> additional =
                GetCapturesForPiece(
                    toRow,
                    toColumn);

            if (additional.Count > 0)
            {
                selected =
                    new Vector2Int(
                        toColumn,
                        toRow);

                selectedMoves = additional;

                RefreshBoard();

                cells[toRow, toColumn]
                    .HighlightSelected();

                foreach (MoveData next
                         in additional)
                {
                    cells[next.To.y, next.To.x]
                        .HighlightMove();
                }

                hintText.text =
                    "Продовжіть бій!";

                UpdateInterface();
                return;
            }
        }

        EndTurn();
    }

    private void EndTurn()
    {
        selected =
            new Vector2Int(-1, -1);

        selectedMoves.Clear();

        currentPlayer =
            currentPlayer == 1 ? 2 : 1;

        RefreshBoard();
        UpdateInterface();

        CheckGameOver();
    }

    private List<MoveData>
        GetNormalMovesForPiece(
            int row,
            int column)
    {
        List<MoveData> result =
            new List<MoveData>();

        int piece = pieces[row, column];

        if (piece == 0)
            return result;

        if (kings[row, column])
        {
            AddKingNormalMoves(
                row,
                column,
                result);

            return result;
        }

        int direction =
            piece == 1 ? -1 : 1;

        int[] columns =
        {
            column - 1,
            column + 1
        };

        foreach (int targetColumn
                 in columns)
        {
            int targetRow =
                row + direction;

            if (!Inside(
                targetRow,
                targetColumn))
            {
                continue;
            }

            if (pieces[
                targetRow,
                targetColumn] == 0)
            {
                result.Add(
                    new MoveData
                    {
                        From =
                            new Vector2Int(
                                column,
                                row),

                        To =
                            new Vector2Int(
                                targetColumn,
                                targetRow),

                        IsCapture = false
                    });
            }
        }

        return result;
    }

    private void AddKingNormalMoves(
        int row,
        int column,
        List<MoveData> result)
    {
        Vector2Int[] directions =
        {
            new Vector2Int(1, 1),
            new Vector2Int(-1, 1),
            new Vector2Int(1, -1),
            new Vector2Int(-1, -1)
        };

        foreach (Vector2Int direction
                 in directions)
        {
            int x = column + direction.x;
            int y = row + direction.y;

            while (Inside(y, x) &&
                   pieces[y, x] == 0)
            {
                result.Add(
                    new MoveData
                    {
                        From =
                            new Vector2Int(
                                column,
                                row),

                        To =
                            new Vector2Int(x, y),

                        IsCapture = false
                    });

                x += direction.x;
                y += direction.y;
            }
        }
    }

    private List<MoveData>
        GetCapturesForPiece(
            int row,
            int column)
    {
        if (pieces[row, column] == 0)
            return new List<MoveData>();

        if (kings[row, column])
        {
            return GetKingCaptures(
                row,
                column);
        }

        return GetRegularCaptures(
            row,
            column);
    }

    private List<MoveData>
        GetRegularCaptures(
            int row,
            int column)
    {
        List<MoveData> result =
            new List<MoveData>();

        int player =
            pieces[row, column];

        Vector2Int[] directions =
        {
            new Vector2Int(1, 1),
            new Vector2Int(-1, 1),
            new Vector2Int(1, -1),
            new Vector2Int(-1, -1)
        };

        foreach (Vector2Int direction
                 in directions)
        {
            int enemyX =
                column + direction.x;

            int enemyY =
                row + direction.y;

            int landingX =
                column + direction.x * 2;

            int landingY =
                row + direction.y * 2;

            if (!Inside(enemyY, enemyX) ||
                !Inside(landingY, landingX))
            {
                continue;
            }

            int enemy =
                pieces[enemyY, enemyX];

            if (enemy != 0 &&
                enemy != player &&
                pieces[
                    landingY,
                    landingX] == 0)
            {
                result.Add(
                    new MoveData
                    {
                        From =
                            new Vector2Int(
                                column,
                                row),

                        To =
                            new Vector2Int(
                                landingX,
                                landingY),

                        IsCapture = true,

                        Captured =
                            new Vector2Int(
                                enemyX,
                                enemyY)
                    });
            }
        }

        return result;
    }

    private List<MoveData>
        GetKingCaptures(
            int row,
            int column)
    {
        List<MoveData> result =
            new List<MoveData>();

        int player =
            pieces[row, column];

        Vector2Int[] directions =
        {
            new Vector2Int(1, 1),
            new Vector2Int(-1, 1),
            new Vector2Int(1, -1),
            new Vector2Int(-1, -1)
        };

        foreach (Vector2Int direction
                 in directions)
        {
            int x = column + direction.x;
            int y = row + direction.y;

            bool foundEnemy = false;
            Vector2Int enemyPosition =
                new Vector2Int(-1, -1);

            while (Inside(y, x))
            {
                int value = pieces[y, x];

                if (value == 0)
                {
                    if (foundEnemy)
                    {
                        result.Add(
                            new MoveData
                            {
                                From =
                                    new Vector2Int(
                                        column,
                                        row),

                                To =
                                    new Vector2Int(
                                        x,
                                        y),

                                IsCapture = true,

                                Captured =
                                    enemyPosition
                            });
                    }

                    x += direction.x;
                    y += direction.y;
                    continue;
                }

                if (value == player)
                    break;

                if (foundEnemy)
                    break;

                foundEnemy = true;

                enemyPosition =
                    new Vector2Int(x, y);

                x += direction.x;
                y += direction.y;
            }
        }

        return result;
    }

    private List<MoveData>
        GetAllCaptures(int player)
    {
        List<MoveData> result =
            new List<MoveData>();

        for (int row = 0;
             row < Size;
             row++)
        {
            for (int column = 0;
                 column < Size;
                 column++)
            {
                if (pieces[row, column] !=
                    player)
                {
                    continue;
                }

                result.AddRange(
                    GetCapturesForPiece(
                        row,
                        column));
            }
        }

        return result;
    }

    private bool PlayerHasAnyMove(
        int player)
    {
        if (GetAllCaptures(player).Count > 0)
            return true;

        for (int row = 0;
             row < Size;
             row++)
        {
            for (int column = 0;
                 column < Size;
                 column++)
            {
                if (pieces[row, column] !=
                    player)
                {
                    continue;
                }

                if (GetNormalMovesForPiece(
                    row,
                    column).Count > 0)
                {
                    return true;
                }
            }
        }

        return false;
    }

    private void CheckGameOver()
    {
        int whiteCount = CountPieces(1);
        int redCount = CountPieces(2);

        if (whiteCount == 0)
        {
            ShowWinner(2);
            return;
        }

        if (redCount == 0)
        {
            ShowWinner(1);
            return;
        }

        if (!PlayerHasAnyMove(
            currentPlayer))
        {
            ShowWinner(
                currentPlayer == 1 ? 2 : 1);
        }
    }

    private int CountPieces(int player)
    {
        int count = 0;

        for (int row = 0;
             row < Size;
             row++)
        {
            for (int column = 0;
                 column < Size;
                 column++)
            {
                if (pieces[row, column] ==
                    player)
                {
                    count++;
                }
            }
        }

        return count;
    }

    private void ShowWinner(int player)
    {
        gameOver = true;

        string winner =
            player == 1
            ? "БІЛІ"
            : "ЧЕРВОНІ";

        resultText.text =
            $"ПЕРЕМОГА!\n{winner} перемогли";

        resultPanel.SetActive(true);
    }

    private bool Inside(
        int row,
        int column)
    {
        return row >= 0 &&
               row < Size &&
               column >= 0 &&
               column < Size;
    }

    private void RefreshBoard()
    {
        for (int row = 0;
             row < Size;
             row++)
        {
            for (int column = 0;
                 column < Size;
                 column++)
            {
                cells[row, column]
                    .ClearHighlight();

                cells[row, column]
                    .SetPiece(
                        pieces[row, column],
                        kings[row, column]);
            }
        }
    }

    private void UpdateInterface()
    {
        int whiteCount = CountPieces(1);
        int redCount = CountPieces(2);

        whiteCountText.text =
            $"БІЛІ: {whiteCount}";

        redCountText.text =
            $"ЧЕРВОНІ: {redCount}";

        turnText.text =
            currentPlayer == 1
            ? "ХІД: БІЛІ"
            : "ХІД: ЧЕРВОНІ";

        turnText.color =
            currentPlayer == 1
            ? Color.white
            : new Color32(239, 68, 68, 255);

        if (!gameOver)
        {
            List<MoveData> captures =
                GetAllCaptures(currentPlayer);

            hintText.text =
                captures.Count > 0
                ? "Є обов'язковий бій!"
                : "Оберіть шашку";
        }
    }
}