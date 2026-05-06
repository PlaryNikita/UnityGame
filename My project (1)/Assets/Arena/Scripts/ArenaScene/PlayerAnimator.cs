using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerAnimator : MonoBehaviour
{
    [Header("Ссылки")]
    public Animator animator;
    public Transform modelRoot;

    [Header("Параметры")]
    public float groundCheckDistance = 1.2f;
    public float speedSmoothing = 10f;
    public float turnSpeed = 12f;

    static readonly int SpeedHash = Animator.StringToHash("Speed");
    static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");
    static readonly int AttackHash = Animator.StringToHash("Attack");
    static readonly int HitHash = Animator.StringToHash("Hit");
    static readonly int DieHash = Animator.StringToHash("Die");

    Rigidbody rb;
    Health health;
    PlayerMovement movement;
    float displayedSpeed;
    bool died;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        health = GetComponent<Health>();
        movement = GetComponent<PlayerMovement>();
    }

    void Start()
    {
        if (animator == null && modelRoot != null) animator = modelRoot.GetComponent<Animator>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (animator == null) Debug.LogError("[PlayerAnimator] Animator не найден! Перетащи его вручную в поле Animator компонента PlayerAnimator.");
    }

    void OnEnable()
    {
        if (health != null)
        {
            health.onDamaged.AddListener(OnDamaged);
            health.onDied.AddListener(OnDied);
        }
    }

    void OnDisable()
    {
        if (health != null)
        {
            health.onDamaged.RemoveListener(OnDamaged);
            health.onDied.RemoveListener(OnDied);
        }
    }

    void Update()
    {
        if (animator == null || died) return;

        float targetSpeed = movement != null ? movement.CurrentSpeed : 0f;
        displayedSpeed = Mathf.Lerp(displayedSpeed, targetSpeed, Time.deltaTime * speedSmoothing);
        animator.SetFloat(SpeedHash, displayedSpeed);

        bool grounded = movement != null ? movement.IsGrounded : Physics.Raycast(transform.position, Vector3.down, groundCheckDistance);
        animator.SetBool(IsGroundedHash, grounded);

        if (modelRoot != null && movement != null && movement.MoveDirection.sqrMagnitude > 0.01f)
        {
            Quaternion target = Quaternion.LookRotation(movement.MoveDirection, Vector3.up);
            modelRoot.rotation = Quaternion.Slerp(modelRoot.rotation, target, Time.deltaTime * turnSpeed);
        }
    }

    public void TriggerAttack()
    {
        if (animator != null && !died) animator.SetTrigger(AttackHash);
    }

    void OnDamaged()
    {
        if (animator != null && !died) animator.SetTrigger(HitHash);
    }

    void OnDied()
    {
        if (animator == null) return;
        died = true;
        animator.SetTrigger(DieHash);
    }
}
