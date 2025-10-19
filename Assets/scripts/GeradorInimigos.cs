using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GeradorInimigos : MonoBehaviour
{
    public GameObject inimigoPrefab;
    public float intervalo = 3f;
    public float limiteX = 8f;
    public float limiteY = 4f;
    public float velocidade = 3f;
    public float limiteDestruicaoX = -12f;

    void Start()
    {
        InvokeRepeating("GerarInimigo", 0f, intervalo);
    }

    void GerarInimigo()
    {
        float x = limiteX;
        float y = Random.Range(-limiteY, limiteY);
        Vector2 posicao = new Vector2(x, y);

        GameObject inimigo = Instantiate(inimigoPrefab, posicao, Quaternion.identity);
        StartCoroutine(MoverInimigo(inimigo));
    }

    IEnumerator MoverInimigo(GameObject inimigo)
    {
        while (inimigo != null)
        {
            inimigo.transform.Translate(Vector2.left * velocidade * Time.deltaTime);
            if (inimigo.transform.position.x < limiteDestruicaoX)
            {
                Destroy(inimigo);
                yield break;
            }
            yield return null;
        }
    }
}
