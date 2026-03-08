using System.Collections;
using UnityEngine;

public class HiddenItemInteraction : MonoBehaviour
{
    [Header("Interaction Settings")]
    public KeyCode interactionKey = KeyCode.E;
    public float interactionDistance = 1.5f;

    [Header("Animation Settings")]
    public GameObject animationObject;
    public float animationDuration = .5f;

    private Transform player;
    private bool itemCollected = false;
    public bool isPlayerNearby = false;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void Update()
    {
        if (itemCollected) return;

        float distance = Vector2.Distance(transform.position, player.position);
        if (distance <= interactionDistance && Input.GetKeyDown(interactionKey))
        {
            StartCoroutine(PlayAnimationAndCollect());
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerNearby = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerNearby = false;
        }
    }

    private IEnumerator PlayAnimationAndCollect()
    {
        if (itemCollected) yield break;
        itemCollected = true;

        if (animationObject != null)
        {
            animationObject.SetActive(true);
            yield return new WaitForSeconds(animationDuration);
            animationObject.SetActive(false);
        }

        CollectItem();
    }

    private void CollectItem()
    {
        itemCollected = true;
        Debug.Log("CollectItem called for item: " + gameObject.name);
        GameManager.Instance.CollectedItem();
        gameObject.SetActive(false);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionDistance);
    }
}
