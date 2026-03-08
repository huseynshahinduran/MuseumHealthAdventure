using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void PlayGame()
    {
        
        SceneManager.LoadScene("Level-1", LoadSceneMode.Single);
    }

    private IEnumerator SetPlayerPositionAfterLoad()
    {
        yield return null;

        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            player.transform.position = GameManager.Instance.respawnPosition;
        }
        else
        {
            Debug.LogError("Player object not found in the scene.");
        }
    }

    public void OpenOptions()
    {
        SceneManager.LoadScene("Options");
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Game has been quit.");
    }
}
