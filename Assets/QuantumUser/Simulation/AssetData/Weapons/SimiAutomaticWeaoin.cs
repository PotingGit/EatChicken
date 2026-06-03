using UnityEngine;

namespace Quantum
{
    // ✨ 新增屬性：讓你可以直接在 Unity 按右鍵 Create -> Quantum -> Weapons -> SemiAutomaticWeapon 建立單發/半自動武器配置檔
    [CreateAssetMenu(menuName = "Quantum/Weapons/SemiAutomaticWeapon")]
    public class SemiAutomaticWeapon : FiringWeapon
    {
        /// <summary>
        /// 當玩家按下開火鍵的「那一幀瞬間」會觸發此回呼（單發點射核心）
        /// </summary>
        /// <param name="f">當前的 Quantum 預測幀（Frame）</param>
        /// <param name="filter">包含武器組件與玩家資料的過濾器</param>
        public override void OnFirePressed(Frame f, WeaponSystem.Filter filter)
        {
            // 調用父類別 FiringWeapon 內建的射擊邏輯
            // 內部會執行：檢查彈藥、扣除子彈、設定射擊冷卻、以及拋出 CreateBullet 訊號
            FireWeapon(f, filter);
        }
    }
}