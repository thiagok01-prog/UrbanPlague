using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

using UnityEngine.SceneManagement;

public class Saude : MonoBehaviour
{
    public bool morto;
    public int saude;
    private Animator animator;
    public int pontuacao = 0;
    public float tempoExtra = 0.0f;

    // Start is called before the first frame update
    void Start()
    {
        morto = false;
        animator = gameObject.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void dano(int x)
    {
        saude -= x;
        if (saude <= 0)
        {
            
            animator.SetTrigger("Morte");
            if (gameObject.tag == "Player")
            {
                StartCoroutine(morre());
            }
            else if (GameManager.gm && !morto)
            {
                GameManager.gm.targetHit(pontuacao, tempoExtra);
            }
            StartCoroutine(morreinimigo());
            morto = true;
        }
    }

    public void danoMax()
    {
        saude = 0;
        morto = true;
        animator.SetTrigger("Morte");
        if (gameObject.tag == "Player")
        {
            StartCoroutine(morre());
                }
    }

    IEnumerator morre()
    {
        yield return new WaitForSeconds(2.0f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    IEnumerator morreinimigo()
    {

        
        yield return new WaitForSeconds(2.0f);
        Destroy(gameObject);
    }

}
