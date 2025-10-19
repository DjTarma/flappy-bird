using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ControlaPontuacao : MonoBehaviour
{
    public static int pontuacao = 0;
    private Text textoPontuacao;

    void Start()
    {
        // Cria Canvas e texto na tela
        GameObject canvasObj = new GameObject("CanvasPontuacao");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObj.AddComponent<CanvasScaler>();
        canvasObj.AddComponent<GraphicRaycaster>();

        // Cria o texto
        GameObject textoObj = new GameObject("TextoPontuacao");
        textoObj.transform.SetParent(canvasObj.transform);

        textoPontuacao = textoObj.AddComponent<Text>();
        textoPontuacao.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        textoPontuacao.fontSize = 32;
        textoPontuacao.color = Color.white;
        textoPontuacao.alignment = TextAnchor.UpperLeft;

        // Posiciona no topo esquerdo da tela
        RectTransform rect = textoPontuacao.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0, 1);
        rect.anchorMax = new Vector2(0, 1);
        rect.pivot = new Vector2(0, 1);
        rect.anchoredPosition = new Vector2(20, -20);
        rect.sizeDelta = new Vector2(300, 100);
    }

    void Update()
    {
        textoPontuacao.text = "Pontos: " + pontuacao;
    }
}
