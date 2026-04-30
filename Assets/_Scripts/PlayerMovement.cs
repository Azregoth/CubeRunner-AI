using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
    [Header("Mouvement")]
    public float exactSpeed = 10.4f;
    public float jumpForce = 18f;
    public float gravityScale = 6f;

    [Header("Caméra")]
    public CameraMove cameraScript; // <--- Glisse ta Main Camera ici !

    [Header("Détection Sol")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.4f;
    public LayerMask groundLayer;
    public float jumpBufferTime = 0.1f;

    [Header("Visuel")]
    public Transform visualChild;
    public float rotationSpeed = 400f;

    [Header("Effets de Mort")]
    public GameObject deathParticles;
    public float deathDelay = 1.0f;

    private Rigidbody2D rb;
    private bool isGrounded;
    private float jumpBufferCounter;
    private bool isDead = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = gravityScale;
        rb.freezeRotation = true;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation | RigidbodyConstraints2D.FreezePositionX;
    }

    void Update()
    {
        if (isDead) return; // Si mort, on ne bouge plus

        transform.Translate(Vector3.right * exactSpeed * Time.deltaTime, Space.World);

        if (Input.GetButtonDown("Jump")) jumpBufferCounter = jumpBufferTime;
        else jumpBufferCounter -= Time.deltaTime;

        if (jumpBufferCounter > 0f && isGrounded) Jump();

        if (isGrounded)
        {
            if (visualChild != null)
            {
                Vector3 rot = visualChild.rotation.eulerAngles;
                float targetZ = Mathf.Round(rot.z / 90f) * 90f;
                visualChild.rotation = Quaternion.RotateTowards(visualChild.rotation, Quaternion.Euler(0, 0, targetZ), 800f * Time.deltaTime);
            }
        }
        else
        {
            if (visualChild != null) visualChild.Rotate(Vector3.back * rotationSpeed * Time.deltaTime);
        }
    }

    void FixedUpdate()
    {
        if (isDead) return;
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    void Jump()
    {
        rb.velocity = Vector2.zero;
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        jumpBufferCounter = 0f;
        isGrounded = false;
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (isDead) return;

        // Si on tape un bloc "Ground"
        if (col.gameObject.CompareTag("Ground"))
        {
            foreach (ContactPoint2D contact in col.contacts)
            {
                // > 0.7f = Dessus (Sol) -> Tout va bien
                if (contact.normal.y > 0.7f)
                {
                    // On ne fait rien, on glisse
                }
                // < 0.7f = Côté (Mur) ou Dessous (Plafond) -> DANGER
                else
                {
                    // --- PROTECTION D'ORTEILS (Anti-Bug) ---
                    // On vérifie à quelle hauteur le choc a eu lieu.
                    // On récupère le bas du collider du joueur (ses pieds)
                    float playerBottom = col.otherCollider.bounds.min.y;

                    // Si le point d'impact est plus haut que "les pieds + 0.2 unité", c'est un vrai mur -> MORT
                    // Si c'est en dessous, c'est juste le rebord du sol -> ON IGNORE
                    if (contact.point.y > playerBottom + 0.2f)
                    {
                        Die();
                    }
                }
            }
        }

        // Si on tape un vrai obstacle mortel (Pique)
        if (col.gameObject.CompareTag("Death")) Die();
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (isDead) return;
        if (col.CompareTag("Death")) Die();
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        // 1. ARRÊTER LA CAMÉRA (C'est ici que ça se passe)
        if (cameraScript != null)
        {
            cameraScript.enabled = false; // On coupe le moteur de la caméra
        }

        // 2. Explosion et disparition
        if (deathParticles != null) Instantiate(deathParticles, transform.position, Quaternion.identity);
        if (visualChild != null) visualChild.gameObject.SetActive(false);

        rb.velocity = Vector2.zero;
        rb.isKinematic = true;

        Invoke("ReloadLevel", deathDelay);
    }

    void ReloadLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void OnDrawGizmos()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}