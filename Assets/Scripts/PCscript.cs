using System.Text.RegularExpressions;
using UnityEngine;

public class PC : MonoBehaviour
{

    public GameManager GM;
    public GameObject UI;
    public Player PY;
    public GhostCapture Capture;

    public bool NaArea = false;

    void Start()
    {
        GM = Object.FindAnyObjectByType<GameManager>();
        PY = FindAnyObjectByType<Player>();
    }

    void Update()
    {
        if (NaArea == true)
        {
            PcInteracao();
        }
    }


    void PcInteracao()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            UI.SetActive(true);


            if (Input.GetKeyDown(KeyCode.Escape))
            {
                UI.SetActive(false);
            }
        }
    }

    public void Button1()
    {
        PY.Speed += 2;
    }

    public void Button2()
    {
        GM.BackpackSize += 1;
    }

    public void Button3()
    {
        Capture.Timer -= 0.5f;
    }

    void OnTriggerEnter2D(Collider2D Collision)
    {
        if (Collision.CompareTag("Player"))
        {
            NaArea = true;
        }
    }

    void OnTriggerExit2D(Collider2D Collision)
    {
        if (Collision.CompareTag("Player"))
        {
            NaArea = false;
        }   
    }
}
