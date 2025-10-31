using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FinishLine : MonoBehaviour
{
    // Biến này để đảm bảo chỉ kích hoạt 1 lần duy nhất
    private bool hasFinished = false;

    // Hàm này tự động chạy khi có vật gì đó chạm vào collider
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Kiểm tra xem vật chạm vào có tag "Player" không và chưa về đích
        if (other.CompareTag("Player") && !hasFinished)
        {
            hasFinished = true; // Đánh dấu là đã về đích

            Debug.Log("Player crossed the finish line!");

            // Gọi hàm PlayerFinished() từ ScoreManager
            ScoreManager.instance.PlayerFinished();
        }
    }
}