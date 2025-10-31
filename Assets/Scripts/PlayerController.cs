using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float torqueAmount = 1f;
    [SerializeField] float boostSpeed = 30f;
    [SerializeField] float baseSpeed = 20f;

    // --- Cài đặt mới cho Tricks ---
    [Header("Trick Settings")]
    [SerializeField] float airTimeThreshold = 0.1f; // Thời gian tối thiểu trên không để bắt đầu trick
    [SerializeField] float trickRotationMultiplier = 5f; // Hệ số nhân cho độ xoay để tính điểm
    [SerializeField] int minTrickScore = 50; // Điểm trick tối thiểu để được công nhận
    [SerializeField] LayerMask groundLayer; // Kéo Layer "Ground" vào đây trong Inspector

    Rigidbody2D rb2d;
    SurfaceEffector2D surfaceEffector2D;
    bool canMove = true;

    // --- Biến trạng thái Trick ---
    private bool isOnGround;
    private float currentAirTime;
    private float currentTrickRotationAngle; // Tổng độ xoay tích lũy trong 1 trick

    // Start is called before the first frame update
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        surfaceEffector2D = FindObjectOfType<SurfaceEffector2D>();
        isOnGround = true; // Giả định bắt đầu trên mặt đất
        currentAirTime = 0;
        currentTrickRotationAngle = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (canMove)
        {
            RotatePlayer();
            RespondToBoost();
        }

        // Xử lý logic Trick độc lập với canMove
        HandleTrickDetection();
    }

    public void DisableControls()
    {
        canMove = false;
        // Đặt tốc độ về 0 hoặc baseSpeed khi bị disable
        if (surfaceEffector2D != null)
        {
            surfaceEffector2D.speed = baseSpeed;
        }
    }

    void RespondToBoost()
    {
        if (Input.GetKey(KeyCode.UpArrow))
        {
            if (surfaceEffector2D != null)
            {
                surfaceEffector2D.speed = boostSpeed;
            }
        }
        else
        {
            if (surfaceEffector2D != null)
            {
                surfaceEffector2D.speed = baseSpeed;
            }
        }
    }

    void RotatePlayer()
    {
        float rotationInput = 0; // Để lưu trữ hướng xoay

        if (Input.GetKey(KeyCode.LeftArrow))
        {
            rb2d.AddTorque(torqueAmount);
            rotationInput = torqueAmount;
        }
        else if (Input.GetKey(KeyCode.RightArrow))
        {
            rb2d.AddTorque(-torqueAmount);
            rotationInput = -torqueAmount;
        }

        // Nếu đang trên không VÀ có input xoay
        if (!isOnGround && Mathf.Abs(rotationInput) > 0.01f) // 0.01f để tránh lỗi float nhỏ
        {
            // Tích lũy độ xoay trong không trung
            currentTrickRotationAngle += Mathf.Abs(rb2d.angularVelocity) * Time.deltaTime;
        }
    }

    // --- Logic Phát hiện Trick Mới ---
    void OnCollisionEnter2D(Collision2D other)
    {
        // Khi chạm vào "Ground"
        if (((1 << other.gameObject.layer) & groundLayer) != 0) // Kiểm tra Layer
        {
            if (!isOnGround) // Vừa tiếp đất
            {
                isOnGround = true;

                // Nếu có thời gian trên không đủ và có xoay
                if (currentAirTime >= airTimeThreshold && currentTrickRotationAngle > 0)
                {
                    int trickScore = Mathf.RoundToInt(currentTrickRotationAngle * trickRotationMultiplier);
                    if (trickScore >= minTrickScore) // Chỉ tính trick nếu điểm đủ lớn
                    {
                        ScoreManager.instance.AddTrickScore(trickScore);
                        Debug.Log("Trick Landed! Score: " + trickScore + ", Rotation: " + currentTrickRotationAngle);
                    }
                }
                // Reset trick data
                currentAirTime = 0;
                currentTrickRotationAngle = 0;
            }
        }
    }

    void OnCollisionExit2D(Collision2D other)
    {
        // Khi rời khỏi "Ground"
        if (((1 << other.gameObject.layer) & groundLayer) != 0)
        {
            isOnGround = false;
        }
    }

    void HandleTrickDetection()
    {
        if (!isOnGround)
        {
            currentAirTime += Time.deltaTime; // Tăng thời gian trên không
            //Debug.Log("Air Time: " + currentAirTime + ", Rotation: " + currentTrickRotationAngle);
        }
    }
}