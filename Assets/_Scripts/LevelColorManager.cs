using UnityEngine;

public class LevelColorManager : MonoBehaviour
{
    [Header("Configuration")]
    public Transform player;      // Ton joueur
    public float levelEndX = 100f; // La position X de la fin du niveau

    [Header("Couleurs")]
    public Gradient colorGradient; // Le dégradé magique (Bleu -> Rouge -> Vert...)

    [Header("Cibles")]
    public SpriteRenderer backgroundRenderer; // L'image du fond
    public Material blockMaterial; // Le matériau "Mat_Blocks" du sol

    void Update()
    {
        if (player == null) return;

        // 1. Calculer la progression (0 = Début, 1 = Fin)
        // Mathf.InverseLerp transforme une position X en un chiffre entre 0 et 1
        float progress = Mathf.InverseLerp(0, levelEndX, player.position.x);

        // 2. Piocher la couleur dans le dégradé
        Color currentColor = colorGradient.Evaluate(progress);

        // 3. Appliquer la couleur au FOND
        if (backgroundRenderer != null)
        {
            backgroundRenderer.color = currentColor;
        }

        // 4. Appliquer la couleur aux BLOCS (Via le matériau partagé)
        if (blockMaterial != null)
        {
            // On peut mettre la même couleur, ou une variante un peu plus sombre pour le contraste
            blockMaterial.color = currentColor;
        }
    }

    // Remet la couleur blanche quand on quitte le jeu pour pas sauver la teinte rouge
    void OnDestroy()
    {
        if (blockMaterial != null) blockMaterial.color = Color.white;
    }
}