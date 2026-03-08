using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public Vector3 respawnPosition = new Vector3(-9, -2, 0);

    public TMP_Text timerText;
    public TMP_Text collectedItemText;
    public Canvas canvas;

    private float startTime;
    private bool isGameOver = false;

    public int playerLives = 3;
    public int partsCollected = 0;

    public Image[] heartImages;
    public Sprite fullHeart;
    public Sprite emptyHeart;

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            DontDestroyOnLoad(canvas.gameObject);
        }
        else
        {
            Destroy(gameObject);
            Destroy(canvas.gameObject);
        }
    }

    private void Start()
    {        
        UpdateCollectedItemText();
        UpdateLivesUI();
        UpdateTimerUI();
    }

    private void Update()
    {
        if (isGameOver) return;

        UpdateTimerUI();
    }

    public void SetRespawnPosition(Vector3 newPosition)
    {
        respawnPosition = newPosition;
    }

    public void UpdateTimerUI()
    {
        float t = Time.time - startTime;
        string minutes = ((int)t / 60).ToString();
        string seconds = (t % 60).ToString("f2");

        if (timerText != null)
        {
            timerText.text = minutes + ":" + seconds;
        }
    }

    public void TakeDamage()
    {
        playerLives--;
        UpdateLivesUI();
        if(playerLives <= 0)
        {
            EndGame();
        }
    }

    public void UpdateLivesUI()
    {
        for(int i = 0; i < heartImages.Length; i++)
        {
            if (i < playerLives)
            {
                heartImages[i].sprite = fullHeart;
            }
            else
            {
                heartImages[i].sprite = emptyHeart;
            }
        }
    }

    public void CollectedItem()
    {
        partsCollected++;
        UpdateCollectedItemText();
    }

    public void UpdateCollectedItemText()
    {
        if(collectedItemText != null)
        {
            collectedItemText.text = partsCollected.ToString() + "/4";
            Debug.Log("Collected items updated: " + partsCollected);
        }
        else
        {
            Debug.LogWarning("CollectedItemText is not assigned in the inspector.");
        }
    }

    public void EndGame()
    {
        isGameOver = true;
        SceneManager.LoadScene("GameOver");
    }

    public float GetElapsedTime()
    {
        return Time.time - startTime;
    }

    public void ResetGame()
    {
        playerLives = 3;
        partsCollected = 0;
        startTime = Time.time;
        isGameOver = false;
        UpdateLivesUI();
        UpdateCollectedItemText();
        UpdateTimerUI();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Level-1")
        {
            startTime = Time.time;
        }

        UpdateLivesUI();
        UpdateCollectedItemText();
        UpdateTimerUI();

        SetPlayerPosition();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    public void SetPlayerPosition()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            player.transform.position = respawnPosition;
            Debug.Log("Player position set to: " + respawnPosition);
        }
        else
        {
            Debug.LogError("Player object not found in the scene.");
        }
    }
}
