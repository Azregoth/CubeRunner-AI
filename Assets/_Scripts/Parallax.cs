using UnityEngine;

public class Parallax : MonoBehaviour
{
    [Range(0f, 1f)]
    public float parallaxFactor = 0.5f; // 0 = Fixe, 1 = Suit la caméra

    private Transform cam;
    private float length, startpos;

    void Start()
    {
        cam = Camera.main.transform;
        startpos = transform.position.x;
        // Calcule la largeur de l'image
        length = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    void LateUpdate() // LateUpdate est OBLIGATOIRE pour suivre la Caméra qui bouge en Update
    {
        // Combien on a bougé par rapport au monde
        float dist = (cam.position.x * parallaxFactor);

        // Combien on a bougé par rapport à la caméra (pour le reset)
        float temp = (cam.position.x * (1 - parallaxFactor));

        // Déplacement
        transform.position = new Vector3(startpos + dist, transform.position.y, transform.position.z);

        // Effet infini (Reset de position)
        if (temp > startpos + length) startpos += length;
        else if (temp < startpos - length) startpos -= length;
    }
}