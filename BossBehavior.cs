using UnityEngine;

public class BossBehaviour : MonoBehaviour
{
    public float speed = 2f;          // Kecepatan boss
    public int attackDamage = 20;     // Damage serangan
    public int bossHP = 100;          // HP boss
    public float bossLifetime = 5f;   // Berapa lama boss hidup (detik)

    private Transform playerTransform;

    void Start()
    {
        // Cari player
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            playerTransform = playerObject.transform;
        }
        else
        {
            Debug.LogError("Player tidak ditemukan!");
        }

        // Hapus boss setelah beberapa detik
        Destroy(gameObject, bossLifetime);
    }

    void Update()
    {
        if (playerTransform == null) return;

        // Kejar player
        Vector3 direction = (playerTransform.position - transform.position).normalized;
        transform.position += direction * speed * Time.deltaTime;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            HPSystem playerHealth = collision.gameObject.GetComponent<HPSystem>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(attackDamage);
            }
        }
    }

    public void TakeDamage(int damage)
    {
        bossHP -= damage;
        Debug.Log("Boss kena damage: " + damage + " | Sisa HP: " + bossHP);

        if (bossHP <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Boss dikalahkan!");
        Destroy(gameObject);
    }
}
