using UnityEngine;
using UnityEngine.SceneManagement;

public class CharacterController : MonoBehaviour
{
    public bool canMove = true;

    private Rigidbody2D rb;
    private Vector2 movement;
    public Animator animator;

    [SerializeField]private float moveSpeed;

    private static CharacterController Instance;

    [Header("Footstep Settings")]

    public AudioClip grassFootstep;
    public AudioClip woodFootstep;
    public AudioClip stoneFootstep;
    public AudioSource audioSource;

    public float stepInterval = 0.5f;
    private float stepTimer;

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        UpdateCameraReferance();

        if(audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    private void Update()
    {
        if (canMove)
        {
            handleInput();
            handleAnimation();
            handleFootstepSounds();
        }
    }

    private void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * moveSpeed * Time.deltaTime);

        if (movement.y != 0 || movement.x != 0)
        {
            animator.SetBool("isWalking", true);
        }
        else
        {
            animator.SetBool("isWalking", false);
        }
    }

    private void handleInput()
    {
        Vector2 targetInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        movement = targetInput.normalized;
    }

    private void handleAnimation()
    {
        animator.SetFloat("Horizontal", movement.x);
        animator.SetFloat("Vertical", movement.y);
    }

    private void handleFootstepSounds()
    {
        if(movement.magnitude > 0.1f)
        {
            stepTimer -= Time.deltaTime;

            if(stepTimer <= 0f)
            {
                PlayFootstepSound();
                stepTimer = stepInterval;
            }
        }
    }

    private void PlayFootstepSound()
    {
        AudioClip selectedClip = null;
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, 1f);

        if(hit.collider != null)
        {
            switch (hit.collider.tag)
            {
                case "Grass":
                    selectedClip = grassFootstep;
                    break;
                case "Wood":
                    selectedClip = woodFootstep;
                    break;
                case "Stone":
                    selectedClip = stoneFootstep;
                    break;
            }

            if(selectedClip != null)
            {
                audioSource.clip = selectedClip;
                audioSource.Play();
            }
        }
    }

    public void TakeDamage()
    {
        if(animator != null)
        {
            animator.SetTrigger("TakeDamage");
        }
    }

    private void UpdateCameraReferance()
    {
        CameraController cameraController = Camera.main.GetComponent<CameraController>();
        if(cameraController != null)
        {
            cameraController.SetTarget(transform);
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

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        UpdateCameraReferance();
    }
}
