using UnityEngine;

public class PLayerController : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    private Animator animator;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private PlayerFarmController playerFarmController;

    public GameObject backpack;

    public float x;
    public float y;
    private bool Running;
    public bool coolDown = false;

    private Audio audioManager;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        audioManager = FindAnyObjectByType<Audio>();
    }

    void Start()
    {
        
    }

    void Update()
    {
        MovePlayer();
        InventoryPlayer();
    }

    void InventoryPlayer()
    {
        if (coolDown == false && Input.GetKeyDown(KeyCode.B))
        {
            backpack.SetActive(!backpack.activeSelf);
        }
    }
    void MovePlayer()
    {
        if (coolDown == false)
        {
            x = Input.GetAxisRaw("Horizontal");
            y = Input.GetAxisRaw("Vertical");
            //audioManager.PlayWalkSound();
        }
        else
        {
            x = 0;
            y = 0;
        }
        Vector2 playerInput = new Vector2(x, y);
        rb.linearVelocity = playerInput.normalized * speed;
        if (playerInput.x < 0 )
        {
            spriteRenderer.flipX = true;
        }
        else if (playerInput.x > 0 )
        {
            spriteRenderer.flipX = false;
        }
        if (playerInput != Vector2.zero)
        {
            Running = true;
        }
        else
        {
            Running = false;
        }

        if (Running)
        {
            animator.SetFloat("X", x);
            animator.SetFloat("Y", y);
        }

        animator.SetBool("Running", Running);
    }
}
