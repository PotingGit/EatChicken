using System.Collections.Generic;
using TMPro;
using Quantum;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 全局 HUD 管理器（混合架構）
/// ┌─────────────┬──────────────────────────────────────────────────────┐
/// │ 位置更新    │ OnUpdateView 每幀輪詢（角色持續移動，必須每幀同步）  │
/// │ 血量更新    │ EventDamageableHealthUpdate 事件驅動（只在扣血時觸發）        │
/// │ 血條動畫    │ OnUpdateView 中 Lerp 平滑向目標值逼近                │
/// └─────────────┴──────────────────────────────────────────────────────┘
/// </summary>
public class HealthBarHUDManager : QuantumCallbacks
{
    public static HealthBarHUDManager Instance { get; private set; }

    [Header("UI 配置")]
    [SerializeField] private GameObject healthBarPrefab;
    [SerializeField] private Canvas worldCanvas;
    [SerializeField] private Camera targetCamera;

    // 單一 entity 的所有血條相關資料，集中在一個物件裡避免多個平行 Dictionary 的同步問題
    private class BarEntry
    {
        public GameObject Bar;      // 血條根物件
        public float Height;        // 血條顯示在角色頭上的 Y 偏移
        public float Width;         // 血條總寬度（pixel）
        public TMP_Text Username;   // 玩家名稱文字
        public Image Fill;          // 血條填充 Image（用來做 Lerp 動畫）
        public float TargetRatio = 1f; // 事件驅動寫入的目標血量比例（0~1），Lerp 終點
    }

    private readonly Dictionary<EntityRef, BarEntry> _entries = new();
    private readonly List<EntityRef> _toRemove = new(); // 重用，避免每幀 alloc

    private void Awake()
    {
        Instance = this;
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        QuantumEvent.Subscribe<EventDamageableHealthUpdate>(this, OnDamageableHit);
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        QuantumEvent.UnsubscribeListener(this);
    }

    // 【事件驅動】收到 Quantum 傷害事件，只更新目標比例；實際 UI 由 OnUpdateView 的 Lerp 負責
    private void OnDamageableHit(EventDamageableHealthUpdate e)
    {
        if (!_entries.TryGetValue(e.entityRef, out var entry)) return;
        entry.TargetRatio = Mathf.Clamp01((e.currentHealth / e.maxHealth).AsFloat);
    }

    /// <summary>
    /// 由 HealthBarResigister.OnActivate 呼叫，為 entity 生成血條並初始化快取。
    /// </summary>
    /// <param name="entity">要綁定的 Quantum EntityRef</param>
    /// <param name="heightOffset">血條顯示在角色頭頂的 Y 偏移</param>
    /// <param name="barWidth">血條總寬度（pixel）</param>
    public void RegisterEntity(EntityRef entity, float heightOffset, float barWidth)
    {
        if (_entries.ContainsKey(entity)) return;

        var bar = Instantiate(healthBarPrefab, worldCanvas.transform);

        // 統一設定所有子節點寬度（Background、Fill 等）
        foreach (var rt in bar.GetComponentsInChildren<RectTransform>())
            rt.sizeDelta = new Vector2(barWidth, rt.sizeDelta.y);

        // Fill 的 Pivot X = 0，補偏移使其從中央對齊
        var fillObj = bar.transform.Find("Fill");
        if (fillObj != null && fillObj.TryGetComponent<RectTransform>(out var fillRt))
            fillRt.anchoredPosition = new Vector2(-barWidth / 2f, fillRt.anchoredPosition.y);

        var entry = new BarEntry
        {
            Bar    = bar,
            Height = heightOffset,
            Width  = barWidth,
        };

        if (fillObj != null && fillObj.TryGetComponent<Image>(out var fillImg))
        {
            // 初始滿血，視覺直接設成全寬綠色
            fillImg.rectTransform.sizeDelta = new Vector2(barWidth, fillImg.rectTransform.sizeDelta.y);
            fillImg.color = Color.green;
            entry.Fill = fillImg;
        }

        var usernameObj = bar.transform.Find("UsernameText");
        if (usernameObj != null && usernameObj.TryGetComponent<TMP_Text>(out var tmp))
            entry.Username = tmp;

        _entries[entity] = entry;
    }

    public override void OnUpdateView(QuantumGame game)
    {
        var frame = game.Frames.Predicted;

        // 先清理已死亡的 entity，避免對不存在的 entity 做 Get<Transform2D>
        CleanupDeadEntities(frame);

        // 提到 loop 外，每幀只算一次 Billboard 旋轉
        var cameraRotation = Quaternion.LookRotation(targetCamera.transform.forward, targetCamera.transform.up);

        foreach (var (entity, entry) in _entries)
        {
            if (entry.Bar == null) continue;

            // 位置同步：將 Quantum 2D 座標對應到 Unity 3D，Y 軸用高度偏移，面向攝影機（Billboard）
            var t = frame.Get<Transform2D>(entity);
            entry.Bar.transform.SetPositionAndRotation(
                new Vector3(t.Position.X.AsFloat, entry.Height, t.Position.Y.AsFloat),
                cameraRotation
            );

            if (entry.Fill == null) continue;

            // 血條 Lerp：從目前寬度反推比例，平滑逼近事件寫入的目標比例
            float currentRatio = entry.Fill.rectTransform.sizeDelta.x / entry.Width;
            float nextRatio    = Mathf.Lerp(currentRatio, entry.TargetRatio, Time.deltaTime * 30f);

            // 差距極小時直接貼齊，避免無窮微調
            if (Mathf.Abs(nextRatio - entry.TargetRatio) < 0.005f)
                nextRatio = entry.TargetRatio;

            entry.Fill.rectTransform.sizeDelta = new Vector2(entry.Width * nextRatio, entry.Fill.rectTransform.sizeDelta.y);
            entry.Fill.color = Color.Lerp(Color.red, Color.green, nextRatio);
        }
    }

    // 移除 Quantum 模擬層已不存在的 entity 及其血條 GameObject
    private void CleanupDeadEntities(Frame frame)
    {
        _toRemove.Clear();
        foreach (var (entity, _) in _entries)
            if (!frame.Exists(entity))
                _toRemove.Add(entity);

        foreach (var e in _toRemove)
        {
            if (_entries.TryGetValue(e, out var entry) && entry.Bar != null)
                Destroy(entry.Bar);
            _entries.Remove(e);
        }
    }

    public void SetUsername(EntityRef entity, string name)
    {
        if (_entries.TryGetValue(entity, out var entry) && entry.Username != null)
            entry.Username.text = name;
    }

    public void SetBarVisible(EntityRef entity, bool visible)
    {
        if (_entries.TryGetValue(entity, out var entry))
            entry.Bar.SetActive(visible);
    }
}
