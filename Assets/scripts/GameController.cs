using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class GameController : MonoBehaviour
{
    [Header("Objetos do jogo")]
    public GameObject player;
    public GameObject enemyPrefab;
    public GameObject bossPrefab;
    public GameObject projectilePrefab;

    [Header("Referências UI")]
    public Text scoreText;
    public Text gameOverText;
    public Text victoryText;

    private int score = 0;
    private bool isGameOver = false;
    private bool bossSpawned = false;
    private bool bossDefeated = false;
    private bool canShoot = true;

    void Start()
    {
        if (gameOverText) gameOverText.gameObject.SetActive(false);
        if (victoryText) victoryText.gameObject.SetActive(false);
        UpdateScoreText();

        StartCoroutine(SpawnEnemies());
    }

    void Update()
    {
        if (isGameOver || bossDefeated) return;

        // Disparo (botão direito)
        if (Input.GetMouseButtonDown(1) && canShoot)
        {
            StartCoroutine(ShootProjectile());
        }
    }

    IEnumerator SpawnEnemies()
    {
        while (!isGameOver && !bossSpawned)
        {
            Vector3 spawnPos = new Vector3(8f, Random.Range(-3f, 3f), 0);
            Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
            yield return new WaitForSeconds(2f);
        }
    }

    IEnumerator ShootProjectile()
    {
        canShoot = false;

        if (projectilePrefab == null) yield break;

        GameObject proj = Instantiate(projectilePrefab, player.transform.position, Quaternion.identity);
        proj.transform.localScale = new Vector3(0.3f, 0.3f, 1f);
        proj.tag = "PlayerProjectile";

        Rigidbody2D rb = proj.GetComponent<Rigidbody2D>();
        rb.velocity = Vector2.right * 8f;

        Destroy(proj, 2f);

        yield return new WaitForSeconds(2f);
        canShoot = true;
    }

    public void AddScore(int value)
    {
        score += value;
        UpdateScoreText();

        // Só gera boss quando atinge 5 pontos
        if (score >= 5 && !bossSpawned)
        {
            bossSpawned = true;
            StartCoroutine(SpawnBoss());
        }
    }

    void UpdateScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = "Pontos: " + score;
            scoreText.alignment = TextAnchor.UpperLeft;
            scoreText.rectTransform.anchoredPosition = new Vector2(80, -30);
        }
    }

    public void GameOver()
    {
        isGameOver = true;
        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(true);
            gameOverText.text = "Game Over!";
        }
    }

    IEnumerator SpawnBoss()
    {
        yield return new WaitForSeconds(1.5f);

        if (bossPrefab == null)
        {
            Debug.LogWarning("⚠️ BossPrefab não atribuído no GameController!");
            yield break;
        }

        // Cria o boss emergindo do chão
        GameObject boss = Instantiate(bossPrefab, new Vector3(0, -4f, 0), Quaternion.identity);

        // Garante que tenha o script BossController
        BossController bossCtrl = boss.GetComponent<BossController>();
        if (bossCtrl == null)
        {
            bossCtrl = boss.AddComponent<BossController>();
        }

        bossCtrl.gameController = this;
    }

    public void Victory()
    {
        bossDefeated = true;
        if (victoryText != null)
        {
            victoryText.gameObject.SetActive(true);
            victoryText.text = "Você venceu!";
        }
    }
}
