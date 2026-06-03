using Quantum;
using UnityEngine;

/// <summary>
/// HealthBarRegistrarV2 配合 HealthBarHUDManagerV2 使用。
/// OnDeactivate 主動通知 Manager 清理，不再依賴每幀掃描。
/// </summary>
public class HealthBarRegistrarV2 : QuantumViewComponent<IQuantumViewContext>
{
    [SerializeField] private float heightOffset = 2f;
    [SerializeField] private float barWidth = 200f;
    [SerializeField] private string playerOrObjectNickname;
    private string _originalName;

    private void Awake()
    {
        _originalName = gameObject.name;
    }

    public override void OnActivate(Frame frame)
    {
        var hud = HealthBarHUDManagerV2.Instance;
        if (hud == null)
        {
            Debug.LogError("找不到 HealthBarHUDManagerV2！");
            return;
        }

        // 傳入 _entityView.transform：Quantum 已自動更新其位置，Manager 直接讀取即可
        hud.RegisterEntity(_entityView.EntityRef, _entityView.transform, heightOffset, barWidth);

        string displayName = null;

        if (frame.TryGet<PlayerLink>(_entityView.EntityRef, out var playerLink))
        {
            var playerData = frame.GetPlayerData(playerLink.Player);
            displayName = playerData?.PlayerNickname;
        }

        if (string.IsNullOrEmpty(displayName))
            displayName = string.IsNullOrEmpty(playerOrObjectNickname) ? _originalName : playerOrObjectNickname;

        hud.SetUsername(_entityView.EntityRef, displayName);
    }

    // Entity 消失時主動通知 Manager 清理，不需每幀掃描
    public override void OnDeactivate()
    {
        HealthBarHUDManagerV2.Instance?.UnregisterEntity(_entityView.EntityRef);
    }
}
