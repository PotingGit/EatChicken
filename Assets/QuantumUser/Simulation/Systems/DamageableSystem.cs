namespace Quantum
{
    using System;
    using Photon.Deterministic;
    using UnityEngine.Scripting;

    /* SystemSignalsOnly = 這個 System 不會每幀主動跑 Update
     只監聽特定事件（Signal）才會執行
     適合用在「被動反應」的邏輯，不需要每幀掃描所有 Entity
     訂閱：當 Damageable 元件被加到任何 Entity 時觸發
    */
    /*
        將入縮讀圈持續扣血狀態 所以將SystemSignalsOnly 改成 SystemMainThreadFilter
    */
    [Preserve]
    public unsafe class DamageableSystem : SystemMainThreadFilter<DamageableSystem.Filter>,
    ISignalOnComponentAdded<Damageable>,
    ISignalDamageableHit,ISignalDamageableHealthRestored
    {

        public struct Filter
        {
            public EntityRef Entity;
            public Damageable* Damageable;

        }

        public override void Update(Frame f, ref Filter filter)
        {
            if(!f.TryGet<PlayerLink>(filter.Entity, out _)) return; //目前支隊玩家如果是其他實體也要吃毒藥設定
            var shrinkingCircle = f.GetSingleton<ShrinkingCircle>();
            if(CheckIfPlayerIsOutsideCircle(f,filter,shrinkingCircle))
            {
                // 1. 從當前過濾實體 (filter) 的 Damageable 中，撈出關聯的受擊設定檔 (DamageableBase Asset)
                var damageableAsset = f.FindAsset<DamageableBase>(filter.Damageable->DamageableData);

                // 2. 從毒圈單例 (shrinkingCircle) 中，撈出毒圈的全局配置設定檔 (ShrinkingCircleConfig Asset)
                //由於是Sigenton 取到實體不是指標位址 我們就不用使用指標
                var shrinkingCircleConfig = f.FindAsset(shrinkingCircle.ShrinkingCircleConfig);

                // 3. 執行受擊邏輯：
                //    - victim (受害者): 帶入當前正在吃毒的實體 (filter.Entity)
                //    - hitter (攻擊者): 因為是毒圈環境傷害，這裡也帶入 filter.Entity
                //    - damage (傷害量): 計算「每秒固定毒傷」乘上「當前幀的 DeltaTime」，確保每秒扣血量平滑且精確
                //    - damageable (組件資料): 傳入當前過濾出來的 Damageable 資料
                damageableAsset.DamageableHit(
                    f, 
                    victim: filter.Entity, 
                    hitter: filter.Entity, 
                    damage: shrinkingCircleConfig.DamageDealingPerSecond * f.DeltaTime, 
                    filter.Damageable
                );
            }
        }

        private bool CheckIfPlayerIsOutsideCircle(Frame f, Filter filter, ShrinkingCircle shrinkingCircle)
        {
            var transform = f.Get<Transform2D>(filter.Entity);
            return FPVector2.Distance(transform.Position, shrinkingCircle.Position) >= shrinkingCircle.CurrentRadius /2;
        }

        // 當某個 Entity 被加上 Damageable 元件時，自動呼叫這個方法
        // 用途：初始化 HP，讓 Health = 設定檔裡的 MaxHealth
        public void OnAdded(Frame f, EntityRef entity, Damageable* component)
        {
            // 從資料庫找到這個 Entity 對應的 DamageableData 設定檔（ScriptableObject 概念）
            var damageableData = f.FindAsset(component->DamageableData);
            
            // 把 Health 初始化為設定檔中的最大血量
            component->Health = damageableData.MaxHealth;
        }

        public void DamageableHit(Frame f, EntityRef victim, EntityRef hitter, FP damage, Damageable* damageable)
        {
            var damageableBase = f.FindAsset<DamageableBase>(damageable->DamageableData);
            damageableBase.DamageableHit(f, victim, hitter, damage, damageable);
        }

        public void DamageableHealthRestored(Frame f, EntityRef entitiy, Damageable* damageable)
        {
            var maxHealth = f.FindAsset(damageable->DamageableData).MaxHealth;
            damageable->Health = maxHealth;
            f.Events.DamageableHealthUpdate(entitiy, maxHealth, damageable->Health);
        }

       
    }
}
