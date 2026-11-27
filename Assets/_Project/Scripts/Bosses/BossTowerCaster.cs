using System.Collections;
using UnityEngine;

/// <summary>
/// Boss làm tê liệt (đóng băng/choáng) một tháp trong bán kính, có hoạt ảnh + FX bám trên tháp.
/// Dùng cho Golem Băng (hiệu ứng đóng băng tháp). Cơ chế khóa tháp dùng Turret.Stun sẵn có của dự án.
/// Các số (interval, radius, duration...) là THAM SỐ CÂN BẰNG TẠM — mô tả gốc không nêu số; chỉnh trong JSON rồi Build lại.
/// </summary>
public class BossTowerCaster : MonoBehaviour
{
    public string actionName = "TowerFreeze";
    public string animTrigger = "Attack";
    public string fxKey = "TowerFreeze";
    public float duration = 2f;
    public float radius = 8f;
    public float interval = 8f;
    public float firstDelay = 4f;
    public float hitDelay = 0.25f;
    public bool autoCast = true;

    private BossAnimationDriver driver;
    private EnemyHealth health;
    private float nextCast;
    private bool busy;

    private void Awake()
    {
        driver = GetComponent<BossAnimationDriver>();
        health = GetComponent<EnemyHealth>();
        if (driver != null && !string.IsNullOrEmpty(actionName)) driver.RegisterAction(actionName, Cast);
    }

    private void OnEnable()
    {
        busy = false;
        nextCast = Time.time + firstDelay;
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        busy = false;
    }

    private void Update()
    {
        if (!autoCast || busy) return;
        if (health != null && health.IsDestroyed) return;
        if (Time.time >= nextCast)
        {
            nextCast = Time.time + interval;
            Cast();
        }
    }

    [ContextMenu("Cast tower freeze")]
    public void Cast()
    {
        if (busy || !isActiveAndEnabled) return;
        StartCoroutine(CastRoutine());
    }

    private IEnumerator CastRoutine()
    {
        busy = true;
        if (driver != null) driver.Trigger(animTrigger);
        yield return new WaitForSeconds(hitDelay);

        Turret t = PickTower(transform.position, radius);
        if (t != null)
        {
            t.Stun(duration);
            if (driver != null) driver.SpawnFx(fxKey, t.transform.position, duration, t.transform);
        }
        busy = false;
    }

    /// <summary>Chọn tháp gần nhất trong bán kính, ưu tiên tháp chưa bị khống chế.</summary>
    public static Turret PickTower(Vector3 origin, float maxRadius)
    {
        Turret[] all = Object.FindObjectsByType<Turret>(FindObjectsSortMode.None);
        Turret best = null;
        float bestScore = float.MaxValue;
        for (int i = 0; i < all.Length; i++)
        {
            Turret t = all[i];
            if (t == null || !t.gameObject.activeInHierarchy) continue;
            float d = Vector2.Distance(origin, t.transform.position);
            if (d > maxRadius) continue;
            float score = d + (t.isStunned ? 100f : 0f);
            if (score < bestScore)
            {
                bestScore = score;
                best = t;
            }
        }
        return best;
    }
}
