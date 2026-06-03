using UnityEngine;
using UnityEngine.UI;
using Quantum;

public unsafe class PickupItemView : QuantumEntityViewComponent
{
    // 舊寫法：每個撿取物自己持有進度條 Image，直接在 View 上輪詢更新
    // [SerializeField] private Image progressBarFill;
    // public override void OnUpdateView()
    // {
    //     if (!PredictedFrame.Exists(EntityRef)) return;
    //     var pickupItem = PredictedFrame.Get<PickupItem>(EntityRef);
    //     var percentage = (pickupItem.CurrentPickupTime / pickupItem.PickupTime).AsFloat;
    //     progressBarFill.fillAmount = percentage;
    // }

    // 新架構：向全局 PickupHUDManager 登記，由 Manager 統一管理位置與進度更新
    public override void OnActivate(Frame frame)
    {
        if (PickupHUDManager.Instance != null)
            PickupHUDManager.Instance.RegisterEntity(EntityRef);
    }
}
