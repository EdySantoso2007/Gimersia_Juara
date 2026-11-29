using UnityEngine;

public class PlayerPortraitController : MonoBehaviour
{
    private Animator uiAnimator;
    private Rigidbody2D playerRb; // Ganti jika player digerakkan cara lain

    private static readonly int IsWalkingHash = Animator.StringToHash("isWalking");

    void Start()
    {
        uiAnimator = GetComponent<Animator>();
        
        // Cari Rigidbody2D dari Player di scene
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            playerRb = player.GetComponent<Rigidbody2D>();
        }
    }

    void LateUpdate()
    {
        if (playerRb == null || uiAnimator == null) return;

        // Ambil info apakah player sedang bergerak
        bool isMoving = playerRb.linearVelocity.magnitude > 0.05f;

        // Kirim info gerakan ke Animator UI Potret agar berganti Walk/Idle
        uiAnimator.SetBool(IsWalkingHash, isMoving);
    }
}