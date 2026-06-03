namespace Quantum
{
    using Photon.Deterministic;
    using UnityEngine.Scripting;

    [Preserve]
    public unsafe class PickupSystem : SystemMainThreadFilter<PickupSystem.Filter>,
    ISignalOnTriggerEnter2D,ISignalOnTriggerExit2D,ISignalOnComponentAdded<PickupItem>
    {
       

        public override void Update(Frame f, ref Filter filter)
        {
            if (filter.PickupItem->EntityPickingUp == EntityRef.None)
                return;

            // 需要撿取玩家持續按住 F 才累積讀條；放開則歸零（必須重新讀條）
            if (!f.TryGet(filter.PickupItem->EntityPickingUp, out PlayerLink playerLink))
                return;

            var input = f.GetPlayerInput(playerLink.Player);
            if (!input->Pickup.IsDown)
            {
                filter.PickupItem->CurrentPickupTime = FP._0;
                return;
            }

            filter.PickupItem->CurrentPickupTime += f.DeltaTime;

            if (filter.PickupItem->CurrentPickupTime >= filter.PickupItem->PickupTime)
            {
                var baseConfig = f.FindAsset<PickupItemBase>(filter.PickupItem->PickupItemBase);
                if (baseConfig != null)
                    baseConfig.PickupItem(f, filter.Entity, filter.PickupItem->EntityPickingUp);
            }
        }

        public struct Filter
        {
            public EntityRef Entity;
            public PickupItem* PickupItem;
        }

        public void OnTriggerEnter2D(Frame f, TriggerInfo2D info)
        {
            // 1. 確保觸發者是擁有 PlayerLink 的玩家，排除怪物或其它非玩家物體
            if (!f.TryGet(info.Entity, out PlayerLink _)) return;

            // 2. 確保被碰撞的目標物體（Other）確實是一個擁有 PickupItem 組件的道具
            if (!f.Unsafe.TryGetPointer(info.Other, out PickupItem* pickupItem)) 
                return;

            // 3. 防搶機制：如果該道具已經被其它玩家佔用（正在拾取中），則忽略本次觸發
            if (pickupItem->EntityPickingUp != EntityRef.None) 
                return;

            // 4. 成功鎖定：讓道具記住當前發起拾取的玩家，鎖定拾取主權
            pickupItem->EntityPickingUp = info.Entity;
        }

        /// <summary>
        /// 當玩家離開地面道具的觸發區域時呼叫（由 Quantum 物理系統自動回呼）
        /// </summary>
        /// <param name="f">當前預測幀（Frame）</param>
        /// <param name="info">碰撞離開資訊</param>
        public void OnTriggerExit2D(Frame f, ExitInfo2D info)
        {
            // 1. 確保離開觸發區的是擁有 PlayerLink 的玩家
            if (!f.TryGet(info.Entity, out PlayerLink _)) return;

            // 2. 確保被離開的目標目標確實是一個擁有 PickupItem 組件的道具
            if (!f.Unsafe.TryGetPointer(info.Other, out PickupItem* pickupItem)) 
                return;

            // 3. 權限判定：確保當前離開的玩家，正是當初鎖定該道具的擁有者。
            //    如果是其它未佔用道具的旁觀玩家走開，則不作任何處理
            if (pickupItem->EntityPickingUp != info.Entity) 
                return;

            // 4. 釋放主權：將佔用者重置為 None，重新開放讓全場玩家可以拾取
            pickupItem->EntityPickingUp = EntityRef.None;

            // 5. 進度重置：將當前的拾取進度時間歸零，防止「分段累積」的漏洞（必須重新讀條）
            pickupItem->CurrentPickupTime = 0;
        }

        /// <summary>
        /// 當一個 Entity 被掛載了 PickupItem 組件時自動觸發的生命週期回呼（Signal）<br/>
        /// 主要用於從靜態資產（Asset）中提取數據，並初始化給該實體的動態組件欄位。
        /// </summary>
        /// <param name="f">當前預測幀（Frame）</param>
        /// <param name="entity">該道具的實體參照（EntityRef）</param>
        /// <param name="component">指向該實體 PickupItem 組件的非安全指針（Pointer）</param>
        public void OnAdded(Frame f, EntityRef entity, PickupItem* component)
        {
            var baseConfig = f.FindAsset<PickupItemBase>(component->PickupItemBase);
            component->PickupTime = baseConfig.PickupTime;
        }
    }
}
