using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 12f;
    public Transform groundCheck;
    public LayerMask groundLayer;
    public SpriteRenderer spriteRenderer;
    public Sprite spriteDerecha;
    public Sprite spriteIzquierda;

    public Animator animator;

    // 🔊 Sonidos
    public AudioSource audioSource;   // referencia al AudioSource
    public AudioClip jumpSound;       // sonido de salto
    public AudioClip attackSound;     // sonido de ataque

    private Rigidbody2D rb;
    private bool isGrounded;
    private bool mirandoDerecha = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // Verificar si está en el suelo
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.3f, groundLayer);
        animator.SetBool("isJump", !isGrounded);

        // Movimiento horizontal
        float moveInput = Input.GetAxisRaw("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
        animator.SetBool("isWalk", moveInput != 0);

        // Cambiar dirección visual
        if (moveInput < 0)
        {
            spriteRenderer.flipX = true;
            mirandoDerecha = false;
        }
        else if (moveInput > 0)
        {
            spriteRenderer.flipX = false;
            mirandoDerecha = true;
        }

        // Salto
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

            // 🔊 Reproducir sonido de salto
            if (audioSource != null && jumpSound != null)
                audioSource.PlayOneShot(jumpSound);
        }

        // Ataque con espada (tecla B)
        if (Input.GetKeyDown(KeyCode.B))
        {
            animator.SetTrigger("isAttack");

            // 🔊 Reproducir sonido de ataque
            if (audioSource != null && attackSound != null)
                audioSource.PlayOneShot(attackSound);
        }
    }
}