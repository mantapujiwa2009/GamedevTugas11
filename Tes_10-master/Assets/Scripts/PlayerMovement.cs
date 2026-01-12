using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem; // Namespace wajib untuk Input System baru

public class PlayerMovement : MonoBehaviour
{
    [Header("Settings")]
    public float moveSpeed = 5f;

    [Header("Input Setup")]
    // Referensi ke Action Asset yang sudah dibuat di Editor
    public InputActionReference moveActionRef;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    [SerializeField] public SpriteRenderer sprite;
    private Animator animator;
    private int lastDirection;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    // --- PENTING: Input Action harus di-Enable/Disable manual ---
    void OnEnable()
    {
        // TODO 1: Aktifkan (Enable) action reference agar input bisa terbaca
        // ...
        moveActionRef.action.Enable();
    }

    void OnDisable()
    {
        // TODO 2: Matikan (Disable) action reference untuk mencegah memory leak/error
        // ...
        moveActionRef.action.Disable();
    }

    void Update()
    {
        // TODO 3: Baca nilai Vector2 dari Input Action
        // Hint: Gunakan .action.ReadValue<Vector2>()
        // moveInput = ...
        moveInput = moveActionRef.action.ReadValue<Vector2>();

        if (moveInput.x > 0) {
            sprite.flipX = false;
        } else if (moveInput.x < 0) {
            sprite.flipX = true;
        }
        
        PlayAnimation();
    }

    void FixedUpdate()
    {
        // TODO 4: Gerakkan karakter menggunakan Rigidbody Position
        // Rumus: Posisi Saat Ini + (Input * Kecepatan * FixedDeltaTime)
        // rb.MovePosition(...);
        rb.MovePosition(rb.position + (moveInput * moveSpeed *  Time.deltaTime));
    }

    void PlayAnimation()
        {
        if (moveInput != Vector2.zero) {
        moveInput.Normalize();
        animator.SetFloat("Y", moveInput.y);
        animator.SetFloat("X", moveInput.x);        
        }

        animator.SetBool("isWalking", moveInput != Vector2.zero);
       }
    }
