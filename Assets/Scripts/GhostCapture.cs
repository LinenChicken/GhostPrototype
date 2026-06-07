using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;   

public class GhostCapture : MonoBehaviour
{

    CircleCollider2D Col;
    Vector2 MousePos;
    public GameManager GM;
    public GameObject Backpack;
    

    public float Timer = 2;
    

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
        if (Col.OverlapPoint(MousePos) && Input.GetMouseButton(0) && GM.GhostsCaptured < GM.BackpackSize)
        {
            Timer -= Time.deltaTime;
            if (Timer <= 0)
            {
                GM.GhostsCaptured ++;
                Destroy(gameObject);
            }
        }

        if (Col.OverlapPoint(MousePos) && Input.GetMouseButton(0) && GM.GhostsCaptured >= GM.BackpackSize)
        {
            Backpack.SetActive(true);
            Invoke("HideBackpack", 2f);
        }

        else
        {
            Timer = 2;
        }
    }

    void HideBackpack()
    {
        Backpack.SetActive(false);
    }

}
