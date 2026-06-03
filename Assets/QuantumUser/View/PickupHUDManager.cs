using System.Collections.Generic;
using Quantum;
using UnityEngine;
using UnityEngine.UI;

public class PickupHUDManager : QuantumCallbacks
{   
    
    public static PickupHUDManager Instance { get; private set; }

    [Header("拖入場景中自己建好的 UI 物件")]
    [SerializeField] private GameObject panel;          // 右側清單面板根物件
    [SerializeField] private Transform  itemsContainer; // 放置列的容器（panel 內的子物件）
    [SerializeField] private GameObject loadingRoot;    // 圓環讀條根物件
    [SerializeField] private Image      loadingFill;    // 圓環讀條填充 Image

    [Header("Row Sprite（拖入圓角矩形）")]
    [SerializeField] private Sprite rowNormalSprite;
    [SerializeField] private Sprite rowSelectedSprite;
    [SerializeField] private Sprite fKeyIconSprite;

    [Header("Row 顏色")]
    [SerializeField] private Color rowNormalColor      = new Color(0.08f, 0.08f, 0.08f, 0.78f);
    [SerializeField] private Color rowSelectedColor    = new Color(0.24f, 0.24f, 0.24f, 0.86f);
    [SerializeField] private Color rowOutlineColor     = new Color(1f, 0.85f, 0.3f, 0.9f);
    [SerializeField] private Vector2 rowOutlineSize    = new Vector2(1.5f, 1.5f);

    [Header("文字")]
    [SerializeField] private int   nameFontSize      = 16;
    [SerializeField] private Color nameSelectedColor = Color.white;
    [SerializeField] private Color nameNormalColor   = new Color(0.78f, 0.78f, 0.78f, 1f);

    [Header("尺寸")]
    [SerializeField] private float rowHeight    = 36f;
    [SerializeField] private float fBadgePadding = 3f;
    [SerializeField] private int   rowSpacing   = 4;
    [SerializeField] private RectOffset rowPadding;

    // ─── 內部狀態 ────────────────────────────────────────────────────────
    private EntityRef _localPlayerEntity = EntityRef.None;
    private int _selectedIndex;
    private int _visibleCount;

    private readonly Dictionary<EntityRef, PickupEntryUI> _entries        = new();
    private readonly List<EntityRef>                      _orderedEntities = new();
    private readonly List<EntityRef>                      _visibleScratch  = new();

    private Font _font;

    private class PickupEntryUI
    {
        public GameObject Root;
        public Image      RowBg;
        public Outline    RowOutline;
        public Text       NameLabel;
        public GameObject FBadge;
    }

    // ─── 生命週期 ─────────────────────────────────────────────────────────

    private void Awake()
    {
        Instance = this;
        _font    = GetSystemFont();
        if (rowPadding == null) rowPadding = new RectOffset(8, 10, 4, 4);
        panel.SetActive(false);
        loadingRoot.SetActive(false);
    }

    private void Update()
    {
        if (_visibleCount == 0) return;

        float scroll  = UnityEngine.Input.GetAxis("Mouse ScrollWheel");
        bool  prevKey = UnityEngine.Input.GetKeyDown(KeyCode.UpArrow)   || UnityEngine.Input.GetKeyDown(KeyCode.PageUp);
        bool  nextKey = UnityEngine.Input.GetKeyDown(KeyCode.DownArrow) || UnityEngine.Input.GetKeyDown(KeyCode.PageDown);

        if (scroll > 0.01f || prevKey)
            _selectedIndex = (_selectedIndex - 1 + _visibleCount) % _visibleCount;
        else if (scroll < -0.01f || nextKey)
            _selectedIndex = (_selectedIndex + 1) % _visibleCount;
    }

    private static Font GetSystemFont()
    {
        foreach (var name in new[] { "Microsoft YaHei", "SimHei", "PingFang SC", "Arial Unicode MS", "Arial" })
        {
            var f = Font.CreateDynamicFontFromOSFont(name, 16);
            if (f != null) return f;
        }
        return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    }

    // ─── 物品登記 ──────────────────────────────────────────────────────────

