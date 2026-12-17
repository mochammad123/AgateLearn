using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float speed = 5f;
    [SerializeField] GameObject coinPrefab;
    int hp = 100;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Player Siap");
        Debug.Log(speed);
        for(int i = 1; i <= 3; i++)
        {
            float randomX = Random.Range(-6f, 1f);
            float randomY = Random.Range(-4f, 4f);
            SpawnCoin(new Vector3(randomX, randomY, 0f));
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        // dipanggil tiap frame
        float moveX = Input.GetAxisRaw("Horizontal"); // A/D atau panah kiri/kanan
        float moveY = Input.GetAxisRaw("Vertical");
        transform.Translate(Vector3.right * moveX * speed * Time.deltaTime);
        transform.Translate(Vector3.up * moveY * speed * Time.deltaTime);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Enemy")) 
        {
            hp -= 20;
            Debug.Log("Kena musuh");

            if(hp <= 0)
            {
                Debug.Log("Game Over!");
                FindFirstObjectByType<GameManager>().ShowGameOver();
            }
        }
    }

    void SpawnCoin(Vector3 posisi)
    {
        Instantiate(coinPrefab, posisi, Quaternion.identity);
    }
}
