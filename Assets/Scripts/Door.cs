using UnityEngine;

public class Door : MonoBehaviour
{
    private QuizManager quizManager;
    public int questionIndex;
    private bool isPlayerNearby = false;
    private Collider2D doorCollider;

    void Start()
    {
        quizManager = FindObjectOfType<QuizManager>();
        doorCollider = GetComponent<Collider2D>();
        if (quizManager == null)
        {
            Debug.LogError("QuizManager not found!");
        }
        if (doorCollider == null)
        {
            Debug.LogError("Collider2D not found!");
        }
    }

    void Update()
    {
        if (isPlayerNearby && Input.GetKeyDown(KeyCode.F))
        {
            if (quizManager != null)
            {
                quizManager.LoadQuestion(questionIndex);
            }
            else
            {
                Debug.LogWarning("quizManager has already been destroyed.");
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            isPlayerNearby = true;
            quizManager.SetCurrentDoor(this);
            Debug.Log("Player approached the door");
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            isPlayerNearby = false;
            if (quizManager != null && quizManager.quizUI != null)
            {
                quizManager.CloseQuiz();
            }
            else
            {
                Debug.LogWarning("QuizManager or QuizUI has been destroyed.");
            }
            Debug.Log("Player walked away from the door.");
        }
    }

    public void OpenDoor()
    {
        doorCollider.enabled = false;
        Debug.Log("Door opened");
    }
}