    public void RegisterEntity(EntityRef entity)
    {
        if (_entries.ContainsKey(entity)) return;

        var rowGO = new GameObject($"Row_{entity}", typeof(RectTransform));
        rowGO.transform.SetParent(itemsContainer, false);

        var rowBgImg = rowGO.AddComponent<Image>();
        ApplySprite(rowBgImg, rowNormalSprite, rowNormalColor);
        var rowOutline = rowGO.AddComponent<Outline>();
        rowOutline.effectColor    = rowOutlineColor;
        rowOutline.effectDistance = rowOutlineSize;
        rowOutline.enabled        = false;

        var hlg = rowGO.AddComponent<HorizontalLayoutGroup>();
        hlg.spacing                = rowSpacing;
        hlg.childForceExpandWidth  = false;
        hlg.childForceExpandHeight = true;
        hlg.childAlignment         = TextAnchor.MiddleLeft;
        hlg.padding                = rowPadding;
        rowGO.AddComponent<LayoutElement>().preferredHeight = rowHeight;

        // [F] 徽章（外層 slot 佔位，內層 Image 內縮留邊）
        var fGO = new GameObject("FBadge", typeof(RectTransform));
        fGO.transform.SetParent(rowGO.transform, false);
        var fLE = fGO.AddComponent<LayoutElement>();
        fLE.preferredHeight = -1;
        if (fKeyIconSprite != null && fKeyIconSprite.rect.height > 0)
            fLE.preferredWidth = rowHeight * (fKeyIconSprite.rect.width / fKeyIconSprite.rect.height);
        else
            fLE.preferredWidth = rowHeight;

        var fImgGO   = new GameObject("FImg", typeof(RectTransform));
        fImgGO.transform.SetParent(fGO.transform, false);
        var fImgRect = fImgGO.GetComponent<RectTransform>();
        fImgRect.anchorMin = Vector2.zero;
        fImgRect.anchorMax = Vector2.one;
        fImgRect.offsetMin = new Vector2(fBadgePadding, fBadgePadding);
        fImgRect.offsetMax = new Vector2(-fBadgePadding, -fBadgePadding);
        var fImg = fImgGO.AddComponent<Image>();
        fImg.sprite         = fKeyIconSprite;
        fImg.preserveAspect = true;

        fGO.SetActive(false);

        // 道具名稱
        var nameGO   = new GameObject("Name", typeof(RectTransform));
        nameGO.transform.SetParent(rowGO.transform, false);
        var nameText = nameGO.AddComponent<Text>();
        nameText.font      = _font;
        nameText.text      = "...";
        nameText.fontSize  = nameFontSize;
        nameText.color     = Color.white;
        nameText.alignment = TextAnchor.MiddleLeft;
        nameGO.AddComponent<LayoutElement>().flexibleWidth = 1f;

        _entries[entity] = new PickupEntryUI
        {
            Root       = rowGO,
            RowBg      = rowBgImg,
            RowOutline = rowOutline,
            NameLabel  = nameText,
            FBadge     = fGO
        };
        _orderedEntities.Add(entity);
    }

    // ─── 每幀更新 ──────────────────────────────────────────────────────────

    public void SetLocalPlayer(EntityRef entity) => _localPlayerEntity = entity;

    public override void OnUpdateView(QuantumGame game)
    {
        var frame = game.Frames.Predicted;

        var toRemove = new List<EntityRef>();
        foreach (var e in _orderedEntities)
            if (!frame.Exists(e)) toRemove.Add(e);

        foreach (var e in toRemove)
        {
            if (_entries.TryGetValue(e, out var dead) && dead.Root != null)
                Destroy(dead.Root);
            _entries.Remove(e);
            _orderedEntities.Remove(e);
        }

        _visibleScratch.Clear();
        foreach (var e in _orderedEntities)
        {
            if (!_entries.TryGetValue(e, out var entry) || entry.Root == null) continue;
            if (!frame.TryGet<Quantum.PickupItem>(e, out var pi))
            {
                entry.Root.SetActive(false);
                continue;
            }
            bool locked = _localPlayerEntity != EntityRef.None && pi.EntityPickingUp == _localPlayerEntity;
            entry.Root.SetActive(locked);
            if (locked) _visibleScratch.Add(e);
        }

        _visibleCount = _visibleScratch.Count;
        if (_visibleCount > 0 && _selectedIndex >= _visibleCount)
            _selectedIndex = _visibleCount - 1;

        bool  showLoading     = false;
        float loadingProgress = 0f;

        for (int vi = 0; vi < _visibleScratch.Count; vi++)
        {
            var entity = _visibleScratch[vi];
            if (!_entries.TryGetValue(entity, out var entry)) continue;
            if (!frame.TryGet<Quantum.PickupItem>(entity, out var pickupItem)) continue;

            bool selected = (vi == _selectedIndex);

            entry.RowBg.sprite = selected ? rowSelectedSprite : rowNormalSprite;
            entry.RowBg.color  = selected ? rowSelectedColor  : rowNormalColor;
            if (entry.RowBg.sprite != null) entry.RowBg.type = Image.Type.Sliced;
            entry.RowOutline.enabled = selected;

            entry.FBadge.SetActive(true);

            var baseConfig = frame.FindAsset<PickupItemBase>(pickupItem.PickupItemBase);
            if (baseConfig == null) continue;

            entry.NameLabel.text  = baseConfig.ItemName;
            entry.NameLabel.color = selected ? nameSelectedColor : nameNormalColor;

            if (selected && baseConfig is HelathPickupItem
                         && pickupItem.PickupTime.AsFloat > 0f
                         && pickupItem.CurrentPickupTime.AsFloat > 0f)
            {
                showLoading     = true;
                loadingProgress = Mathf.Clamp01(
                    (pickupItem.CurrentPickupTime / pickupItem.PickupTime).AsFloat);
            }
        }

        panel.SetActive(_visibleCount > 0);
        loadingRoot.SetActive(showLoading);
        if (showLoading)
            loadingFill.fillAmount = loadingProgress;
    }

    // ─── 工具方法 ──────────────────────────────────────────────────────────

    private static void ApplySprite(Image img, Sprite sprite, Color color)
    {
        img.color = color;
        if (sprite != null) { img.sprite = sprite; img.type = Image.Type.Sliced; }
    }


}
