using UnityEngine;

[RequireComponent(typeof(Animator))]
public class EnemyAnimationController : MonoBehaviour
{
    [Header("Movement Detection")]
    public float minMoveSpeed = 0.05f;      // Kecepatan minimal agar dianggap berjalan
    public float stopGraceTime = 0.1f;      // Jeda singkat agar tidak berkedip ke Idle antar FixedUpdate

    private Animator animator;
    private Rigidbody2D rb;
    private Vector3 lastPosition;
    private float idleTimer;

    private static readonly int IsWalkingHash = Animator.StringToHash("isWalking");

    void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        lastPosition = transform.position;
    }

    void LateUpdate()
    {
        float currentSpeed = 0f;

        // 1. Cek kecepatan dari Rigidbody2D jika tersedia
        if (rb != null)
        {
            currentSpeed = rb.linearVelocity.magnitude;
        }

        // 2. Cadangan jika digerakkan lewat transform.position
        if (currentSpeed <= 0.001f && Time.deltaTime > 0f)
        {
            float distance = Vector3.Distance(transform.position, lastPosition);
            currentSpeed = distance / Time.deltaTime;
        }

        lastPosition = transform.position;

        if (currentSpeed > minMoveSpeed)
        {
            idleTimer = stopGraceTime;
            animator.SetBool(IsWalkingHash, true);
        }
        else
        {
            idleTimer -= Time.deltaTime;
            if (idleTimer <= 0f)
            {
                animator.SetBool(IsWalkingHash, false);
            }
        }
    }
}