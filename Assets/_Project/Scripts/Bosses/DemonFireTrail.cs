using UnityEngine;

/// <summary>
/// Demon Chúa Lửa để lại vệt/vùng lửa trên đường đi (HIỆU ỨNG HÌNH ẢNH).
/// Nguồn hình (GroundFireZone_Visual_Reference) mới là hình tham khảo nên đây chỉ là lớp hiển thị lặp lại;
/// KHÔNG gây sát thương (mô tả gốc không nêu số). Thiên Thạch vẫn là spell của người chơi, không gán cho boss.
/// </summary>
public class DemonFireTrail : MonoBehaviour
{
    public string actionName = "FireZone";
    public string fxKey = "FireZone";
    public float dropInterval = 0.6f;
    public float zoneSeconds = 3f;
    public float minDistance = 0.5f;

    private BossAnimationDriver driver;
    private Vector3 lastDrop;
    private float nextDrop;

    private void Awake()
    {
        driver = GetComponent<BossAnimationDriver>();
        if (driver != null && !string.IsNullOrEmpty(actionName)) driver.RegisterAction(actionName, DropNow);
    }

    private void OnEnable()
    {
        lastDrop = transform.position;
        nextDrop = Time.time + dropInterval;
    }

    private void Update()
    {
        if (driver == null || Time.time < nextDrop) return;
        nextDrop = Time.time + dropInterval;

        if ((transform.position - lastDrop).sqrMagnitude < minDistance * minDistance) return;
        lastDrop = transform.position;
        driver.SpawnFx(fxKey, transform.position, zoneSeconds, null);
    }

    [ContextMenu("Drop fire zone now")]
    public void DropNow()
    {
        if (driver != null) driver.SpawnFx(fxKey, transform.position, zoneSeconds, null);
    }
}
