using Photon.Deterministic;

namespace  Quantum
{
    public unsafe partial struct ShrinkingCircleState
    {
        // 進入這個狀態時呼叫一次，設定倒數時間和目標半徑
        public void EnterState(ShrinkingCircle* shrinkingCircle)
        {
            

            // 把這個狀態設定的倒數時間寫入縮圈組件
            shrinkingCircle->CurrentTimeToNextState = TimeToNextState;

            // 根據目前是哪種狀態，決定目標半徑
            switch (CircleStateUnion.Field)
            {
                case CircleStateUnion.PRESHRINKSTATE:
                    // 預告狀態：目標半徑從 PreShrinkState 的設定讀取
                    shrinkingCircle->TargetRadius = CircleStateUnion.PreShrinkState->TargetRadius;
                    break;

                case CircleStateUnion.INITIALSTATE:
                    // 初始狀態：目標半徑等於初始半徑
                    shrinkingCircle->CurrentRadius = shrinkingCircle->InitialRadiusOfState = CircleStateUnion.InitialState->InitialRadius;
                    break;
                case CircleStateUnion.SHRINKSTATE:
                    shrinkingCircle->InitialRadiusOfState = shrinkingCircle->CurrentRadius;
                    CircleStateUnion.ShrinkState->ShrinkingCircleTime = 0;
                    break;
            }
        }

        // 每幀呼叫，倒數計時直到歸零
        public void UpdateState(Frame f, ShrinkingCircle* shrinkingCircle)
        {
            // 時間已歸零，不再繼續倒數
            if (shrinkingCircle->CurrentTimeToNextState <= 0)
                return;

            // 每幀扣掉經過的時間
            shrinkingCircle->CurrentTimeToNextState -= f.DeltaTime;
            switch(CircleStateUnion.Field)
            {
                case CircleStateUnion.SHRINKSTATE:
                    var shrinkState = CircleStateUnion.ShrinkState;
                    shrinkState->ShrinkingCircleTime += f.DeltaTime / TimeToNextState;
                    shrinkingCircle->CurrentRadius = FPMath.Lerp(shrinkingCircle->InitialRadiusOfState, shrinkingCircle->TargetRadius, shrinkState->ShrinkingCircleTime);
                    Log.Info(shrinkState->ShrinkingCircleTime + " " + shrinkingCircle->CurrentRadius);
                    break;
            }
        }

    }
}