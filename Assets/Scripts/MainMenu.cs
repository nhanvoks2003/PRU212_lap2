using UnityEngine;
using UnityEngine.SceneManagement; // BẮT BUỘC: Thư viện để chuyển Scene

public class MainMenu : MonoBehaviour
{
    // Kéo đối tượng "InstructionsPanel" từ Hierarchy vào ô này trong Inspector
    [Header("UI Panels")]
    public GameObject instructionsPanel;

    void Start()
    {
        // Đảm bảo panel hướng dẫn luôn tắt khi bắt đầu
        if (instructionsPanel != null)
        {
            instructionsPanel.SetActive(false);
        }
    }

    // --- HÀM CHO CÁC NÚT BẤM ---

    // Hàm này sẽ được gán cho Nút "Bắt Đầu" (StartButton)
    public void StartGame()
    {
        // Thay "Level1" bằng tên Scene (màn chơi) của bạn
        // QUAN TRỌNG: Bạn phải thêm "Level1" vào File > Build Settings...
        SceneManager.LoadScene("Level1");
    }

    // Hàm này được gán cho Nút "Hướng Dẫn" (InstructionsButton)
    public void ShowInstructions()
    {
        if (instructionsPanel != null)
        {
            instructionsPanel.SetActive(true); // Hiện panel hướng dẫn
        }
    }

    // Hàm này được gán cho Nút "Quay Lại" (BackButton) bên trong panel hướng dẫn
    public void HideInstructions()
    {
        if (instructionsPanel != null)
        {
            instructionsPanel.SetActive(false); // Ẩn panel hướng dẫn
        }
    }

    // Hàm này được gán cho Nút "Thoát" (QuitButton)
    public void QuitGame()
    {
        Debug.Log("Đang thoát game..."); // Dòng này để kiểm tra trong Editor

        // Dòng này chỉ hoạt động khi bạn đã build game (file .exe)
        Application.Quit();
    }
}