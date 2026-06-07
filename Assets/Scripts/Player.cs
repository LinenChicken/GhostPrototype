using UnityEngine;

public class Player : MonoBehaviour

{
    Rigidbody2D Rig;
    BoxCollider2D Col;
    public float Speed = 4;
    public float JumpForce = 8; 

    bool IsJump;

    void Start()
    {
        Rig = GetComponent<Rigidbody2D>();
        Col = GetComponent<BoxCollider2D>();
    }

    void Update()
    {
        Move();
        Jump();
        DownMove();
    }

    void Move()
    {
        Vector3 Moviment = new Vector3(Input.GetAxis("Horizontal"), 0f, 0f);
        transform.position += Moviment * Time.deltaTime * Speed;
    }

    void Jump()
    {
        if(Input.GetButtonDown("Jump") && IsJump == false)
        {
            Rig.AddForce(new Vector3(0f, JumpForce, 0f), ForceMode2D.Impulse);
            IsJump = true;
        }
    }
    
    // Verifica se o jogador está colidindo com o chão para permitir pular novamente.
    void OnCollisionEnter2D(Collision2D Collision)
    {
        if(Collision.gameObject.layer == 10)
        {
            IsJump = false;
        }
    }

    void DownMove()
    {   
        // Sistema provisório para atravessar plataformas.
        if(Input.GetKey(KeyCode.S))
        {
            Col.enabled = false;
        }

        else
        {
            Col.enabled = true;
        }
    }
}
