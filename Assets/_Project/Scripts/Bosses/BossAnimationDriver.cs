using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Cầu nối giữa Animator của boss và logic runtime (do Editor "Boss Anim" tự gắn vào prefab):
/// - Trigger/SetBool/SetInt an toàn (bỏ qua nếu controller không có tham số đó).
/// - Danh sách FX (key -> prefab) do Editor sinh từ JSON; SpawnFx dùng ObjectPool.
/// - Nhận Animation Event: OnBossFx(key) sinh FX tại vị trí boss; OnBossEvent(evt) phát sự kiện cho skill của boss.
/// - Sổ đăng ký "hành động" (Fire): mỗi script kỹ năng tự đăng ký để nút kích hoạt trong Editor gọi được.
/// </summary>
public class BossAnimationDriver : MonoBehaviour
{
    [Serializable]
    public class FxEntry
    {
        public string key;
        public GameObject prefab;
        public float scale = 1f;
        public float fadeOut = 0f;
    }

    public string bossKey;
    public Animator animator;
    public List<FxEntry> fx = new List<FxEntry>();

    public event Action<string> OnBossEventRaised;

    private readonly Dictionary<string, Action> actions = new Dictionary<string, Action>();

    private void Awake()
    {
        if (animator == null) animator = GetComponent<Animator>();
    }

    private bool Has(string name, AnimatorControllerParameterType type)
    {
        if (animator == null || animator.runtimeAnimatorController == null) return false;
        AnimatorControllerParameter[] ps = animator.parameters;
        for (int i = 0; i < ps.Length; i++)
        {
            if (ps[i].type == type && ps[i].name == name) return true;
        }
        return false;
    }

    public void Trigger(string name)
    {
        if (Has(name, AnimatorControllerParameterType.Trigger))
        {
            animator.SetTrigger(name);
            if (name != "Hurt") FlareGlow();
        }
    }

    private BossGlow glowFx;

    /// <summary>Bừng sáng vầng sáng (BossGlow) khi boss tung chiêu.</summary>
    private void FlareGlow()
    {
        if (glowFx == null) glowFx = GetComponent<BossGlow>();
        if (glowFx != null) glowFx.Flare();
    }

    public void SetBool(string name, bool value)
    {
        if (Has(name, AnimatorControllerParameterType.Bool)) animator.SetBool(name, value);
    }

    public void SetInt(string name, int value)
    {
        if (Has(name, AnimatorControllerParameterType.Int)) animator.SetInteger(name, value);
    }

    // ---- Sổ đăng ký hành động (kỹ năng) ----
    public void RegisterAction(string name, Action callback)
    {
        if (string.IsNullOrEmpty(name) || callback == null) return;
        actions[name] = callback;
    }

    /// <summary>Chạy kỹ năng đã đăng ký. Trả về false nếu boss không có kỹ năng này.</summary>
    public bool Fire(string name)
    {
        Action a;
        if (!string.IsNullOrEmpty(name) && actions.TryGetValue(name, out a))
        {
            FlareGlow();
            a();
            return true;
        }
        return false;
    }

    public List<string> ActionNames()
    {
        return new List<string>(actions.Keys);
    }

    // ---- FX ----
    private FxEntry FindFx(string key)
    {
        for (int i = 0; i < fx.Count; i++)
        {
            if (fx[i] != null && fx[i].key == key) return fx[i];
        }
        return null;
    }

    /// <summary>Sinh FX theo key. life &lt;= 0: dùng vòng đời mặc định. follow: bám theo Transform (có thể null).</summary>
    public GameObject SpawnFx(string key, Vector3 worldPos, float life, Transform follow)
    {
        FxEntry e = FindFx(key);
        if (e == null || e.prefab == null) return null;

        GameObject go;
        if (ObjectPool.instance != null) go = ObjectPool.instance.Spawn(e.prefab, worldPos, Quaternion.identity);
        else go = Instantiate(e.prefab, worldPos, Quaternion.identity);
        if (go == null) return null;

        go.transform.localScale = e.prefab.transform.localScale * e.scale;

        BossFx f = go.GetComponent<BossFx>();
        if (f != null)
        {
            f.fadeOutSeconds = e.fadeOut;
            f.Setup(life, follow);
        }
        return go;
    }

    public GameObject SpawnFx(string key, Vector3 worldPos)
    {
        return SpawnFx(key, worldPos, 0f, null);
    }

    /// <summary>Chạy hoạt ảnh cast rồi đặt FX lên tháp gần nhất (chỉ hiển thị, không khống chế tháp). Dùng cho nút thử và Shaman.</summary>
    public void PlayTowerFx(string trigger, string fxKey, float duration, float radius)
    {
        if (!isActiveAndEnabled) return;
        StartCoroutine(TowerFxRoutine(trigger, fxKey, duration, radius));
    }

    private IEnumerator TowerFxRoutine(string trigger, string fxKey, float duration, float radius)
    {
        Trigger(trigger);
        yield return new WaitForSeconds(0.3f);
        Turret t = BossTowerCaster.PickTower(transform.position, radius);
        if (t != null) SpawnFx(fxKey, t.transform.position, duration, t.transform);
        else SpawnFx(fxKey, transform.position, duration, null);
    }

    // ---- Animation Event (gọi từ clip) ----
    public void OnBossFx(string key)
    {
        SpawnFx(key, transform.position, 0f, null);
    }

    public void OnBossEvent(string evt)
    {
        if (OnBossEventRaised != null) OnBossEventRaised(evt);
    }
}
