using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Controle : MonoBehaviour
{
    public int velocidade = 10;
    public int forcaDoPulo = 250;
    public Transform terra;
    public LayerMask chao;

    private float MoveX = 1f; // Define o movimento constante para a direita
    private bool noChao;
    private bool direita = true;
    private Animator animator;
    private Rigidbody2D rb;

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>(); // Otimização: guarda a referência do Rigidbody2D
    }

    void Update()
    {
        moveJogador();
        viraJogador();
    }

    void viraJogador()
    {
        if (MoveX > 0)
        {
            direita = true;
        }
        else if (MoveX < 0)
        {
            direita = false;
        }

        Vector2 escala = transform.localScale;
        if ((escala.x > 0 && !direita) || (escala.x < 0 && direita))
        {
            escala.x = escala.x * -1;
            transform.localScale = escala;
        }
    }

    void moveJogador()
    {
        // CONTROLE AUTOMÁTICO
        MoveX = 1f; // Força o movimento para a direita sem precisar apertar teclas
        noChao = Physics2D.Linecast(transform.position, terra.position, chao);

        if (Input.GetButtonDown("Jump") && noChao)
        {
            pula();
        }
        
        if (Input.GetButtonDown("Fire1"))
        {
            ataca();
        }

        // FÍSICA
        rb.linearVelocity = new Vector2(MoveX * velocidade, rb.linearVelocity.y);

        // ANIMAÇÃO
        animator.SetBool("NoChao", noChao);
        animator.SetBool("Correndo", MoveX != 0); // Como MoveX é 1, ficará sempre true
    }

    void ataca()
    {
        animator.SetTrigger("Ataque");
    }

    void pula()
    {
        rb.AddForce(Vector2.up * forcaDoPulo);
    }
}