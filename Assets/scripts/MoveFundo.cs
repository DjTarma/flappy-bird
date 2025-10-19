using UnityEngine;
using System.Collections;
public class MoveFundo : MonoBehaviour
{
    SpriteRenderer grafico;

    void Start()
    {
        grafico = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        float offset = Time.time * 0.5f;
        grafico.material.SetTextureOffset("_MainTex", new Vector2(offset, 0));
    }
}
