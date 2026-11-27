using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Lich Vô Thanh (Boss M7) - runtime cho các kỹ năng đã mô tả:
///  - SpatialRift ("Vỡ mặt phẳng không gian" = DỊCH CHUYỂN): Lich chìm vào khe nứt (không bị nhắm tới, không bị chặn)
///    rồi trồi lên PHÍA TRƯỚC trên đường đi. Hiệu ứng: clip chìm (SpatialRift) -> ẩn (khe nứt mờ dần ở điểm đi) -> clip trồi (RiftReturn = chìm phát ngược) ở điểm đến.
///  - Summon: triệu hồi Lich Little (hoạt ảnh Summon + sinh minion).
///  - TowerStun: choáng tháp 3 giây - do BossTowerCaster đăng ký action "TowerStun".
/// LƯU Ý: khoảng cách dịch chuyển, thời gian hồi, số lượng minion KHÔNG có trong mô tả gốc.
/// Đó là THAM SỐ TẠM - chỉnh trong Editor/BossAnim/Specs/lich.json rồi Build lại (hoặc chỉnh thẳng trên prefab).
/// </summary>
[RequireComponent(typeof(BossAnimationDriver))]
public class LichBoss : MonoBehaviour
{
    [Header("Lịch kỹ năng tự động (tham số tạm)")]
    public bool autoCast = true;
    public float firstDelay = 5f;
    public float skillInterval = 6f;
    public string[] rotation = new string[] { "Summon", "TowerStun", "SpatialRift" };

    [Header("Spatial Rift - dịch chuyển")]
    public string riftAction = "SpatialRift";
    public string riftSinkTrigger = "SpatialRift";
    public string riftRiseTrigger = "RiftReturn";
    public string riftGateFx = "RiftGate";
    public float riftDistance = 2.5f;
    public float riftSinkSeconds = 0.45f;
    public float riftHiddenSeconds = 0.35f;
    public float riftRiseSeconds = 0.5f;
    public float castleSafeDistance = 1.2f;

    [Header("Summon Lich Little")]
    public string summonAction = "Summon";
    public string summonTrigger = "Summon";
    public GameObject minionPrefab;
    public int summonCount = 2;
    public int maxAliveMinions = 6;
    public float summonDelay = 0.4f;

    private BossAnimationDriver driver;
    private Enemy enemy;
    private EnemyHealth health;
    private EnemyMovement movement;
    private StatusEffectController status;
    private Collider2D bodyCollider;
    private SpriteRenderer[] renderers;
    private bool busy;
    private float nextSkill;
    private int rotationIndex;
    private readonly List<GameObject> minions = new List<GameObject>();

    private void Awake()
    {
        driver = GetComponent<BossAnimationDriver>();
        enemy = GetComponent<Enemy>();
        health = GetComponent<EnemyHealth>();
        movement = GetComponent<EnemyMovement>();
        status = GetComponent<StatusEffectController>();
        bodyCollider = GetComponent<Collider2D>();
        renderers = GetComponentsInChildren<SpriteRenderer>(true);
        if (driver != null)
        {
            driver.RegisterAction(riftAction, SpatialRift);
            driver.RegisterAction(summonAction, Summon);
        }
    }

    private void OnEnable()
    {
        busy = false;
        nextSkill = Time.time + firstDelay;
        rotationIndex = 0;
        minions.Clear();
        ResetVisibility();
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        busy = false;
        ResetVisibility();
    }

    private void Update()
    {
        if (!autoCast || busy || driver == null) return;
        if (health != null && health.IsDestroyed) return;
        if (Time.time < nextSkill) return;
        if (rotation == null || rotation.Length == 0) return;

        nextSkill = Time.time + skillInterval;
        string skill = rotation[rotationIndex % rotation.Length];
        rotationIndex++;
        driver.Fire(skill);
    }

    // ------------------------------------------------------------------ hiển thị / khống chế

