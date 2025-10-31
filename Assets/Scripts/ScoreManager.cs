using UnityEngine;
using TMPro; // Bắt buộc: Dùng cho TextMeshPro
using System.Collections;
using UnityEngine.SceneManagement; // Bắt buộc: Dùng để tải lại Scene (Chơi lại)

public class ScoreManager : MonoBehaviour
{
    // --- PHẦN SINGLETON ---
    public static ScoreManager instance;

    [Header("Score UI")]
    public TextMeshProUGUI scoreText; // Kéo Text (TMP) hiển thị điểm vào đây
    private int score = 0;
    private bool isGameOver = false; // Tránh game over nhiều lần

    [Header("Trick UI")]
    public TextMeshProUGUI trickScoreText; // Kéo Text (TMP) hiển thị điểm trick tạm thời vào đây

    // --- PHẦN TẠO XU NGẪU NHIÊN ---
    [Header("Coin Spawning")]
    public GameObject coinPrefab;
    public int numberOfCoins = 20;
    [Header("Spawn Area")]
    public float minX = 0f;
    public float maxX = 100f;
    public float spawnHeightY = 20f;
    [Header("Raycast Settings")]
    public LayerMask groundLayer;
    public float ySpawnOffset = 1f;

    // --- PHẦN GAME OVER ---
    [Header("Game Over UI")]
    public GameObject gameOverPanel;
    // --- THÊM DÒNG MỚI NÀY ---
    public TextMeshProUGUI gameOverTitleText; // Kéo chữ "GAME OVER" (TitleText) vào đây
    public TextMeshProUGUI finalScoreText;

    // --- CÁC HÀM CỦA UNITY ---
    private void Awake()
    {
        if (instance == null) { instance = this; }
        else { Destroy(gameObject); return; }
        Time.timeScale = 1f;
        isGameOver = false;
    }

    void Start()
    {
        if (gameOverPanel != null) { gameOverPanel.SetActive(false); }
        score = 0;
        UpdateScoreText();
        if (trickScoreText != null) { trickScoreText.text = ""; }
        SpawnCoins();
    }

    // --- CÁC HÀM QUẢN LÝ ĐIỂM ---
    public void AddScore(int amount)
    {
        if (isGameOver) return;
        score += amount;
        UpdateScoreText();
    }

    public void AddTrickScore(int trickPoints)
    {
        if (isGameOver) return;
        if (trickPoints > 0)
        {
            score += trickPoints;
            UpdateScoreText();
            Debug.Log("Received " + trickPoints + " points from trick!");
            if (trickScoreText != null)
            {
                trickScoreText.text = "+" + trickPoints + " Trick!";
                StartCoroutine(HideTrickScoreAfterDelay(1.5f));
            }
        }
    }

    IEnumerator HideTrickScoreAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (trickScoreText != null) { trickScoreText.text = ""; }
    }

    void UpdateScoreText()
    {
        if (scoreText != null) { scoreText.text = "Score: " + score; }
        else { Debug.LogError("ScoreText (UI) chưa được gán trong ScoreManager!"); }
    }

    // (Hàm SpawnCoins giữ nguyên...)
    void SpawnCoins()
    {
        if (coinPrefab == null) { Debug.LogError("Coin Prefab chưa được gán!"); return; }
        if (groundLayer == 0) { Debug.LogError("Ground Layer chưa được gán!"); return; }
        for (int i = 0; i < numberOfCoins; i++)
        {
            float randomX = Random.Range(minX, maxX);
            Vector2 rayStartPoint = new Vector2(randomX, spawnHeightY);
            RaycastHit2D hit = Physics2D.Raycast(rayStartPoint, Vector2.down, 100f, groundLayer);
            if (hit.collider != null)
            {
                Vector2 spawnPosition = hit.point + new Vector2(0, ySpawnOffset);
                Instantiate(coinPrefab, spawnPosition, Quaternion.identity);
            }
        }
    }

    // --- CÁC HÀM XỬ LÝ KẾT THÚC GAME ---
    public void PlayerDied()
    {
        if (isGameOver) return;
        isGameOver = true;
        Debug.Log("GAME OVER!");
        Time.timeScale = 0f; // Dừng game

        // Đặt tiêu đề là GAME OVER
        if (gameOverTitleText != null) { gameOverTitleText.text = "GAME OVER"; }
        if (finalScoreText != null) { finalScoreText.text = "Score: " + score; }
        if (gameOverPanel != null) { gameOverPanel.SetActive(true); }
    }

    // --- HÀM MỚI ĐỂ XỬ LÝ VỀ ĐÍCH ---
    public void PlayerFinished()
    {
        if (isGameOver) return; // Nếu đã chết/về đích thì không chạy nữa
        isGameOver = true;
        Debug.Log("GAME FINISH!");
        Time.timeScale = 0f; // Dừng game

        // Đặt tiêu đề là GAME FINISH
        if (gameOverTitleText != null) { gameOverTitleText.text = "GAME FINISH"; }
        if (finalScoreText != null) { finalScoreText.text = "Score: " + score; }
        if (gameOverPanel != null) { gameOverPanel.SetActive(true); } // Hiện panel
    }

    // (Các hàm Nút bấm giữ nguyên...)
    public void ReplayGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void GoToMenu()
    {
        SceneManager.LoadScene(0);
    }
}