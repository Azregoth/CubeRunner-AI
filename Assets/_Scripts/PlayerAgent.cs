using UnityEngine;
using UnityEngine.SceneManagement; // Ajouté pour recharger le niveau proprement
using Unity.MLAgents;
using Unity.MLAgents.Sensors;
using Unity.MLAgents.Actuators;

public class PlayerAgent : Agent
{
    [Header("Mode de Jeu")]
    [Tooltip("DÉCOCHE cette case pour jouer au vrai jeu (recharge la scène à la mort).")]
    public bool isTraining = false; 

    [Header("Mouvement & Physique")]
    public float exactSpeed = 10.4f;
    public float gravityScale = 8.5f; 
    
    [Tooltip("Hauteur maximum du saut en blocs (unités Unity)")]
    public float targetJumpHeight = 2.2f; 
    private float calculatedJumpForce;

    [Header("Détection Sol (Ultra Précise)")]
    public Transform groundCheck;
    public Vector2 groundCheckSize = new Vector2(0.7f, 0.1f); 

    [Header("Visuel")]
    public Transform visualChild;
    public float rotationSpeed = 400f; 

    [Header("Debug")]
    public bool isGrounded;
    
    // Le Jump Buffer pour enchaîner les sauts
    private float jumpBufferTimer = 0f;
    private float jumpBufferMax = 0.1f; 

    private float timeStuck = 0f; 
    private float lastXPosition;
    private float realLastX; 
    private Rigidbody2D rb;
    private Vector3 startPosition;

    public override void Initialize()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = gravityScale;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation; 
        startPosition = transform.position;

        // CALCUL DE LA FORCE (Hauteur garantie)
        float gravity = Mathf.Abs(Physics2D.gravity.y * rb.gravityScale);
        calculatedJumpForce = Mathf.Sqrt(2f * gravity * targetJumpHeight);

        Application.targetFrameRate = 60;
    }

    public override void OnEpisodeBegin()
    {
        if (isTraining)
        {
            // ARME ANTI-OVERFITTING : Uniquement pendant l'entraînement
            float randomOffset = Random.Range(-1.0f, 1.0f);
            transform.position = startPosition + new Vector3(randomOffset, 0, 0);
        }
        else
        {
            // En jeu réel, on spawn exactement au point de départ
            transform.position = startPosition;
        }
        
        rb.velocity = Vector2.zero;
        timeStuck = 0f;
        jumpBufferTimer = 0f;
        lastXPosition = transform.position.x;
        realLastX = transform.position.x;

        if (visualChild != null) visualChild.rotation = Quaternion.identity;
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        sensor.AddObservation(rb.velocity.y);
        sensor.AddObservation(isGrounded);
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        Vector2 velocity = rb.velocity;
        velocity.x = exactSpeed; 
        rb.velocity = velocity;

        if (actions.DiscreteActions[0] == 1)
        {
            jumpBufferTimer = jumpBufferMax;
        }

        float currentX = transform.position.x;
        float distanceTravelled = currentX - lastXPosition;

        if (distanceTravelled > 0 && isTraining)
        {
            AddReward(distanceTravelled * (50f / 535f));
        }
        
        lastXPosition = currentX;
    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        var discreteActions = actionsOut.DiscreteActions;
        discreteActions[0] = Input.GetKey(KeyCode.Space) ? 1 : 0;
    }

    void Update()
    {
        if (visualChild != null)
        {
            if (isGrounded)
            {
                Vector3 rot = visualChild.rotation.eulerAngles;
                float targetZ = Mathf.Round(rot.z / 90f) * 90f;
                visualChild.rotation = Quaternion.RotateTowards(visualChild.rotation, Quaternion.Euler(0, 0, targetZ), 800f * Time.deltaTime);
            }
            else
            {
                visualChild.Rotate(Vector3.back * rotationSpeed * Time.deltaTime);
            }
        }
    }

    void FixedUpdate()
    {
        isGrounded = false;
        
        Collider2D[] colliders = Physics2D.OverlapBoxAll(groundCheck.position, groundCheckSize, 0f);
        foreach (var col in colliders)
        {
            if (col.gameObject.CompareTag("Ground") && col.gameObject != gameObject)
            {
                isGrounded = true;
                break;
            }
        }

        if (jumpBufferTimer > 0f)
        {
            jumpBufferTimer -= Time.fixedDeltaTime;
            if (isGrounded)
            {
                Jump();
                jumpBufferTimer = 0f; 
            }
        }

        // --- LE VRAI SYSTEME ANTI-BLOCAGE ---
        if (Mathf.Abs(transform.position.x - realLastX) < 0.05f) 
        {
            timeStuck += Time.fixedDeltaTime;
            if (timeStuck > 0.5f)
            {
                Debug.Log("<color=orange>Cube coincé ! Destruction forcée.</color>");
                PunishAndReset();
            }
        }
        else 
        {
            timeStuck = 0f;
        }
        
        realLastX = transform.position.x;
    }

    void Jump()
    {
        rb.velocity = new Vector2(rb.velocity.x, 0);
        rb.AddForce(Vector2.up * calculatedJumpForce, ForceMode2D.Impulse);
        isGrounded = false; 
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Death")) 
        {
            PunishAndReset();
        }

        if (col.gameObject.CompareTag("Ground"))
        {
            foreach (ContactPoint2D contact in col.contacts)
            {
                if (contact.normal.y > 0.7f) { } 
                else if (contact.normal.y < -0.7f) 
                {
                    PunishAndReset(); 
                }
                else 
                {
                    float playerBottom = GetComponent<Collider2D>().bounds.min.y;
                    if (contact.point.y > playerBottom + 0.1f) 
                    {
                        PunishAndReset();
                    }
                }
            }
        }
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Death")) PunishAndReset();
        
        if (col.CompareTag("Finish"))
        {
            Debug.Log("<color=green>L'AGENT A FINI LE NIVEAU !</color>");
            if (isTraining)
            {
                SetReward(100.0f);
                EndEpisode(); 
            }
            else
            {
                // En jeu réel, on laisse ton script LevelFinish gérer la cinématique
                // et on coupe l'IA pour qu'elle arrête de bouger toute seule.
                this.enabled = false; 
            }
        }
    }

    void PunishAndReset()
    {
        if (isTraining)
        {
            SetReward(-10.0f); 
            EndEpisode(); // Téléportation instantanée pour l'IA
        }
        else
        {
            // En jeu réel : On recharge la scène proprement !
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    void OnDrawGizmos()
    {
        if (groundCheck != null)
        {
            Gizmos.color = isGrounded ? Color.green : Color.red;
            Gizmos.DrawWireCube(groundCheck.position, groundCheckSize);
        }
    }
}