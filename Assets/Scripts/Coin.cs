using UnityEngine;

public class Coin : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            Debug.Log("Dapat koin!");
            FindFirstObjectByType<GameManager>().AddScore(1);
            Destroy(gameObject);
        }
    }
}
