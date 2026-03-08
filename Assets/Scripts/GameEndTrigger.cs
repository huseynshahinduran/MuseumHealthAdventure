using UnityEngine;
using UnityEngine.SceneManagement;

public class GameEndTrigger : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if(GameManager.Instance.partsCollected == 4)
            {
                SceneManager.LoadScene("GameOver");
            }
            else
            {
                Debug.Log("Not all objects are collected, the zone is not active.");
            }
        }
    }
}
