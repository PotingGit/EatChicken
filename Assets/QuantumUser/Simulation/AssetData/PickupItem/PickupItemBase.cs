using Photon.Deterministic;

namespace Quantum
{
    public abstract class PickupItemBase : AssetObject
    {
        public string ItemName = "道具";
        public FP PickupTime;
        /// <summary>
        /// 當物品被成功拾取時觸發的抽象方法。
        /// 子類別（例如：HealthPickup, WeaponPickup）必須實作此方法來決定具體效果。
        /// </summary>
        /// <param name="f">當前的 Quantum Frame 幀資料</param>
        /// <param name="entityBeingPickedUp">被撿起的物品實體（地上的道具本身）</param>
        /// <param name="entityPickingUp">發起拾取動作的實體（走過去撿道具的玩家或怪物）</param>
        public abstract void PickupItem(Frame f, EntityRef entityBeingPickedUp, EntityRef entityPickingUp);
    }
}