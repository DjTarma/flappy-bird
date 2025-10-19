using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControlaJogadorMouseEsquerdo : MonoBehaviour
{
    bool comecou;
    Rigidbody2D corpoJogador;
    Vector2 forcaImpulso = new Vector2(0, 250f);

    void Start()
    {
        corpoJogador = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            if (!comecou)
            {
                comecou = true;
                corpoJogador.isKinematic = false;
            }
            corpoJogador.velocity = Vector2.zero;
            corpoJogador.AddForce(forcaImpulso);
        }
    }
}
