using UnityEngine;

namespace Quantum
{
   
    public unsafe class HelathPickupItem : PickupItemBase
    {
        /// <summary>
        /// 實作最基礎的拾取邏輯：純粹將地面上的道具實體銷毀
        /// </summary>
        /// <param name="f">當前的 Quantum 預測幀（Frame）</param>
        /// <param name="entityBeingPickedUp">地上的道具實體本身（即將被銷毀）</param>
        /// <param name="entityPickingUp">走過去撿起該道具的玩家實體</param>
        public override void PickupItem(Frame f, EntityRef entityBeingPickedUp, EntityRef entityPickingUp)
        {
            if(f.Unsafe.TryGetPointer<Damageable>(entityPickingUp, out var damageable))
                f.Signals.DamageableHealthRestored(entityPickingUp,damageable);
            // 將地上的道具實體從 Quantum 模擬層中銷毀（視覺層的 View 隨後會自動同步消失）
            f.Destroy(entityBeingPickedUp);
            
        }
    }
}