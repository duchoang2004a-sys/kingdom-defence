using UnityEngine;

/// <summary>
/// EnemyHealth trả boss về ObjectPool NGAY khi chết nên clip "chết" trên chính boss không kịp phát.
/// Script này bắt sự kiện GameEvents.OnEnemyKilled và sinh một "bóng ma" FX (clip chết) tại chỗ,
/// copy scale/lật hướng của thân boss. Quái con do EnemyHealth tự tách ra như cũ (không đổi cơ chế).
/// </summary>
public class BossDeathGhost : MonoBehaviour
{
    public string fxKey = "Death";

    private BossAnimationDriver driver;
    private SpriteRenderer body;

    private void Awake()
    {
        driver = GetComponent<BossAnimationDriver>();
        body = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        GameEvents.OnEnemyKilled += HandleKilled;
    }

    private void OnDisable()
    {
        GameEvents.OnEnemyKilled -= HandleKilled;
    }

    private void HandleKilled(Enemy enemy, DamageInfo info)
    {
        if (enemy == null || enemy.gameObject != gameObject || driver == null) return;

        GameObject ghost = driver.SpawnFx(fxKey, transform.position, 0f, null);
        if (ghost == null) return;

        ghost.transform.localScale = transform.localScale;
        SpriteRenderer gs = ghost.GetComponent<SpriteRenderer>();
        if (gs != null && body != null)
        {
            gs.flipX = body.flipX;
            gs.sortingOrder = body.sortingOrder;
        }
    }
}
