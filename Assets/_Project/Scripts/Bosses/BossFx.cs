using UnityEngine;

/// <summary>
/// Hiệu ứng sprite-animation do boss sinh ra (cổng Spatial Rift, vòng choáng tháp, vùng lửa, bóng ma cảnh chết...).
/// An toàn với ObjectPool: hết thời gian thì TRẢ VỀ POOL (nếu spawn từ pool), nếu không thì Destroy.
/// Có thể bám theo một Transform (ví dụ tháp đang bị choáng) và mờ dần ở cuối vòng đời.
/// </summary>
public class BossFx : MonoBehaviour
{
    public float lifetime = 0.5f;
    public float fadeOutSeconds = 0f;

    private float life;
    private float elapsed;
    private Transform follow;
    private SpriteRenderer sr;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        elapsed = 0f;
        life = lifetime;
        follow = null;
        if (sr == null) sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            Color c = sr.color;
            c.a = 1f;
            sr.color = c;
        }
    }

    /// <summary>lifeOverride &lt;= 0: dùng lifetime mặc định của prefab.</summary>
    public void Setup(float lifeOverride, Transform followTarget)
    {
        if (lifeOverride > 0f) life = lifeOverride;
        follow = followTarget;
    }

    private void Update()
    {
        elapsed += Time.deltaTime;

        if (follow != null)
        {
            if (!follow.gameObject.activeInHierarchy)
            {
                Finish();
                return;
            }
            transform.position = follow.position;
        }

        if (sr != null && fadeOutSeconds > 0f)
        {
            float remain = life - elapsed;
            if (remain < fadeOutSeconds)
            {
                Color c = sr.color;
                c.a = Mathf.Clamp01(remain / fadeOutSeconds);
                sr.color = c;
            }
        }

        if (elapsed >= life) Finish();
    }

    private void Finish()
    {
        follow = null;
        if (ObjectPool.instance != null) ObjectPool.instance.ReturnToPool(gameObject);
        else Destroy(gameObject);
    }
}
