using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QuizUI : MonoBehaviour
{
    public GameObject quizPanel;
    public TMP_Text questionText;
    public Button[] answerButtons;
    private QuizManager quizManager;

    void Start()
    {
        SetupQuizManager();
        quizPanel.SetActive(false);
    }

    private void SetupQuizManager()
    {
        quizManager = FindObjectOfType<QuizManager>();
        if (quizManager == null)
        {
            Debug.LogError("QuizManager not found!");
        }
        else
        {
            quizManager.quizUI = this;
            Debug.Log("QuizManager successfully linked to QuizUI.");
        }
    }

    public void ShowQuestion(Question question)
    {
        quizPanel.SetActive(true);
        questionText.text = question.questionText;
        Debug.Log("Question shown: " + question.questionText);

        for (int i = 0; i < answerButtons.Length; i++)
        {
            if (answerButtons[i] != null && answerButtons[i].GetComponentInChildren<TMP_Text>() != null)
            {
                answerButtons[i].GetComponentInChildren<TMP_Text>().text = question.answers[i];
                int index = i;
                answerButtons[i].onClick.RemoveAllListeners();
                answerButtons[i].onClick.AddListener(() => quizManager.CheckAnswer(index));
                Debug.Log("Answer button " + i + " text: " + question.answers[i]);
            }
            else
            {
                Debug.LogError("No reply button or TextMeshPro component found: " + i);
            }
        }
    }

    public void CloseQuizPanel()
    {
        if (this != null)
        {
            quizPanel.SetActive(false);
            Debug.Log("Quiz panel is closed.");
        }
        else
        {
            Debug.LogWarning("QuizUI object already destroyed.");
        }
    }
}
