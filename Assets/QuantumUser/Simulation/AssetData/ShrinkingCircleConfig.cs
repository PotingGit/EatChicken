using Quantum.Prototypes;
using Photon.Deterministic;
using UnityEngine;
namespace Quantum
{

    public class ShrinkingCircleConfig: AssetObject
    {
        #region Quantum 狀態原型對照說明（點擊左側可摺疊）
        /*
        你寫的 .qtn 檔               Quantum 自動生成
        ─────────────────          ──────────────────
        struct ShrinkingCircleState  →  class ShrinkingCircleStatePrototype
        （不可序列化）                 （可序列化，能在 Unity Editor 顯示）

        所以 ShrinkingCircleStatePrototype[] 就是「一排 ShrinkingCircleState 設定格」，讓你在 Unity Editor 裡用陣列的方式填入：

        States[0] = InitialState,   Radius=200
        States[1] = PreShrinkState, TargetRadius=160
        States[2] = ShrinkState
        States[3] = CooldownState
        */
        #endregion
        public ShrinkingCircleStatePrototype[] States;
        public FP DamageDealingPerSecond;
        public FPVector2 MinimumBounds, MaximumBounds;
    }
}