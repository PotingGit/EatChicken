using UnityEngine;
namespace Quantum
{
    using Photon.Deterministic;

    // 所有持有同一把武器的玩家，共用同一份資料
    public abstract unsafe class WeaponBase : AssetObject
    {
        public Sprite WeaponSprite;
        public WeaponType WeaponType;
        public FP Cooldown;
        public FPVector3 Offset;
       
        public virtual void OnInit(Frame f, EntityRef entity, Weapon* weapon)
        {
            
        }

        public virtual void OnUpdate(Frame f, WeaponSystem.Filter filter)
        {
             // 1. 武器射擊冷卻計時器：如果冷卻時間還大於 0，就持續扣減 DeltaTime 並跳出，不允許射擊
            if (filter.Weapon->CooldownTime >= FP._0)
            {
                filter.Weapon->CooldownTime -= f.DeltaTime;
                return;
            }

            // 2. 獲取當前控制該武器之玩家的輸入資料
            var input = f.GetPlayerInput(filter.Player->Player);

            // 3. 狀態一：當玩家在這一幀「剛按下」開火鍵的瞬間
            if (input->Fire.WasPressed)
            {
                OnFirePressed(f, filter);
            }
            // 4. 狀態二：當玩家在這一幀「剛放開」開火鍵的瞬間（可用於蓄力武器放開射擊、或停止連發）
            else if (input->Fire.WasReleased)
            {
                OnFireReleased(f, filter);
            }
            // 5. ✨ 補全狀態三：當玩家「持續按住」開火鍵不放時（用於機槍等全自動連續射擊武器）
            else if (input->Fire.IsDown)
            {
                OnFireHeld(f, filter);
            }
        }

        public virtual void OnFirePressed(Frame f, WeaponSystem.Filter filter)
        {
            

        }
        protected virtual void OnFireReleased(Frame f, WeaponSystem.Filter filter)
        {
            
        }
        public virtual void OnFireHeld(Frame f, WeaponSystem.Filter filter)
        {
            
        }
    }
}
