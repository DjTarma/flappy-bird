using UnityEngine;

public class Tiro : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.CompareTag("Inimigo"))
        {
            Destroy(outro.gameObject); // destrói o inimigo
            Destroy(gameObject);       // destrói o tiro
            ControlaPontuacao.pontuacao++; // soma ponto
        }
    }
}
