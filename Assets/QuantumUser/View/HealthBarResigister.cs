using Quantum;
using UnityEngine;

public class HealthBarRegistrar : QuantumViewComponent<IQuantumViewContext>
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
        var hud = HealthBarHUDManager.Instance;
        if (hud == null)
        {
            Debug.LogError("找不到 HealthBarHUDManager！");
            return;
        }

        hud.RegisterEntity(_entityView.EntityRef, heightOffset, barWidth);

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
}
