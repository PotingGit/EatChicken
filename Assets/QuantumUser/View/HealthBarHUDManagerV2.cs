using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using Quantum;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// HealthBarHUDManager 事件驅動版（V2）
/// ┌──────────────┬───────────────────────────────────────────────────────┐
/// │ 位置更新     │ OnUpdateView 輕量輪詢（只讀 Unity Transform，不碰 Frame） │
/// │ 血量更新     │ EventDamageableHealthUpdate 事件驅動                    │
/// │ 血條動畫     │ DOTween（Kill + 重啟，easing 更自然）                   │
/// │ Entity 清理  │ HealthBarRegistrarV2.OnDeactivate 主動呼叫（不掃描）    │
/// └──────────────┴───────────────────────────────────────────────────────┘
/// </summary>
public class HealthBarHUDManagerV2 : QuantumCallbacks
{
    public static HealthBarHUDManagerV2 Instance { get; private set; }

    [Header("UI 配置")]
    [SerializeField] private GameObject healthBarPrefab;
    [SerializeField] private Canvas worldCanvas;
    [SerializeField] private Camera targetCamera;

    private class BarEntry
    {
        public GameObject Bar;
        public Transform FollowTransform;
        public float Height;
        public float Width;
        public TMP_Text Username;
        public Image Fill;
        public Tween LerpTween;
    }

    private readonly Dictionary<EntityRef, BarEntry> _entries = new();

    private void Awake() => Instance = this;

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

    private void OnDamageableHit(EventDamageableHealthUpdate e)
    {
        if (!_entries.TryGetValue(e.entityRef, out var entry)) return;

        float targetRatio = Mathf.Clamp01((e.currentHealth / e.maxHealth).AsFloat);

        entry.LerpTween?.Kill();
        entry.LerpTween = DOTween.To(
            () => entry.Fill.rectTransform.sizeDelta.x / entry.Width,
            r  => ApplyRatio(entry, r),
            targetRatio,
            0.5f
        ).SetEase(Ease.OutQuad);
    }

    private static void ApplyRatio(BarEntry entry, float ratio)
    {
        entry.Fill.rectTransform.sizeDelta = new Vector2(entry.Width * ratio, entry.Fill.rectTransform.sizeDelta.y);
        entry.Fill.color = Color.Lerp(Color.red, Color.green, ratio);
    }

    public void RegisterEntity(EntityRef entity, Transform followTransform, float heightOffset, float barWidth)
    {
        if (_entries.ContainsKey(entity)) return;

        var bar = Instantiate(healthBarPrefab, worldCanvas.transform);

        foreach (var rt in bar.GetComponentsInChildren<RectTransform>())
            rt.sizeDelta = new Vector2(barWidth, rt.sizeDelta.y);

        var fillObj = bar.transform.Find("Fill");
        if (fillObj != null && fillObj.TryGetComponent<RectTransform>(out var fillRt))
            fillRt.anchoredPosition = new Vector2(-barWidth / 2f, fillRt.anchoredPosition.y);

        var entry = new BarEntry
        {
            Bar             = bar,
            FollowTransform = followTransform,
            Height          = heightOffset,
            Width           = barWidth,
        };

        if (fillObj != null && fillObj.TryGetComponent<Image>(out var fillImg))
        {
            fillImg.rectTransform.sizeDelta = new Vector2(barWidth, fillImg.rectTransform.sizeDelta.y);
            fillImg.color = Color.green;
            entry.Fill = fillImg;
        }

        var usernameObj = bar.transform.Find("UsernameText");
        if (usernameObj != null && usernameObj.TryGetComponent<TMP_Text>(out var tmp))
            entry.Username = tmp;

        _entries[entity] = entry;
    }

    public void UnregisterEntity(EntityRef entity)
    {
        if (!_entries.TryGetValue(entity, out var entry)) return;

        entry.LerpTween?.Kill();

        if (entry.Bar != null)
            Destroy(entry.Bar);

        _entries.Remove(entity);
    }

    public override void OnUpdateView(QuantumGame game)
    {
        var cameraRotation = Quaternion.LookRotation(targetCamera.transform.forward, targetCamera.transform.up);

        foreach (var (_, entry) in _entries)
        {
            if (entry.Bar == null || entry.FollowTransform == null) continue;

            var pos = entry.FollowTransform.position;
            entry.Bar.transform.SetPositionAndRotation(
                new Vector3(pos.x, entry.Height, pos.z),
                cameraRotation
            );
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
