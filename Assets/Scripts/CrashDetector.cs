using System.Collections;
using System.Collections.Generic;
using UnityEngine;
// using UnityEngine.SceneManagement; // Không còn cần thiết nữa

public class CrashDetector : MonoBehaviour
{
    // [SerializeField] float loadDelay = 0.5f; // Không còn cần thiết nữa
    [SerializeField] ParticleSystem crashEffect;
    [SerializeField] AudioClip crashSFX;

    bool hasCrashed = false; // Biến này để đảm bảo chỉ "chết" 1 lần

    void OnTriggerEnter2D(Collider2D other)
    {
        // Kiểm tra xem có va chạm với "Ground" và chưa "chết"
        if (other.tag == "Ground" && !hasCrashed)
        {
            hasCrashed = true;

            // Tắt điều khiển của Player
            FindObjectOfType<PlayerController>().DisableControls();

            // Chạy hiệu ứng và âm thanh
            crashEffect.Play();
            GetComponent<AudioSource>().PlayOneShot(crashSFX);

            // --- ĐÂY LÀ THAY ĐỔI QUAN TRỌNG ---
            // Gọi màn hình Game Over từ ScoreManager
            ScoreManager.instance.PlayerDied();
        }
    }

    
}