using Unity.VisualScripting;
using UnityEngine;

public class VisionGhost : MonoBehaviour
{

    GreenGhost Pai;

    float Timer = 2.5f;
    bool PlayerSaiu;

    void Start()
    {
        Pai = GetComponentInParent<GreenGhost>();
    }
    void Update()
    {
        if (PlayerSaiu == true)
        {
            Timer -= Time.deltaTime;
            if (Timer <= 0)
            {
                Pai.NoRun();
                PlayerSaiu = false;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D Collision)
    {
        PlayerSaiu = false;
        if (Collision.CompareTag("Player"))
        {
            Timer = 2.5f;
            Pai.Run();
        }
    }

    void OnTriggerExit2D(Collider2D Collision)
    {

        if (Collision.CompareTag("Player"))
        {
            PlayerSaiu = true;
        }
    }

}
