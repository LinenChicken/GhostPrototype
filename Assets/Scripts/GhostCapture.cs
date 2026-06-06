using UnityEngine;
using UnityEngine.Rendering;   

public class GhostCapture : MonoBehaviour
{

    CircleCollider2D Col;

    public float Timer = 1;
    public GameManager GM;

    Vector2 MousePos;

    void Start()
    {
        Col = GetComponent<CircleCollider2D>();
        GM = FindAnyObjectByType<GameManager>();
    }

    void Update()
    {
        MousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        MouseOn();
    }

    void MouseOn()
    {
        if (Col.OverlapPoint(MousePos) && Input.GetMouseButton(0))
        {
            Timer -= Time.deltaTime;
            if (Timer <= 0)
            {
                GM.GhostsCaptured ++;
                Destroy(gameObject);
            }
        }

        else
        {
            Timer = 1;
        }
    }

}