    private void SetRenderers(bool visible)
    {
        if (renderers == null) return;
        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] != null) renderers[i].enabled = visible;
        }
    }

    /// <summary>Chỉ đặt lại cờ (không đụng EnemyRegistry) - dùng khi bật/tắt object (pool).</summary>
    private void ResetVisibility()
    {
        SetRenderers(true);
        if (bodyCollider != null) bodyCollider.enabled = true;
        if (enemy != null) enemy.isUntargetable = false;
    }

    /// <summary>Ẩn: tắt sprite + collider (tháp ngắm bằng Physics2D) + gỡ khỏi EnemyRegistry (Enemy.SetUntargetable) + nhả blocker.</summary>
    private void SetBodyVisible(bool visible)
    {
        SetRenderers(visible);
        if (bodyCollider != null) bodyCollider.enabled = visible;
        if (enemy != null) enemy.SetUntargetable(!visible);
        if (!visible && movement != null) movement.ForceDisengage();
    }

    /// <summary>Giữ Lich đứng yên bằng hệ trạng thái sẵn có (Stun). Không tắt EnemyMovement vì OnEnable của nó đặt lại về đầu đường.</summary>
    private void HoldMovement(float seconds)
    {
        if (status == null) return;
        float resist = Mathf.Clamp(status.statusResist, 0f, 0.9f);
        status.ApplyEffect(StatusEffectType.Stun, 0f, seconds / (1f - resist));
    }

    // ------------------------------------------------------------------ Spatial Rift

    [ContextMenu("Spatial Rift (dịch chuyển)")]
    public void SpatialRift()
    {
        if (busy || !isActiveAndEnabled) return;
        StartCoroutine(RiftRoutine());
    }

    private IEnumerator RiftRoutine()
    {
        busy = true;
        Vector3 origin = transform.position;
        int nextIndex;
        Vector3 to = PointAhead(riftDistance, out nextIndex);

        HoldMovement(riftSinkSeconds + riftHiddenSeconds + riftRiseSeconds + 0.1f);

        // 1) chìm vào khe nứt
        if (driver != null) driver.Trigger(riftSinkTrigger);
        yield return new WaitForSeconds(riftSinkSeconds);

        // 2) biến mất: không bị nhắm tới; khe nứt (khung chìm cuối) mờ dần tại điểm đi
        SetBodyVisible(false);
        if (driver != null) driver.SpawnFx(riftGateFx, origin, 0f, null);
        yield return new WaitForSeconds(riftHiddenSeconds * 0.5f);

        // 3) dịch chuyển tới điểm phía trước trên đường đi (cập nhật waypoint để EnemyMovement đi tiếp đúng chỗ)
        transform.position = to;
        if (movement != null) movement.SetPathAndWaypoint(movement.PathId, nextIndex);
        yield return new WaitForSeconds(riftHiddenSeconds * 0.5f);

        // 4) trồi lên ở điểm đến (clip chìm phát ngược = RiftReturn)
        SetBodyVisible(true);
        if (driver != null) driver.Trigger(riftRiseTrigger);
        yield return new WaitForSeconds(riftRiseSeconds);

        busy = false;
    }

    /// <summary>Điểm cách vị trí hiện tại 'distance' đơn vị DỌC ĐƯỜNG ĐI; không bao giờ vượt quá (cổng cuối - castleSafeDistance).</summary>
    private Vector3 PointAhead(float distance, out int nextIndex)
    {
        Vector3 start = transform.position;
        nextIndex = movement != null ? movement.PathIndex : 0;

        Transform[] route = null;
        if (movement != null && LevelManager.main != null) route = LevelManager.main.GetRoute(movement.PathId);
        if (route == null || route.Length == 0)
        {
            // Không có đường (cảnh thử): dịch chuyển theo hướng đang quay mặt
            bool faceLeft = renderers != null && renderers.Length > 0 && renderers[0] != null && renderers[0].flipX;
            return start + (faceLeft ? Vector3.left : Vector3.right) * distance;
        }

        int idx = Mathf.Clamp(movement.PathIndex, 0, route.Length - 1);

        float total = 0f;
        Vector3 p = start;
        for (int i = idx; i < route.Length; i++)
        {
            if (route[i] == null) continue;
            total += Vector2.Distance(p, route[i].position);
            p = route[i].position;
        }

        float allowed = Mathf.Max(0f, Mathf.Min(distance, total - castleSafeDistance));
        if (allowed <= 0.01f) return start;

        Vector3 pos = start;
        float remaining = allowed;
        while (idx < route.Length)
        {
            Transform wp = route[idx];
            if (wp == null)
            {
                idx++;
                continue;
            }
            float d = Vector2.Distance(pos, wp.position);
            if (d >= remaining)
            {
                pos = Vector3.MoveTowards(pos, wp.position, remaining);
                break;
            }
            remaining -= d;
            pos = wp.position;
            if (idx >= route.Length - 1) break;
            idx++;
        }

        pos.z = start.z;
        nextIndex = Mathf.Clamp(idx, 0, route.Length - 1);
        return pos;
    }

    // ------------------------------------------------------------------ Summon Lich Little

    [ContextMenu("Summon Lich Little")]
    public void Summon()
    {
        if (busy || !isActiveAndEnabled) return;
        StartCoroutine(SummonRoutine());
    }

    private IEnumerator SummonRoutine()
    {
        busy = true;
        if (driver != null) driver.Trigger(summonTrigger);
        yield return new WaitForSeconds(summonDelay);
        SpawnMinions();
        yield return new WaitForSeconds(0.4f);
        busy = false;
    }

    private void SpawnMinions()
    {
        if (minionPrefab == null) return;

        for (int i = minions.Count - 1; i >= 0; i--)
        {
            if (minions[i] == null || !minions[i].activeInHierarchy) minions.RemoveAt(i);
        }

        int pathId = movement != null ? movement.PathId : 0;
        int pathIndex = movement != null ? movement.PathIndex : 0;
        int canSpawn = Mathf.Max(0, maxAliveMinions - minions.Count);
        int n = Mathf.Min(summonCount, canSpawn);

        for (int i = 0; i < n; i++)
        {
            Vector3 pos = transform.position + (Vector3)(Random.insideUnitCircle * 0.4f);
            GameObject m;
            if (ObjectPool.instance != null) m = ObjectPool.instance.Spawn(minionPrefab, pos, Quaternion.identity);
            else m = Instantiate(minionPrefab, pos, Quaternion.identity);
            if (m == null) continue;

            // Giống EnemyHealth.SpawnBossMinions: tính vào bộ đếm quái sống để màn không kết thúc sớm
            if (EnemySpawner.main != null) EnemySpawner.main.EnemiesAlive++;

            Enemy e = m.GetComponent<Enemy>();
            if (e != null) e.depthLevel = 1;

            EnemyMovement em = m.GetComponent<EnemyMovement>();
            if (em != null) em.SetPathAndWaypoint(pathId, pathIndex);

            EnemyHealth eh = m.GetComponent<EnemyHealth>();
            if (eh != null) eh.SetInvulnerable(0.3f);

            minions.Add(m);
        }
    }
}
