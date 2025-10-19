using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ColisaoPlayer : MonoBehaviour
{
    private GameObject telaGameOver;

    private void OnTriggerEnter2D(Collider2D outro)
    {
        if (outro.CompareTag("Inimigo"))
        {
            Debug.Log("💥 Colidiu com inimigo!");

            // Desativa o jogador (para sumir da tela)
            gameObject.SetActive(false);

            // Cria o texto "Game Over" no centro da tela
            MostrarGameOver();

            // Reinicia a cena após 2 segundos
            Invoke("ReiniciarCena", 2f);
        }
    }

    private void MostrarGameOver()
    {
        // Cria um Canvas novo na cena
        GameObject canvasObj = new GameObject("CanvasGameOver");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObj.AddComponent<CanvasScaler>();
        canvasObj.AddComponent<GraphicRaycaster>();

        // Cria o texto
        telaGameOver = new GameObject("TextoGameOver");
        telaGameOver.transform.SetParent(canvasObj.transform);

        Text texto = telaGameOver.AddComponent<Text>();
        texto.text = "GAME OVER";
        texto.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        texto.alignment = TextAnchor.MiddleCenter;
        texto.fontSize = 64;
        texto.color = Color.red;

        // Centraliza na tela
        RectTransform rect = texto.GetComponent<RectTransform>();
        rect.localPosition = Vector3.zero;
        rect.sizeDelta = new Vector2(600, 200);
    }

    private void ReiniciarCena()
    {
        Scene cenaAtual = SceneManager.GetActiveScene();
        SceneManager.LoadScene(cenaAtual.name);
    }
}
