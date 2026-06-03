using UnityEngine;

namespace Quantum
{
    // ✨ 新增屬性：讓你可以直接在 Unity 按右鍵 Create -> Quantum -> Weapons -> AutomaticWeapon 建立這把槍的配置檔
    [CreateAssetMenu(menuName = "Quantum/Weapons/AutomaticWeapon")]
    public class AutomaticWeapon : FiringWeapon
    {
        /// <summary>
        /// 當玩家持續按住開火鍵不放時，每幀都會觸發此回呼（全自動連發核心）
        /// </summary>
        /// <param name="f">當前的 Quantum 預測幀（Frame）</param>
        /// <param name="filter">包含武器組件與玩家資料的過濾器</param>
        public override void OnFireHeld(Frame f, WeaponSystem.Filter filter)
        {
            // 直接調用父類別 FiringWeapon 內建的射擊邏輯
            // 內部會自動處理：檢查子彈、扣除彈藥、設定冷卻時間、以及拋出發射子彈的訊號
            FireWeapon(f, filter);
        }
    }
}