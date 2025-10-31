using UnityEngine;
using UnityEngine.SceneManagement;

public class Coin : MonoBehaviour
{
    public int pointsToAdd = 10;

    // Hàm này sẽ tự động chạy khi có vật gì đó "đi vào" trigger
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Kiểm tra xem vật đi vào có phải là "Player" không
        if (other.CompareTag("Player"))
        {
            // Nếu đúng là Player:
            // 1. Tìm ScoreManager và gọi hàm AddScore
            ScoreManager.instance.AddScore(pointsToAdd);

            // 2. Tự hủy đồng xu này
            Destroy(gameObject);
        }
    }
}