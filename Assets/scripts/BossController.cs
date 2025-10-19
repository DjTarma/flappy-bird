using UnityEngine;
using System.Collections;

public class BossController : MonoBehaviour
{
    [Header("Referências")]
    public GameController gameController;
    public GameObject bossProjectilePrefab;

    [Header("Configurações do Boss")]
    public float emergeSpeed = 1.5f;
    public int health = 10;
    public float shootInterval = 2f;

    private bool emerged = false;
    private Transform player;

    void Start()
    {
        player = GameObject.FindWithTag("Player")?.transform;
        StartCoroutine(Emerge());
    }

    IEnumerator Emerge()
    {
        Vector3 targetPos = new Vector3(transform.position.x, 0f, 0f);
        while (transform.position.y < targetPos.y)
        {
            transform.position += Vector3.up * emergeSpeed * Time.deltaTime;
            yield return null;
        }

        emerged = true;
        StartCoroutine(ShootProjectiles());
    }

    IEnumerator ShootProjectiles()
    {
        yield return new WaitUntil(() => emerged);

        while (health > 0)
        {
            if (bossProjectilePrefab != null && player != null)
            {
                GameObject proj = Instantiate(bossProjectilePrefab, transform.position, Quaternion.identity);
                Rigidbody2D rb = proj.GetComponent<Rigidbody2D>();

                Vector2 dir = (player.position - transform.position).normalized;
                rb.velocity = dir * 5f;

                proj.tag = "BossProjectile";
                Destroy(proj, 3f);
            }
            else
            {
                Debug.LogWarning("⚠️ bossProjectilePrefab ou player não definidos!");
            }

            yield return new WaitForSeconds(shootInterval);
        }
    }

    public void TakeDamage(int amount)
    {
        if (!emerged) return;

        health -= amount;
        if (health <= 0)
        {
            gameController.Victory();
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PlayerProjectile"))
        {
            TakeDamage(1);
            Destroy(collision.gameObject);
        }
    }
}
