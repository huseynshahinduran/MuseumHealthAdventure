using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System;
using System.Collections;

public class GameOverUI : MonoBehaviour
{
    public TMP_Text partsCollectedText;
    public TMP_Text elapsedTimeText;
    public TMP_Text livesRemainingText;

    private void Start()
    {
        partsCollectedText.text = GameManager.Instance.partsCollected.ToString() + "/4";
        elapsedTimeText.text = FormatTime(GameManager.Instance.GetElapsedTime());
        livesRemainingText.text = GameManager.Instance.playerLives.ToString() + "/3";
    }

    public void RestartGame()
    {
        GameManager.Instance.ResetGame();
        SceneManager.LoadScene("Level-1", LoadSceneMode.Single);
    }

    private IEnumerator SetPlayerPositionAfterLoad()
    {
        yield return null;

        GameObject player = GameObject.FindWithTag("Player");
        if(player != null)
        {
            player.transform.position = GameManager.Instance.respawnPosition;
        }
        else
        {
            Debug.LogError("Player object not found in the scene.");
        }
    }

    public void GoToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    private string FormatTime(float time)
    {
        int minutes = (int)time / 60;
        int seconds = (int)time % 60;
        int fraction = (int)(time * 100) % 100;

        return string.Format("{0:00}:{1:00}:{2:00}", minutes, seconds, fraction);
    }
}
