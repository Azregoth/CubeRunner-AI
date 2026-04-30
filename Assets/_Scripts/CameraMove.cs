using UnityEngine;

public class CameraMove : MonoBehaviour
{
    [Header("Cible")]
    // NOUVEAU : On demande le script PlayerAgent au lieu du Transform classique
    // pour pouvoir lire sa variable "isGrounded"
    public PlayerAgent player; 

    [Header("Réglages Position")]
    public float offsetX = 6f; 
    public float offsetY = 2f; 
    public float minY = 0f;    

    [Header("Fluidité")]
    public float smoothSpeed = 10f; 

    // La hauteur cible que la caméra va essayer d'atteindre
    private float targetY;

    void Start()
    {
        if (player != null)
        {
            // Initialisation au démarrage
            targetY = player.transform.position.y + offsetY;
        }
    }

    void LateUpdate() 
    {
        if (player != null)
        {
            // 1. POSITION X : On avance toujours
            float targetX = player.transform.position.x + offsetX;

            // 2. LA MAGIE GEOMETRY DASH (Axe Y)
            // Si le joueur est SUR LE SOL, la caméra mémorise cette hauteur comme sa nouvelle cible.
            // S'il saute (isGrounded = false), la caméra ignore le saut et garde l'ancienne cible !
            if (player.isGrounded)
            {
                targetY = player.transform.position.y + offsetY;
            }
            // Sécurité "Chute Libre" : Si le joueur tombe dans un trou mortel (plus bas que la caméra), 
            // on force la caméra à regarder vers le bas pour le voir mourir.
            else if (player.transform.position.y < transform.position.y - 4f)
            {
                targetY = player.transform.position.y + offsetY;
            }

            // On s'assure de ne jamais descendre sous le sol de base
            if (targetY < minY) targetY = minY;

            // 3. LISSAGE : La caméra rattrape doucement la cible
            float smoothY = Mathf.Lerp(transform.position.y, targetY, smoothSpeed * Time.deltaTime);

            // 4. APPLICATION
            transform.position = new Vector3(targetX, smoothY, transform.position.z);
        }
    }
}