using UnityEngine;

public class VisionGhost : MonoBehaviour
{

    GreenGhost Pai;

    void Start()
    {
        Pai = GetComponentInParent<GreenGhost>();
    }

    void OnTriggerEnter2D(Collider2D Collision)
    {
        if (Collision.CompareTag("Player"))
        {
            Pai.Run();
        }
    }

}
