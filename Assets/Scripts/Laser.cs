using UnityEngine;

public class Laser : MonoBehaviour
{
    private Collider2D laserCollider;
    private SpriteRenderer laserRenderer;

    private void Start()
    {
        laserCollider = GetComponent<Collider2D>();
        laserRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (!laserRenderer.enabled && laserCollider.enabled)
        {
            laserCollider.enabled = false;
            Debug.Log("Collider was deactivated at the end of the animation.");
        }
    }

    public void DisableCollider()
    {
        laserCollider.enabled = false;
        Debug.Log("Collider's deactivated.");
    }

    public void EnableCollider()
    {
        laserCollider.enabled = true;
        Debug.Log("Collider has been reactivated.");
    }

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
