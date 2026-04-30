using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class EndLevel_Aspiration : MonoBehaviour
{
    [Header("UI")]
    public GameObject winScreen;

    [Header("Effets Visuels")]
    public GameObject finishParticles;

    [Header("Réglages")]
    public float timeBeforeUI = 2.0f;

    private bool isFinished = false;

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player") && !isFinished)
        {
            StartCoroutine(FinishSequence(col.gameObject));
        }
    }

    IEnumerator FinishSequence(GameObject player)
    {
        isFinished = true;

        // --- NOUVEAU : 1. COUPER LE CERVEAU DE L'IA ---
        PlayerAgent aiScript = player.GetComponent<PlayerAgent>();
        if (aiScript != null)
        {
            aiScript.enabled = false; // L'IA arrête de forcer sa vitesse et sa gravité
        }

        // 1bis. DÉSACTIVER LES CONTRÔLES HUMAINS (Si tu joues toi-même)
        PlayerMovement moveScript = player.GetComponent<PlayerMovement>();
        if (moveScript != null)
        {
            moveScript.enabled = false;
            if (moveScript.cameraScript != null)
            {
                moveScript.cameraScript.enabled = false;
            }
        }

        // 2. RENDRE INVINCIBLE
        player.GetComponent<Collider2D>().enabled = false;

        // 3. PILOTE AUTOMATIQUE (L'aspiration)
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        rb.gravityScale = 0; 
        rb.velocity = new Vector2(15f, 0); // Il accélère dans le portail

        // 4. ANIMATION DE DISPARITION
        Transform visuals = player.transform.GetChild(0); 
        SpriteRenderer sprite = visuals.GetComponent<SpriteRenderer>();

        float timer = 0;
        while (timer < 1.0f)
        {
            timer += Time.deltaTime;
            visuals.localScale = Vector3.Lerp(Vector3.one, Vector3.zero, timer);
            if (sprite != null)
            {
                Color c = sprite.color;
                c.a = Mathf.Lerp(1, 0, timer);
                sprite.color = c;
            }
            yield return null; 
        }

        // 5. ATTENDRE UN PEU
        yield return new WaitForSeconds(timeBeforeUI - 1.0f);

        // 6. AFFICHER L'ECRAN DE FIN
        if (winScreen != null) winScreen.SetActive(true);

        rb.velocity = Vector2.zero;
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}