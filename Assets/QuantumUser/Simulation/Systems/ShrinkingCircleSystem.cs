
namespace Quantum
{
    using Photon.Deterministic;
    using UnityEngine.Scripting;

   [Preserve]
    public unsafe class ShrinkingCircleSystem : SystemMainThread, ISignalOnComponentAdded<ShrinkingCircle>
    {
        public override void Update(Frame f)
        {
            var shrinkingCircle = f.Unsafe.GetPointerSingleton<ShrinkingCircle>();
            var config = f.FindAsset(shrinkingCircle->ShrinkingCircleConfig);
            // 更新目前狀態的邏輯
            shrinkingCircle->CurrentState.UpdateState(f, shrinkingCircle);

            // 當倒數計時結束時，嘗試切換到下一個狀態
            if (shrinkingCircle->CurrentTimeToNextState > 0)  return;
            // 檢查是否已經是最後一個狀態，如果不是，則進入下一個狀態
            if (shrinkingCircle->CurrentStateIndex >= config.States.Length - 1) return;
            
                
            shrinkingCircle->CurrentStateIndex++;
            config.States[shrinkingCircle->CurrentStateIndex].Materialize(f,ref shrinkingCircle->CurrentState);
            shrinkingCircle->CurrentState.EnterState(shrinkingCircle);
            f.Events.ShrinkingCircleChangedState();


            
        }

        public void OnAdded(Frame f, EntityRef entity, ShrinkingCircle* shrinkingCircle)
        {
            // 初始化第一個狀態（第 0 個）
            shrinkingCircle->CurrentStateIndex = 0;
            var config = f.FindAsset(shrinkingCircle->ShrinkingCircleConfig);
            
            // 載入初始狀態資料並進入
            config.States[0].Materialize(f, ref shrinkingCircle->CurrentState);
            shrinkingCircle->CurrentState.EnterState(shrinkingCircle);

            // 隨機生成毒圈的初始位置
            var transform = f.Unsafe.GetPointer<Transform2D>(entity);
            var randomX = f.RNG->Next(config.MinimumBounds.X, config.MaximumBounds.X);
            var randomY = f.RNG->Next(config.MinimumBounds.Y, config.MaximumBounds.Y);
            //transform->Position = new FPVector2(randomX, randomY);
            var position = new FPVector2(randomX,randomY);
            transform->Position = position;
            shrinkingCircle->Position = position;
        }
    }
}