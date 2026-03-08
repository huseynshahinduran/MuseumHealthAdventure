using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("The laser touched the player!");
            GameManager.Instance.playerLives--;

            CharacterController player = collision.GetComponent<CharacterController>();
            if (player != null)
            {
                player.TakeDamage();
            }

            if (GameManager.Instance.playerLives <= 0)
            {
                FindFirstObjectByType<QuizManager>().GameOver();
            }
        }
    }
}
