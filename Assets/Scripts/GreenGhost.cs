using System.Threading;
using UnityEngine;

public class GreenGhost : MonoBehaviour
{
    Transform Player;
    Vector3 Direction;

    float StartY;
    float DirectionTimer;
    bool Fugindo = false;

    public float Amplitude = 0.3f;
    public float Speed = 2;

    void Start()
    {
        Player = GameObject.FindGameObjectWithTag("Player").transform;
        StartY = transform.position.y;
        DirectionTimer = 3;
    }

    void Update()
    {
        Move();
    }

    void ChangeDirection()
    {
        Direction = new Vector3(Random.Range(-1f, 1f), 0, 0);
        DirectionTimer = 4;
    }

    void Move()
    {
        transform.position = new Vector3(
            transform.position.x,
            StartY + Mathf.Sin(Time.time * Speed) * Amplitude,
            transform.position.z
        );

        if (DirectionTimer <= 0 && Fugindo == false)
        {
            ChangeDirection();
        }

        else if (DirectionTimer > 0 && Fugindo == false)
        {
            DirectionTimer -= Time.deltaTime;
            transform.position += Direction * Time.deltaTime;
        }

        else if (Fugindo == true)
        {
            Direction = (Player.position - transform.position).normalized;
            transform.position -= Direction * Speed * 2 * Time.deltaTime;
        }
    }
    public void Run()
    {
        Fugindo = true;
    }
    public void NoRun()
    {
        Fugindo = false;
    }

}
