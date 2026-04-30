using UnityEngine;

public class CameraSpectator2D : MonoBehaviour
{
    [Header("Vitesse de déplacement")]
    public float speed = 20f;
    public float fastSpeed = 60f; // Vitesse avec Shift maintenu

    [Header("Position Z Fixe")]
    public float fixedZ = -10f; // Mettre -10 (standard 2D) ou 30 selon ton besoin.

    void LateUpdate()
    {
        // 1. Déterminer la vitesse (Normale ou Rapide)
        float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? fastSpeed : speed;
        
        // 2. Calculer le mouvement (X et Y uniquement)
        Vector3 move = Vector3.zero;

        // Axe Horizontal (Q/D ou Flèches) -> Bouge en X
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) move.x += 1;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))  move.x -= 1;

        // Axe Vertical (Z/S ou Flèches) -> Bouge en Y
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))    move.y += 1;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))  move.y -= 1;

        // 3. Appliquer le mouvement
        transform.position += move * currentSpeed * Time.deltaTime;

        // 4. VERROUILLER LE Z (Force la position Z à chaque image)
        Vector3 finalPos = transform.position;
        finalPos.z = fixedZ;
        transform.position = finalPos;
    }
}