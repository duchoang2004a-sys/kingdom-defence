using UnityEngine;

/// <summary>
/// Bật bool "IsRecovering" trên Animator khi boss đang HỒI máu/giáp (máu tăng) để phát tư thế IdleRecovery.
/// Dùng cho Shaman (tự hồi khi không bị đánh) và Golem Băng (hồi giáp băng) theo mô tả gốc.
/// Không đổi cơ chế hồi máu - chỉ ĐỌC máu của EnemyHealth.
/// </summary>
public class BossRecoveryPose : MonoBehaviour
{
    public string boolParam = "IsRecovering";
    public float holdSeconds = 0.6f;
    public float minHeal = 0.01f;

    private BossAnimationDriver driver;
    private EnemyHealth health;
    private float lastHp;
    private float recoverUntil;
    private bool state;

    private void Awake()
    {
        driver = GetComponent<BossAnimationDriver>();
        health = GetComponent<EnemyHealth>();
    }

    private void OnEnable()
    {
        lastHp = health != null ? health.CurrentHealth : 0f;
        recoverUntil = 0f;
        state = false;
        if (driver != null) driver.SetBool(boolParam, false);
    }

    private void Update()
    {
        if (driver == null || health == null || health.IsDestroyed) return;

        float hp = health.CurrentHealth;
        if (hp > lastHp + minHeal) recoverUntil = Time.time + holdSeconds;
        lastHp = hp;

        bool want = Time.time < recoverUntil;
        if (want == state) return;
        state = want;
        driver.SetBool(boolParam, want);
    }
}
