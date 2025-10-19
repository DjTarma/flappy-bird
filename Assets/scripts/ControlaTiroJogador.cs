using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControlaTiroJogador : MonoBehaviour
{
    public GameObject tiroPrefab; // arraste o prefab aqui no Inspector
    public float velocidadeTiro = 10f;
    public float tempoRecarga = 2f; // cooldown de 2 segundos

    private float proximoTiro = 0f;

    void Update()
    {
        // Botão direito do mouse (Fire2)
        if (Input.GetMouseButtonDown(1) && Time.time >= proximoTiro)
        {
            Atirar();
            proximoTiro = Time.time + tempoRecarga;
        }
    }

    void Atirar()
{
    if (tiroPrefab == null)
    {
        Debug.LogWarning("Nenhum prefab de tiro atribuído ao jogador!");
        return;
    }

    // Cria o tiro na posição do jogador
    GameObject tiro = Instantiate(tiroPrefab, transform.position, Quaternion.identity);

    // 🔽 Ajuste de escala automática
    tiro.transform.localScale = new Vector3(0.2f, 0.2f, 1f);

    // Adiciona movimento
    Rigidbody2D rb = tiro.GetComponent<Rigidbody2D>();
    if (rb != null)
    {
        rb.velocity = Vector2.right * velocidadeTiro;
    }

    // Destroi após 3 segundos
    Destroy(tiro, 3f);
}
}
