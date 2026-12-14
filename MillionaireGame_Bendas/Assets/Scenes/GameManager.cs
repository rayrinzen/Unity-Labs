using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    [System.Serializable]
    public class Question
    {
        public string question;
        public string[] answers;
        public int correctAnswer;
    }

    public Question[] questions;

    public TextMeshProUGUI questionText;
    public TextMeshProUGUI moneyText;
    public TextMeshProUGUI hintText;

    public Button[] answerButtons;

    private bool fiftyUsed = false;
    private bool audienceUsed = false;
    private bool friendUsed = false;

    private int currentQuestion = 0;
    private int money = 0;

    void Start()
    {
        ShowQuestion();
    }

    void ShowQuestion()
    {
        questionText.text =
            questions[currentQuestion].question;

        for (int i = 0; i < 4; i++)
        {
            answerButtons[i]
                .GetComponentInChildren<TextMeshProUGUI>()
                .text =
                questions[currentQuestion]
                .answers[i];

            answerButtons[i].gameObject.SetActive(true);
        }
    }

    public void CheckAnswer(int answerIndex)
    {
        if(answerIndex ==
          questions[currentQuestion]
          .correctAnswer)
        {
            money += 1000;

            moneyText.text =
                money + " грн";

            currentQuestion++;

            if(currentQuestion <
               questions.Length)
            {
                ShowQuestion();
            }
            else
            {
                questionText.text =
                "Вітаємо! Ви стали мільйонером!";
            }
        }
        else
        {
            questionText.text =
            "Неправильна відповідь!";
        }
    }
    public void Use5050()
{
    if (fiftyUsed) return;

    fiftyUsed = true;

    int correct =
        questions[currentQuestion].correctAnswer;

    int hidden = 0;

    for (int i = 0; i < 4; i++)
    {
        if (i != correct && hidden < 2)
        {
            answerButtons[i].gameObject.SetActive(false);
            hidden++;
        }
    }

    hintText.text =
        "50/50 використано";
}

public void UseAudience()
{
    if (audienceUsed) return;

    audienceUsed = true;

    string[] letters = { "A", "B", "C", "D" };

    hintText.text =
        "Зал вважає що правильна відповідь: "
        + letters[
            questions[currentQuestion]
            .correctAnswer];
}

public void UseFriend()
{
    if (friendUsed) return;

    friendUsed = true;

    string[] letters = { "A", "B", "C", "D" };

    hintText.text =
        "Друг радить обрати: "
        + letters[
            questions[currentQuestion]
            .correctAnswer];
}
}