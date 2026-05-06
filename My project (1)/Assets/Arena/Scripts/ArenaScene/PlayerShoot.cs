using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShoot : MonoBehaviour
{
    [Header("��������� ��������")]
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float fireRate = 0.3f;

    [Header("����")]
    public AudioClip shootSound;
    [Range(0f, 1f)] public float shootVolume = 0.8f;

    private float nextFireTime = 0f;

    void Update()
    {
        if (Mouse.current.leftButton.isPressed && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;
            Shoot();
        }
    }

    void Shoot()
    {
        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        Vector3 targetPoint = ray.GetPoint(50f);
        Vector3 direction = (targetPoint - firePoint.position).normalized;

        Instantiate(projectilePrefab, firePoint.position, Quaternion.LookRotation(direction));

        // ���� �������� � 3D, �� ����� ����
        AudioManager.Instance?.PlaySFX(shootSound, firePoint.position, shootVolume);

        var animator = GetComponent<PlayerAnimator>();
        if (animator != null) animator.TriggerAttack();
    }
}