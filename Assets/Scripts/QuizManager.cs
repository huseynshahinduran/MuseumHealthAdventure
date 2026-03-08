using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class QuizManager : MonoBehaviour
{
    public QuestionManager questionManager;
    public QuizUI quizUI;
    private Question currentQuestion;
    private Door currentDoor;

    void Start()
    {
        SetupQuizUI();

        if (quizUI == null)
        {
            Debug.LogError("QuizUI is null after scene load.");
        }
    }

    private void SetupQuizUI()
    {
        if (quizUI == null)
        {
            quizUI = FindObjectOfType<QuizUI>();
            if (quizUI == null)
            {
                GameObject quizUIPrefab = Resources.Load<GameObject>("QuizUI");
                if (quizUIPrefab != null)
                {
                    Debug.Log("QuizUI prefab found, being instantiated.");
                    quizUI = Instantiate(quizUIPrefab).GetComponent<QuizUI>();
                    if (quizUI != null)
                    {
                        Debug.Log("QuizUI has been successfully instantiated and assigned to QuizManager.");
                    }
                    else
                    {
                        Debug.LogError("QuizUI is instantiated but QuizUI is not found with GetComponent.");
                    }
                }
                else
                {
                    Debug.LogError("QuizUI prefab not found.");
                }
            }
            else
            {
                Debug.Log("Existing QuizUI found in scene.");
            }
        }
    }

    public void LoadQuestion(int questionIndex)
    {
        if (questionManager == null)
        {
            Debug.LogError("QuestionManager not assigned!");
            return;
        }

        SetupQuizUI();

        if (quizUI == null)
        {
            Debug.LogError("QuizUI is null. Unable to show question.");
            return;
        }

        if (questionIndex < 0 || questionIndex >= questionManager.questions.Count)
        {
            Debug.LogError("Invalid questionIndex value.");
            return;
        }

        currentQuestion = questionManager.questions[questionIndex];
        quizUI.ShowQuestion(currentQuestion);
        Debug.Log("Question loaded: " + currentQuestion.questionText);
    }

    public void CheckAnswer(int index)
    {
        if (index == currentQuestion.correctAnswerIndex)
        {
            Debug.Log("Correct answer!");
            StartCoroutine(CloseQuizPanelWithDelay(0.5f));
            currentDoor?.OpenDoor();
        }
        else
        {
            Debug.Log("Incorrect answer!");
            GameManager.Instance.TakeDamage();
            PlayDamageAnimation();

            if(GameManager.Instance.playerLives > 0)
            {
                StartCoroutine(CloseQuizPanelWithDelay(0.5f));
            }
            else
            {
                StartCoroutine(CloseQuizPanelWithDelay(0.5f));
            }
        }
    }

    private IEnumerator CloseQuizPanelWithDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        quizUI.CloseQuizPanel();
    }

    public void CloseQuiz()
    {
        if (quizUI != null) 
        {
            quizUI.CloseQuizPanel();
        }
        else
        {
            Debug.LogWarning("QuizUI has already been destroyed.");
        }
    }

    private void PlayDamageAnimation()
    {
        Animator playerAnimator = FindObjectOfType<CharacterController>()?.GetComponent<Animator>();
        if (playerAnimator != null)
        {
            playerAnimator.SetTrigger("TakeDamage");
        }
        else
        {
            Debug.LogWarning("Player animator not found.");
        }
    }

    public void SetCurrentDoor(Door door)
    {
        currentDoor = door;
    }

    public void GameOver()
    {
        GameManager.Instance.EndGame();
        SceneManager.LoadScene("GameOver");
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "GameOver" && scene.name != "MainMenu")
        {
            questionManager = FindObjectOfType<QuestionManager>();
            quizUI = FindObjectOfType<QuizUI>();

            if (questionManager == null)
            {
                Debug.LogError("QuestionManager not found in the scene.");
            }

            if (quizUI == null)
            {
                Debug.LogError("QuizUI not found in the scene.");
            }
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}
