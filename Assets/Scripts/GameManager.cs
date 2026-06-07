using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
 
    public TMP_Text UI;

    public int Gold;
    public int GhostsCaptured; 
    public int GhostsProcessed;
    public int BackpackSize = 3;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Instance = this;
    }

    // Update is called once per frame
    void Update()
    {
        UI.text = "GHOSTS:" + GhostsCaptured;

        if (Input.GetKeyDown(KeyCode.G))
            print("Ghosts:" + GhostsCaptured);
    }
}
